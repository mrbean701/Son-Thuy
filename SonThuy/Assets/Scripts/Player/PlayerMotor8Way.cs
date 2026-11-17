using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Eight-way top-down locomotion for the 2.5D roguelike player (D-001/D-008 camera, D-004 facings).
/// The character moves on the world XY plane and its depth is locked, so it stays on the
/// flat XY gameplay plane (D-008: in-game camera is orthographic with pitch 0; the 3/4 read
/// comes from the sprite art). Attach to an empty GameObject to use it; the collision body is a
/// CharacterController (D-009) driven from Update - never a Rigidbody, never gravity. Per D-010 the
/// collision shape is a foot disc (radius 0.35, height 0.70, centre on the origin), so transform.position
/// is the actor's FEET; the visual mesh hangs 1 m above it.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor8Way : MonoBehaviour
{
    [Header("Motion")]
    [Tooltip("Target speed in world units per second while input is held (GDD 2.2: 4.5 m/s).")]
    [SerializeField, Min(0f)] private float speed = 4.5f;

    [Tooltip("How fast velocity ramps up to the target, in units per second squared (GDD 2.2: 40). 0 = instant.")]
    [SerializeField, Min(0f)] private float acceleration = 40f;

    [Tooltip("How fast velocity bleeds off when input is released, in units per second squared (GDD 2.2: 55).")]
    [SerializeField, Min(0f)] private float deceleration = 55f;

    [Tooltip("How fast a knockback impulse bleeds off, in units per second squared (D-009: knockback is an impulse on the motor velocity, never AddForce).")]
    [SerializeField, Min(0f)] private float impulseDamping = 40f;

    [Header("Plane")]
    [Tooltip("Depth the character is pinned to. All actors stay on the single XY gameplay plane (D-008).")]
    [SerializeField] private float lockedZ = 0f;

    // D-009 collision body, D-010 shape: a foot disc, not a 2 m body. height == 2 * radius makes the XY
    // cross-section a circle of radius 0.35 around the pivot, and the centre sits on the pivot so the
    // footprint is centred on the feet. Kept as constants so a code-built actor or a test always gets
    // exactly the shape the scene authors, even when AddComponent creates the controller implicitly.
    private const float FootprintRadius = 0.35f;
    private const float FootprintHeight = 0.7f;
    private const float FootprintCenterY = 0f;
    private const float AxisTolerance = 1e-4f;

    private Vector2 _velocity;
    private Vector2 _impulseVelocity;
    private Vector2 _inputDirection = Vector2.down;
    private bool _hasInput;
    private CharacterController _controller;
    private float _speedMultiplier = 1f;

    // Scripted-move channel (a dash, GDD 2.5). It carries its own distance budget so a dash covers exactly
    // 3.5 m whatever the frame rate, and it still goes through the controller, so a wall stops it.
    private Vector2 _scriptedVelocity;
    private float _scriptedRemaining;
    private float _scriptedUntil;

    /// <summary>Current world-space velocity (units per second).</summary>
    public Vector2 Velocity => _velocity;

    /// <summary>Velocity magnitude, for choosing walk/run animation states.</summary>
    public float CurrentSpeed => _velocity.magnitude;

    /// <summary>Normalized last frame input. Stays at zero while no direction is held.</summary>
    public Vector2 InputDirection => _inputDirection;

    /// <summary>True while any movement input is held.</summary>
    public bool HasInput => _hasInput;

    /// <summary>
    /// Scales the target speed only. 1 = normal locomotion; 0.4 while attacking (GDD 2.2), 0.2 while casting.
    /// A pure speed knob: slow effects must not freeze the facing, so it is deliberately not tied to
    /// <see cref="ActionLocked"/>. Setting it never changes which way the actor looks.
    /// </summary>
    public float SpeedMultiplier
    {
        get => _speedMultiplier;
        set => _speedMultiplier = Mathf.Max(0f, value);
    }

    /// <summary>
    /// Explicit action lock: while true the motor stops re-deriving <see cref="Facing"/> from input, so the
    /// action that owns the facing (a swing, GDD 2.4) keeps the direction it started with. PlayerAttack sets
    /// it for exactly the length of a swing and clears it when the swing ends. Unrelated to speed: the
    /// multiplier throttles movement, this flag decides who owns the facing.
    /// </summary>
    public bool ActionLocked { get; set; }

    /// <summary>
    /// Knockback velocity currently layered on top of the input velocity (units per second). It bleeds off on
    /// its own, so this reads zero once a knockback has finished.
    /// </summary>
    public Vector2 ImpulseVelocity => _impulseVelocity;

    /// <summary>
    /// How fast an impulse bleeds off, in units per second squared. Exposed so anything that has to convert a
    /// knockback distance into an impulse speed (an enemy's swing, a trap) reads the motor's real value instead of
    /// keeping a copy that silently drifts when the motor is retuned.
    /// </summary>
    public float ImpulseDamping => impulseDamping;

    /// <summary>
    /// Feeds a knockback impulse into the motor velocity (D-009: this motor drives the CharacterController, so a
    /// hit has to push the velocity - a Rigidbody force would do nothing here). The impulse rides on top of the
    /// input velocity and bleeds off at <see cref="impulseDamping"/>. It is deliberately independent of
    /// <see cref="SpeedMultiplier"/>, so a hurtstun (multiplier 0) still carries the knockback, and the depth lock
    /// runs after it, so a knockback can never move the actor off the gameplay plane.
    /// </summary>
    public void ApplyImpulse(Vector2 impulse)
    {
        _impulseVelocity += impulse;
    }

    /// <summary>
    /// True while a scripted move (a dash) is driving the motor. While this holds, input acceleration is
    /// suspended and the distance budget set by <see cref="DriveScripted"/> decides the velocity. The distance
    /// budget is authoritative, so a slow frame cannot cut the travel short.
    /// </summary>
    public bool IsScripted => _scriptedRemaining > 0f && _scriptedVelocity.sqrMagnitude > 0f;

    /// <summary>Velocity the scripted move is travelling at (zero when no scripted move is running).</summary>
    public Vector2 ScriptedVelocity => IsScripted ? _scriptedVelocity : Vector2.zero;

    /// <summary>
    /// Drives the motor along <paramref name="velocity"/> until <paramref name="distance"/> metres have been
    /// covered (or <paramref name="seconds"/> have passed). Used by the dash: the distance budget keeps the
    /// travel exact, and routing it through CharacterController.Move keeps collisions working, so a wall still
    /// cuts a dash short while an open lane yields the full 3.5 m.
    /// </summary>
    public void DriveScripted(Vector2 velocity, float seconds, float distance)
    {
        _scriptedVelocity = velocity;
        _scriptedRemaining = Mathf.Max(0f, distance);

        // Safety net only: the distance budget ends the move. The window is deliberately several times the
        // requested duration so a long frame cannot truncate the travel before the budget is spent.
        _scriptedUntil = Time.time + Mathf.Max(seconds * 5f, 0.5f);

        // Report the scripted speed immediately so CurrentSpeed and the walk animation follow the dash
        // instead of the pre-dash locomotion velocity.
        if (_scriptedVelocity.sqrMagnitude > 0f)
            _velocity = _scriptedVelocity;
    }

    /// <summary>
    /// Ends a scripted move immediately; the next frame falls back to normal locomotion. The locomotion velocity
    /// is zeroed too, so a dash does not keep sliding at 19 m/s once its distance budget is spent.
    /// </summary>
    public void ClearScriptedVelocity()
    {
        _scriptedVelocity = Vector2.zero;
        _scriptedRemaining = 0f;
        _scriptedUntil = 0f;
        _velocity = Vector2.zero;
    }

    /// <summary>Facing to feed the sprite selector. Keeps the last direction after input stops.</summary>
    public Facing8 Facing { get; private set; } = Facing8.South;

    /// <summary>Raised only when the facing sector actually changes.</summary>
    public event Action<Facing8> FacingChanged;

    private void Awake()
    {
        // D-009: a CharacterController is the collision body (no Rigidbody, no gravity). RequireComponent
        // covers the Editor; this fallback covers an actor assembled from code at runtime.
        _controller = GetComponent<CharacterController>();
        if (_controller == null)
            _controller = gameObject.AddComponent<CharacterController>();

        _controller.height = FootprintHeight;
        _controller.radius = FootprintRadius;
        _controller.center = new Vector3(0f, FootprintCenterY, 0f);
        _controller.slopeLimit = 0f;
        _controller.stepOffset = 0f;
        _controller.minMoveDistance = 0f;

        Vector3 p = transform.position;
        p.z = lockedZ;
        transform.position = p;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        Vector2 raw = ReadMoveAxis();
        _hasInput = raw.sqrMagnitude > 1e-6f;
        if (_hasInput)
        {
            // Diagonal keys give a 1.414 long vector; clamp it to unit length so diagonals are
            // not faster. Sub-unit analog stick tilt is preserved so walk speed stays analog.
            _inputDirection = raw.sqrMagnitude > 1f ? raw.normalized : raw;
            if (!ActionLocked)
                SetFacing(Facing8Util.FromDirection(_inputDirection, Facing));
        }

        if (IsScripted)
        {
            StepScripted(dt);
        }
        else
        {
            Vector2 target = _hasInput ? _inputDirection * (speed * _speedMultiplier) : Vector2.zero;
            float rate = _hasInput ? acceleration : deceleration;
            _velocity = Vector2.MoveTowards(_velocity, target, rate * dt);
        }

        // Knockback rides on top of locomotion and bleeds off on its own (D-009: an impulse on the velocity,
        // never an AddForce). It survives a speed multiplier of 0, which is exactly the hurtstun case.
        if (_impulseVelocity.sqrMagnitude > 0f)
            _impulseVelocity = Vector2.MoveTowards(_impulseVelocity, Vector2.zero, impulseDamping * dt);

        if (_controller == null || (_velocity.sqrMagnitude <= 0f && _impulseVelocity.sqrMagnitude <= 0f))
            return;

        Vector2 move = _velocity + _impulseVelocity;
        Vector3 before = transform.position;
        Vector3 requested = new Vector3(move.x, move.y, 0f) * dt;
        CollisionFlags flags = _controller.Move(requested);

        // A blocked axis means the controller refused part of the sweep. Mirror that on the velocity so
        // CurrentSpeed reports the motion the actor actually got and the walk animation can follow it.
        if (flags != CollisionFlags.None)
        {
            Vector3 moved = transform.position - before;
            if (Mathf.Abs(moved.x) < Mathf.Abs(requested.x) - AxisTolerance)
            {
                _velocity.x = 0f;
                _impulseVelocity.x = 0f;
            }

            if (Mathf.Abs(moved.y) < Mathf.Abs(requested.y) - AxisTolerance)
            {
                _velocity.y = 0f;
                _impulseVelocity.y = 0f;
            }

            // A scripted move that runs into geometry ends there instead of grinding against the wall for the
            // rest of its window; the caller (PlayerDash) finishes and reports the distance actually covered.
            if (IsScripted)
                ClearScriptedVelocity();
        }

        // Keep the actor on the single gameplay plane even if the controller drifts in depth.
        Vector3 locked = transform.position;
        if (Mathf.Abs(locked.z - lockedZ) > 1e-6f)
        {
            locked.z = lockedZ;
            transform.position = locked;
        }
    }

    /// <summary>
    /// Spends one frame of the scripted distance budget. Velocity is derived from the remaining budget, not from
    /// dt integration, so the total travel is the distance that was requested.
    /// </summary>
    private void StepScripted(float dt)
    {
        float magnitude = _scriptedVelocity.magnitude;
        if (dt <= 0f || magnitude <= 0f || _scriptedRemaining <= 0f)
        {
            _velocity = Vector2.zero;
            return;
        }

        // The safety net fired (a stalled or blocked motor): drop the channel instead of driving forever.
        if (Time.time >= _scriptedUntil)
        {
            ClearScriptedVelocity();
            return;
        }

        float step = Mathf.Min(magnitude * dt, _scriptedRemaining);
        _velocity = _scriptedVelocity * (step / (magnitude * dt));
        _scriptedRemaining = Mathf.Max(0f, _scriptedRemaining - step);

        // Budget spent: stop dead instead of handing 19 m/s to the locomotion deceleration curve, which would
        // otherwise overshoot the 3.5 m the dash promised.
        if (_scriptedRemaining <= 0f)
            _velocity = Vector2.zero;
    }

    private void SetFacing(Facing8 next)
    {
        if (next == Facing)
            return;

        Facing = next;
        FacingChanged?.Invoke(next);
    }

#if ENABLE_INPUT_SYSTEM
    // ProjectSettings uses Active Input Handling = Input System Package (ENABLE_INPUT_SYSTEM),
    // so UnityEngine.Input would throw at runtime. Keyboard and gamepad both come from the new API.
    private static Vector2 ReadMoveAxis()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            float x = 0f;
            float y = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;
            if (x != 0f || y != 0f)
                return new Vector2(x, y);
        }

        Gamepad gamepad = Gamepad.current;
        return gamepad != null ? gamepad.leftStick.ReadValue() : Vector2.zero;
    }
#else
    // Fallback for a project switched back to the legacy Input Manager; excluded from
    // compilation while ENABLE_INPUT_SYSTEM is on, so it raises no obsolete-API warnings.
    private static Vector2 ReadMoveAxis()
    {
        float x = 0f;
        float y = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
        return new Vector2(x, y);
    }
#endif
}

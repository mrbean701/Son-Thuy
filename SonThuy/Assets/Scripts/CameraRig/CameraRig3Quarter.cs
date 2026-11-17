using UnityEngine;

/// <summary>
/// Orthographic follow camera for the 2.5D roguelike (D-001). The 3/4 look comes from the
/// eight-way sprite art (D-004), not from camera tilt, so pitch defaults to 0 and the rig looks
/// straight down -Z at the XY gameplay plane. Yaw 0 keeps world X horizontal on screen.
/// Attach to an empty GameObject: a Camera is added on Awake when none is present.
/// </summary>
[DisallowMultipleComponent]
public class CameraRig3Quarter : MonoBehaviour
{
    [Header("Lens")]
    [Tooltip("Camera driven by this rig. Left empty, the rig uses or adds a Camera on this GameObject.")]
    [SerializeField] private Camera targetCamera;

    [Tooltip("Half the visible height in world units. 7 matches the 20x14 arena in GDD-v0.1 §7.1.")]
    [SerializeField, Min(0.1f)] private float orthographicSize = 7f;

    [Header("3/4 rig")]
    [Tooltip("Tilt around X. 0 = camera faces the XY plane head-on, for 2D sprite art (project default)." +
             " Above 0 is only for scenes with a real 3D ground, because pitch > 0 squashes XY sprites by cos(pitch).")]
    [SerializeField, Range(0f, 80f)] private float pitch = 0f;

    [Tooltip("Rotation around Y. 0 keeps world X horizontal on screen.")]
    [SerializeField, Range(-45f, 45f)] private float yaw = 0f;

    [Tooltip("Distance from the camera to the look-at point, in world units.")]
    [SerializeField, Min(1f)] private float distance = 20f;

    [Header("Follow")]
    [Tooltip("Transform to follow. Left empty, the rig looks for a PlayerMotor8Way in the scene.")]
    [SerializeField] private Transform followTarget;

    [Tooltip("Look-at offset from the target, in world XY.")]
    [SerializeField] private Vector2 focusOffset = Vector2.zero;

    [Tooltip("SmoothDamp time in seconds. 0 snaps the camera to the target.")]
    [SerializeField, Min(0f)] private float followSmoothTime = 0.12f;

    [Header("Bounds clamp (world XY of the look-at point)")]
    [Tooltip("Keep the camera inside an arena. Disable for unbounded scenes.")]
    [SerializeField] private bool clampToBounds = false;

    [SerializeField] private Vector2 boundsMin = new Vector2(-10f, -6f);
    [SerializeField] private Vector2 boundsMax = new Vector2(10f, 6f);

    private Camera _camera;
    private Transform _target;
    private Vector3 _lookAt;
    private Vector3 _smoothVelocity;

    /// <summary>The camera this rig drives.</summary>
    public Camera Camera => _camera;

    /// <summary>World point the camera is pointed at after smoothing and clamping.</summary>
    public Vector3 LookAtPoint => _lookAt;

    /// <summary>Current 3/4 tilt in degrees.</summary>
    public float Pitch => pitch;

    private void Awake()
    {
        ResolveCamera();
        ResolveTarget();
        _lookAt = DesiredLookAt(_target != null ? _target.position : transform.position);
        ApplyRig();
        ApplyLens();
    }

    private void Start()
    {
        ResolveTarget();
    }

    private void OnValidate()
    {
        if (_camera != null)
            ApplyLens();
    }

    private void LateUpdate()
    {
        if (_target == null)
            ResolveTarget();

        Vector3 desired = DesiredLookAt(_target != null ? _target.position : _lookAt);
        _lookAt = followSmoothTime > 0f
            ? Vector3.SmoothDamp(_lookAt, desired, ref _smoothVelocity, followSmoothTime)
            : desired;

        // Clamp after smoothing so overshoot can never push the view outside the arena.
        if (clampToBounds)
            _lookAt = ClampToBounds(_lookAt);

        ApplyRig();
    }

    /// <summary>Binds a new follow target and snaps to it instead of easing from the old one.</summary>
    public void SetFollowTarget(Transform target)
    {
        _target = target;
        followTarget = target;
        _lookAt = DesiredLookAt(target != null ? target.position : _lookAt);
        _smoothVelocity = Vector3.zero;
        ApplyRig();
    }

    private void ResolveCamera()
    {
        _camera = targetCamera != null ? targetCamera : GetComponent<Camera>();
        if (_camera == null)
            _camera = gameObject.AddComponent<Camera>();
    }

    private void ResolveTarget()
    {
        _target = followTarget;
        if (_target != null)
            return;

        // FindAnyObjectByType, not FindFirstObjectByType: the latter is obsolete in Unity 6.
        PlayerMotor8Way player = FindAnyObjectByType<PlayerMotor8Way>();
        if (player != null)
            _target = player.transform;
    }

    private void ApplyLens()
    {
        if (_camera == null)
            return;

        _camera.orthographic = true;
        _camera.orthographicSize = orthographicSize;
        _camera.nearClipPlane = 0.1f;
        _camera.farClipPlane = distance * 2f + 10f;
    }

    private void ApplyRig()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rotation;
        transform.position = _lookAt - rotation * Vector3.forward * distance;
    }

    private Vector3 DesiredLookAt(Vector3 anchor)
    {
        Vector3 point = new Vector3(
            anchor.x + focusOffset.x,
            anchor.y + focusOffset.y,
            0f);
        return clampToBounds ? ClampToBounds(point) : point;
    }

    private Vector3 ClampToBounds(Vector3 point)
    {
        float minX = Mathf.Min(boundsMin.x, boundsMax.x);
        float maxX = Mathf.Max(boundsMin.x, boundsMax.x);
        float minY = Mathf.Min(boundsMin.y, boundsMax.y);
        float maxY = Mathf.Max(boundsMin.y, boundsMax.y);
        point.x = Mathf.Clamp(point.x, minX, maxX);
        point.y = Mathf.Clamp(point.y, minY, maxY);
        return point;
    }
}

using SonThuy.Combat;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonThuy.Game
{
    /// <summary>
    /// The only place that turns the player's keyboard/mouse into gameplay actions (GDD 2.3,
    /// docs/GDD-v0.1.md:121-129):
    ///   Attack = Mouse Left or J   Dash = Space or Shift   Skill = Mouse Right or K   Pause = Esc
    /// Per GDD L-5 Esc is pause and nothing else - it never dodges and never opens a menu.
    ///
    /// Why a separate component and not more code inside PlayerAttack/PlayerDash/PlayerSkill: those three are
    /// gameplay rules (frame data, GDD numbers) and stay input-agnostic, so the same rules run from a test, from
    /// the capture tooling and from the real keyboard. This bridge only READS input and calls the public request
    /// methods; it never changes damage, timings, cooldowns or speed.
    ///
    /// The four reads are protected virtual on purpose: a PlayMode test swaps them for a scripted subclass because
    /// batchmode never delivers a real key press (the Editor focus guard swallows it), so overriding is the only
    /// way to prove the wiring without faking input events.
    ///
    /// Not wired on purpose: E (interact) - GDD 2.3 lists it but the project has no interactable yet, so binding
    /// it would only produce a key that does nothing. Add it here when the first door/shrine exists.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerInputBridge : MonoBehaviour
    {
        /// <summary>Binding labels printed in the log, kept next to the code that reads them.</summary>
        public const string AttackKeyLabel = "J|MouseLeft";
        public const string DashKeyLabel = "Space|Shift";
        public const string SkillKeyLabel = "K|MouseRight";
        public const string PauseKeyLabel = "Esc";

        [Tooltip("Write one INPUT_REJECT line each time a press is refused, so a dead input is visible in Player.log.")]
        [SerializeField] private bool logRejects = true;

        private PlayerAttack _attack;
        private PlayerDash _dash;
        private PlayerSkill _skill;
        private PlayerMotor8Way _motor;
        private PlayerHealth _health;

        /// <summary>True while the bridge holds Time.timeScale at 0 (GDD L-5).</summary>
        public bool IsPaused { get; private set; }

        public PlayerAttack Attack => _attack;
        public PlayerDash Dash => _dash;
        public PlayerSkill Skill => _skill;
        public PlayerMotor8Way Motor => _motor;
        public PlayerHealth Health => _health;

        public int AttackCount { get; private set; }
        public int DashCount { get; private set; }
        public int SkillCount { get; private set; }
        public int PauseCount { get; private set; }
        public int RejectCount { get; private set; }
        public int InteractCount { get; private set; }

        /// <summary>True when every gameplay component the bridge drives was found on this GameObject.</summary>
        public bool IsWired => _attack != null && _dash != null && _skill != null && _motor != null;

        private void Awake()
        {
            Resolve();
        }

        /// <summary>
        /// Finds the components this bridge drives. Called from Awake and again from OnEnable, so a component
        /// added or replaced later (a test builds the player at runtime) is picked up without a scene reload.
        /// A missing one is a wiring bug, so it is reported loudly instead of silently dropping every press.
        /// </summary>
        public void Resolve()
        {
            _attack = GetComponent<PlayerAttack>();
            _dash = GetComponent<PlayerDash>();
            _skill = GetComponent<PlayerSkill>();
            _motor = GetComponent<PlayerMotor8Way>();
            _health = GetComponent<PlayerHealth>();

            if (_attack == null)
                Debug.LogError("[InputBridge] MISSING PlayerAttack on '" + name + "' - attack keys will do nothing");
            if (_dash == null)
                Debug.LogError("[InputBridge] MISSING PlayerDash on '" + name + "' - dash keys will do nothing");
            if (_skill == null)
                Debug.LogError("[InputBridge] MISSING PlayerSkill on '" + name + "' - skill keys will do nothing");
            if (_motor == null)
                Debug.LogError("[InputBridge] MISSING PlayerMotor8Way on '" + name + "' - dash has no motor to drive");
        }

        private void OnEnable()
        {
            Resolve();
        }

        private void OnDisable()
        {
            // A pause that outlives this component freezes the whole game with no way back.
            if (IsPaused)
                SetPaused(false);
        }

        private void Update()
        {
            // Pause is read first and always: while paused it is the only key that still works.
            if (PausePressed())
            {
                TogglePause();
                return;
            }

            bool attack = AttackPressed();
            bool dash = DashPressed();
            bool skill = SkillPressed();
            if (!attack && !dash && !skill)
                return;

            if (IsPaused)
            {
                Reject("action=any", "reason=paused");
                return;
            }

            // GDD 2.7 :206 - hurt -> dash never opens, and a stunned player must not start a cast either: the
            // hurtstun zeroes the motor and locks the action, so taking an action here would fight PlayerHealth.
            if (_health != null && (_health.IsDead || _health.IsHurtStunned))
            {
                Reject("action=any", "reason=" + (_health.IsDead ? "dead" : "stun"));
                return;
            }

            if (attack)
                DoAttack();
            if (dash)
                DoDash();
            if (skill)
                DoSkill();
        }

        /// <summary>Attack = Mouse Left or J (GDD 2.3).</summary>
        protected virtual bool AttackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.jKey.wasPressedThisFrame)
                return true;
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0);
#endif
        }

        /// <summary>Dash = Space or Shift (GDD 2.3).</summary>
        protected virtual bool DashPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return false;
            return keyboard.spaceKey.wasPressedThisFrame
                || keyboard.leftShiftKey.wasPressedThisFrame
                || keyboard.rightShiftKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space)
                || Input.GetKeyDown(KeyCode.LeftShift)
                || Input.GetKeyDown(KeyCode.RightShift);
#endif
        }

        /// <summary>Skill = Mouse Right or K (GDD 2.3).</summary>
        protected virtual bool SkillPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.kKey.wasPressedThisFrame)
                return true;
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.rightButton.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(1);
#endif
        }

        /// <summary>Pause = Esc, and Esc is pause only (GDD 2.3 / L-5).</summary>
        protected virtual bool PausePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        /// <summary>Flips the pause flag and the clock; the log line is the proof a build received the key.</summary>
        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        private void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            PauseCount++;
            Debug.LogFormat("[InputBridge] INPUT_PAUSE key={0} paused={1} timeScale={2:0.##}",
                PauseKeyLabel, paused, Time.timeScale);
        }

        private void DoAttack()
        {
            if (_attack == null)
                return;

            AttackCount++;
            PlayerAttack.AttackState before = _attack.State;
            _attack.RequestAttack();
            Debug.LogFormat("[InputBridge] INPUT_ATTACK key={0} state={1}->{2} combo={3} buffered={4}",
                AttackKeyLabel, before, _attack.State, _attack.ComboIndex, before != PlayerAttack.AttackState.Idle);
        }

        private void DoDash()
        {
            if (_dash == null)
                return;

            Vector2 facing = _motor != null ? Facing8Util.ToDirection(_motor.Facing) : Vector2.down;
            bool accepted = _dash.RequestDash();
            if (!accepted)
            {
                Reject("action=dash key=" + DashKeyLabel, "reason=" + DashRejectReason());
                return;
            }

            DashCount++;
            Debug.LogFormat("[InputBridge] INPUT_DASH key={0} chargesLeft={1}/{2} facing=({3:0.##},{4:0.##}) dist={5:0.##}m dur={6:0.##}s",
                DashKeyLabel, _dash.Charges, PlayerDash.MaxCharges, facing.x, facing.y,
                PlayerDash.DashDistance, PlayerDash.DashDuration);
        }

        private void DoSkill()
        {
            if (_skill == null)
                return;

            bool accepted = _skill.TryCast();
            if (!accepted)
            {
                Reject("action=skill key=" + SkillKeyLabel, "reason=" + SkillRejectReason());
                return;
            }

            SkillCount++;
            Debug.LogFormat("[InputBridge] INPUT_SKILL key={0} casts={1} cooldownUntil={2:0.###} cast={3:0.##}s",
                SkillKeyLabel, _skill.CastCount, _skill.CooldownUntil, PlayerSkill.CastSeconds);
        }

        private string DashRejectReason()
        {
            if (_dash.IsDashing)
                return "busy";
            if (_health != null && (_health.IsDead || _health.IsHurtStunned))
                return "stun";
            if (_dash.Charges <= 0)
                return "no_charge";
            return "unknown";
        }

        private string SkillRejectReason()
        {
            if (_skill.IsCasting)
                return "casting";
            if (_health != null && _health.IsDead)
                return "dead";
            if (!PlayerSkill.CooldownReady(Time.time, _skill.CooldownUntil))
                return "cooldown";
            if (_attack != null && _attack.IsAttacking)
                return "swing_window";
            return "unknown";
        }

        private void Reject(string what, string reason)
        {
            RejectCount++;
            if (!logRejects)
                return;

            Debug.LogFormat("[InputBridge] INPUT_REJECT {0} {1} dashCharges={2} skillReady={3} stunned={4}",
                what, reason, _dash != null ? _dash.Charges : -1,
                _skill != null && PlayerSkill.CooldownReady(Time.time, _skill.CooldownUntil),
                _health != null && _health.IsHurtStunned);
        }
    }
}

using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// Greybox training post: takes damage, logs every hit, flashes red for half a second and never
    /// heals. It exists so the combat slice can be seen (screenshot) and measured (test) before any
    /// enemy AI exists.
    /// </summary>
    [DisallowMultipleComponent]
    public class TrainingDummy : MonoBehaviour, IDamageable
    {
        [Tooltip("Hit points the post starts with.")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        [Tooltip("Tint applied for the flash. Team-screenshot friendly, never written back to the material asset.")]
        [SerializeField] private Color hitColor = new Color(0.88f, 0.18f, 0.18f, 1f);

        [Tooltip("How long the flash lasts, in seconds.")]
        [SerializeField, Min(0f)] private float hitFlashSeconds = 0.5f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private Renderer _renderer;
        private MaterialPropertyBlock _block;
        private bool _initialised;
        private float _flashUntil = float.NegativeInfinity;

        private float _health;

        /// <summary>
        /// Remaining hit points. Never regenerates. Lazy on read: Awake does not run outside play mode, so a
        /// tool or a test that inspects the post before its first hit must still see the full pool (100),
        /// not the default 0 of an untouched backing field.
        /// </summary>
        public float Health
        {
            get
            {
                EnsureInitialised();
                return _health;
            }
            private set => _health = value;
        }

        /// <summary>Hit points the post starts with.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>How many times the post has been hit.</summary>
        public int HitCount { get; private set; }

        /// <summary>True while the red flash is showing.</summary>
        public bool IsFlashing => Time.time < _flashUntil;

        /// <summary>Knockback of the most recent hit, for diagnostics.</summary>
        public Vector2 LastKnockback { get; private set; }

        private void Awake()
        {
            EnsureInitialised();
        }

        public void ApplyDamage(in DamageInfo info)
        {
            EnsureInitialised();

            Health -= info.Amount;
            HitCount++;
            LastKnockback = info.Knockback;

            // Evidence line for the combat slice; kept short and stable so a test log can grep it.
            Debug.LogFormat("[Dummy] hit dmg={0:0.##} hpAfter={1:0.##}", info.Amount, Health);

            Flash();
        }

        /// <summary>
        /// Show the hit flash without dealing damage. Only for screenshot/debug tooling; gameplay must go
        /// through <see cref="ApplyDamage"/>.
        /// </summary>
        public void Flash()
        {
            EnsureInitialised();
            _flashUntil = Time.time + hitFlashSeconds;
            SetTint(hitColor);
        }

        private void Update()
        {
            if (_flashUntil > float.NegativeInfinity && Time.time >= _flashUntil)
            {
                _flashUntil = float.NegativeInfinity;
                SetTint(null);
            }
        }

        /// <summary>
        /// Awake does not run for a scene object outside play mode, and the screenshot tool drives this
        /// component from the Editor, so initialisation has to be lazy as well as eager.
        /// </summary>
        private void EnsureInitialised()
        {
            if (_initialised)
                return;

            _initialised = true;
            Health = maxHealth;
            _renderer = GetComponentInChildren<Renderer>();
            _block = new MaterialPropertyBlock();
        }

        private void SetTint(Color? tint)
        {
            if (_renderer == null)
                return;

            if (!tint.HasValue)
            {
                // Empty block = whatever the material asset says (the purple greybox colour).
                _renderer.SetPropertyBlock(null);
                return;
            }

            if (_block == null)
                _block = new MaterialPropertyBlock();

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, tint.Value);
            _block.SetColor(ColorId, tint.Value);
            _renderer.SetPropertyBlock(_block);
        }
    }
}

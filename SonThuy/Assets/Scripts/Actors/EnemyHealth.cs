using System;
using UnityEngine;
using SonThuy.Combat;

namespace SonThuy.Actors
{
    /// <summary>
    /// Hit points and poise for one enemy (GDD 3.1/3.2). Every hit costs hit points and adds poise; when the
    /// poise pool fills the actor is staggered for a moment, which is what lets the player's combo interrupt a
    /// wind-up. At zero hit points the actor dies: the body is taken out of the world and the object is
    /// destroyed shortly after, so a room does not keep colliding with corpses.
    /// </summary>
    [DisallowMultipleComponent]
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        /// <summary>Thủy Binh pool (GDD 3.1: 40).</summary>
        public const float ThuyBinhMaxHealth = 40f;

        /// <summary>Thủy Binh poise pool: one hit fills it (GDD 3.2).</summary>
        public const int ThuyBinhMaxPoise = 1;

        /// <summary>Thủy Binh stagger length (GDD 3.2: 0.3 s).</summary>
        public const float ThuyBinhStaggerSeconds = 0.3f;

        [Tooltip("Hit points the actor starts with (GDD 3.1: Thủy Binh 40).")]
        [SerializeField, Min(1f)] private float maxHealth = ThuyBinhMaxHealth;

        [Tooltip("Poise pool: how many hits land before the actor is staggered (GDD 3.2: Thủy Binh 1).")]
        [SerializeField, Min(1)] private int maxPoise = ThuyBinhMaxPoise;

        [Tooltip("How long a full poise pool staggers the actor (GDD 3.2: Thủy Binh 0.3 s).")]
        [SerializeField, Min(0f)] private float staggerSeconds = ThuyBinhStaggerSeconds;

        [Tooltip("Seconds the corpse stays before the object is destroyed. Kept short; the body is disabled immediately.")]
        [SerializeField, Min(0f)] private float deathLingerSeconds = 0.6f;

        [Tooltip("Log prefix of this archetype; the brain uses the same label.")]
        [SerializeField] private string actorLabel = "ThuyBinh";

        private EnemyBrain _brain;
        private float _health;
        private int _poise;
        private bool _initialised;
        private bool _dead;
        private float _staggeredUntil = float.NegativeInfinity;

        /// <summary>Raised after every hit that lands, before a possible death.</summary>
        public event Action<EnemyHealth> Hit;

        /// <summary>Raised once, when hit points reach zero.</summary>
        public event Action<EnemyHealth> Died;

        /// <summary>
        /// Clock seam: the EditMode tests override this with a hand-driven clock so the stagger window can be
        /// asserted to the millisecond without waiting in real time.
        /// </summary>
        protected virtual float Now => Time.time;

        /// <summary>Hit points the actor started with.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>How many hits fill the poise pool.</summary>
        public int MaxPoise => maxPoise;

        /// <summary>Length of a stagger, in seconds.</summary>
        public float StaggerSeconds => staggerSeconds;

        /// <summary>True once the actor has died; death is sticky.</summary>
        public bool IsDead => _dead;

        /// <summary>Seconds remaining before the corpse is destroyed.</summary>
        public float DeathLingerSeconds => deathLingerSeconds;

        /// <summary>How many hits the actor has taken.</summary>
        public int HitCount { get; private set; }

        /// <summary>Poise accumulated towards the next stagger.</summary>
        public int Poise => _poise;

        /// <summary>Moment the current stagger ends (negative infinity when never staggered).</summary>
        public float StaggeredUntil => _staggeredUntil;

        /// <summary>True while a stagger is running.</summary>
        public bool IsStaggered => !_dead && Now < _staggeredUntil;

        /// <summary>Log prefix shared with the brain.</summary>
        public string ActorLabel => actorLabel;

        /// <summary>
        /// Remaining hit points. Lazy on read for the same reason TrainingDummy is: Awake does not run outside
        /// play mode, so an Editor tool that inspects the actor before its first hit must still see the pool.
        /// </summary>
        public float Health
        {
            get
            {
                EnsureInitialised();
                return _health;
            }
            private set => _health = Mathf.Max(0f, value);
        }

        private void Awake()
        {
            EnsureInitialised();
        }

        /// <summary>
        /// Stamps the archetype numbers. Code-built actors (a test probe, a spawner) call this so they always carry
        /// the GDD values instead of the field defaults of whatever component was added first.
        /// </summary>
        public void Configure(string label, float health, int poise, float stagger)
        {
            actorLabel = label;
            maxHealth = Mathf.Max(1f, health);
            maxPoise = Mathf.Max(1, poise);
            staggerSeconds = Mathf.Max(0f, stagger);

            if (!_initialised || HitCount == 0)
                Health = maxHealth;
        }

        public void ApplyDamage(in DamageInfo info)
        {
            EnsureInitialised();

            if (_dead)
                return;

            Health -= info.Amount;
            HitCount++;

            int cap = Mathf.Max(1, maxPoise);
            int accumulated = _poise + 1;
            bool staggered = accumulated >= cap;
            _poise = staggered ? 0 : accumulated;
            if (staggered)
                _staggeredUntil = Now + staggerSeconds;

            // Evidence line for the combat slice: one stable line per hit, so a log grep sees the whole fight.
            Debug.LogFormat("[{0}] HIT dmg={1:0.##} hpAfter={2:0.##} poise={3}/{4}", actorLabel, info.Amount, _health, accumulated, cap);

            Hit?.Invoke(this);

            // D-013: the hit also pushes the body. The brain owns the CharacterController, so it takes the impulse;
            // a corpse is not pushed, and a health component standing on its own (an EditMode probe) simply skips it.
            if (_health > 0f && Brain != null)
                Brain.ApplyKnockback(info.Knockback);

            if (_health <= 0f)
                Die();
        }

        private void Die()
        {
            if (_dead)
                return;

            _dead = true;
            _poise = 0;
            _staggeredUntil = float.NegativeInfinity;

            Debug.LogFormat("[{0}] DEATH hp=0 hits={1}", actorLabel, HitCount);

            Died?.Invoke(this);
            DisableBody();

            // Only in play mode: an Editor capture drives the component directly and must not destroy a scene object.
            if (Application.isPlaying)
                Destroy(gameObject, deathLingerSeconds);
        }

        /// <summary>
        /// Takes the corpse out of the simulation: no collisions, no controller, nothing drawn, so a dead enemy
        /// cannot block the player or soak another swing while the object waits to be destroyed.
        /// </summary>
        private void DisableBody()
        {
            var controller = GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            Collider[] colliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
                colliders[i].enabled = false;

            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].enabled = false;
        }

        /// <summary>
        /// The brain that moves this body, resolved lazily: a spawner may add the brain after the health, and an
        /// EditMode probe has none at all.
        /// </summary>
        private EnemyBrain Brain
        {
            get
            {
                if (_brain == null)
                    _brain = GetComponent<EnemyBrain>();
                return _brain;
            }
        }

        private void EnsureInitialised()
        {
            if (_initialised)
                return;

            _initialised = true;
            Health = maxHealth;
        }
    }
}

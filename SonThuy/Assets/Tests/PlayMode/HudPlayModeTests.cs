using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SonThuy.Combat;
using SonThuy.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// The P2 gate HUD. Every case reads the numbers back OUT of the rects that are on screen and logs them, so the
    /// report carries measurements rather than a claim:
    /// (a) a fresh player shows a full bar, two bright dots and a ready skill, (b) 8 damage moves the bar to 0.92,
    /// (c) one dash leaves exactly one bright dot and one grey, (d) a cast empties the skill bar and it refills with
    /// time, (e) a real uGUI raycast at the bar answers "none" - the HUD never eats a click - while the same probe
    /// with the raycaster forced on does hit, which proves the probe is alive.
    /// </summary>
    public class HudPlayModeTests
    {
        private const string SceneName = "Arena_03";
        private const string MeleeEnemyName = "ThuyBinh_01";
        private const string RangedEnemyName = "ThuyXa_01";

        private GameObject _player;
        private PlayerHealth _health;
        private PlayerDash _dash;
        private PlayerSkill _skill;
        private PlayerHud _hud;

        private InputSettings.BackgroundBehavior _savedBackground;
        private InputSettings.EditorInputBehaviorInPlayMode _savedEditorBehavior;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            if (InputSystem.settings != null)
            {
                _savedBackground = InputSystem.settings.backgroundBehavior;
                _savedEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            }

            AsyncOperation load = SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            while (!load.isDone)
                yield return null;

            yield return null;

            _player = GameObject.Find("Player");
            Assert.IsNotNull(_player, "the arena must contain a Player");

            _health = _player.GetComponent<PlayerHealth>();
            _dash = _player.GetComponent<PlayerDash>();
            _skill = _player.GetComponent<PlayerSkill>();
            _hud = Object.FindAnyObjectByType<PlayerHud>();

            Assert.IsNotNull(_health, "the Player must carry PlayerHealth");
            Assert.IsNotNull(_dash, "the Player must carry PlayerDash");
            Assert.IsNotNull(_skill, "the Player must carry PlayerSkill");
            Assert.IsNotNull(_hud, "the arena must carry the HUD");

            // The HUD must find the player without any wiring in the scene.
            float waited = 0f;
            while (!_hud.HasPlayer && waited < 2f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(_hud.HasPlayer, "the HUD must resolve PlayerHealth on its own");
            Assert.AreSame(_health, _hud.Health, "the HUD must read the scene player, not a copy");

            MuteSceneEnemy(MeleeEnemyName);
            MuteSceneEnemy(RangedEnemyName);

            _hud.Refresh();
        }

        [TearDown]
        public void TearDown()
        {
            if (InputSystem.settings != null)
            {
                InputSystem.settings.backgroundBehavior = _savedBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = _savedEditorBehavior;
            }
        }

        [UnityTest]
        public IEnumerator Start_ShowsFullHp_TwoDashCharges_AndAReadySkill()
        {
            _hud.Refresh();

            float hpFill = _hud.HpFillRatio;
            float skillFill = _hud.SkillFillRatio;
            int lit = _hud.LitCharges;

            Debug.LogFormat("[HudTest] HUD_START hpFill={0:0.000} dashLit={1} dashDark={2} skillFill={3:0.000} hp={4}/{5} charges={6}/{7}",
                hpFill, lit, _hud.DashDotCount - lit, skillFill, _health.Health, _health.MaxHealth, _dash.Charges, PlayerDash.MaxCharges);

            Assert.AreEqual(1f, hpFill, 0.01f, "a fresh player is at full health");
            Assert.AreEqual(PlayerDash.MaxCharges, lit, "both dash charges are bright");
            Assert.AreEqual(2, _hud.DashDotCount, "the HUD draws exactly two dash dots");
            Assert.GreaterOrEqual(skillFill, 0.99f, "the skill starts ready");
            Assert.AreEqual(PlayerHud.SegmentHealthy, _hud.HpSegment, "a full bar is green");

            yield return null;
        }

        [UnityTest]
        public IEnumerator Damage_MovesTheBar_ToNinetyTwoPercent()
        {
            Vector2 feet = _player.transform.position;
            _health.ApplyDamage(new DamageInfo(8f, feet + Vector2.up, Vector2.zero));
            yield return null;

            _hud.Refresh();

            float hpFill = _hud.HpFillRatio;
            Debug.LogFormat("[HudTest] HUD_DAMAGE hpFill={0:0.000} expected=0.920 hp={1}/{2} delta={3:0.000}",
                hpFill, _health.Health, _health.MaxHealth, Mathf.Abs(hpFill - 0.92f));

            Assert.AreEqual(92, _health.Health, "8 damage off 100");
            Assert.AreEqual(0.92f, hpFill, 0.02f, "the bar follows the health it reads");
        }

        [UnityTest]
        public IEnumerator Dash_LeavesOneBrightDot_AndOneGrey()
        {
            Assert.IsTrue(_dash.RequestDash(), "a fresh player can dash");

            float waited = 0f;
            while (_dash.IsDashing && waited < 1f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            _hud.Refresh();

            Color litColour = _hud.DashDotColour(0);
            Color spentColour = _hud.DashDotColour(1);
            Debug.LogFormat("[HudTest] HUD_DASH lit={0} dark={1} charges={2}/{3} litColour=({4:0.00},{5:0.00},{6:0.00}) spentColour=({7:0.00},{8:0.00},{9:0.00})",
                _hud.LitCharges, _hud.DashDotCount - _hud.LitCharges, _dash.Charges, PlayerDash.MaxCharges,
                litColour.r, litColour.g, litColour.b, spentColour.r, spentColour.g, spentColour.b);

            Assert.AreEqual(1, _dash.Charges, "one dash spends one charge");
            Assert.AreEqual(1, _hud.LitCharges, "one bright dot");
            Assert.AreEqual(1, _hud.DashDotCount - _hud.LitCharges, "one grey dot");
            Assert.AreEqual(PlayerHud.DashLitColour, litColour, "the spent side is not just a dimmed copy");
            Assert.AreEqual(PlayerHud.DashSpentColour, spentColour, "the spent dot is grey");
            Assert.AreNotEqual(litColour, spentColour, "bright and grey must differ");
        }

        [UnityTest]
        public IEnumerator Skill_EmptiesTheBar_ThenRefillsWithTime()
        {
            Assert.IsTrue(_skill.TryCast(), "a fresh player can cast");

            _hud.Refresh();
            float atCast = _hud.SkillFillRatio;
            float cooldownLeft = Mathf.Max(0f, _skill.CooldownUntil - Time.time);

            yield return new WaitForSeconds(1f);

            _hud.Refresh();
            float afterOneSecond = _hud.SkillFillRatio;

            Debug.LogFormat("[HudTest] HUD_SKILL atCast={0:0.000} cooldownLeft={1:0.000}s after1s={2:0.000} cooldownUntil={3:0.000} now={4:0.000}",
                atCast, cooldownLeft, afterOneSecond, _skill.CooldownUntil, Time.time);

            Assert.LessOrEqual(atCast, 0.02f, "a fresh cast empties the bar");
            Assert.Greater(afterOneSecond, atCast + 0.05f, "the bar refills with time");
            Assert.AreEqual(1f / PlayerSkill.CooldownSeconds, afterOneSecond, 0.06f, "about 1 s of an 8 s cooldown");
        }

        [UnityTest]
        public IEnumerator Input_ClickOverTheHud_IsNotSwallowed()
        {
            _hud.Refresh();

            bool raycaster = _hud.HasGraphicRaycaster;
            int raycastTargets = _hud.RaycastTargetCount;

            string shipped = _hud.RaycastProbe(false);
            string forced = _hud.RaycastProbe(true);

            Debug.LogFormat("[HudTest] HUD_INPUT RAYCAST target={0} control={1} raycastTargets={2} graphicRaycaster={3} graphics={4}",
                shipped, forced, raycastTargets, raycaster, _hud.GraphicCount);

            Assert.AreEqual(0, raycastTargets, "no HUD image may answer a pointer");
            Assert.IsFalse(raycaster, "the HUD canvas carries no GraphicRaycaster");
            Assert.AreEqual("<none>", shipped, "a click over the HUD hits nothing of the HUD");
            Assert.AreNotEqual("<none>", forced, "the probe is alive: forcing a raycaster does hit a HUD image");

            yield return null;

            Assert.IsFalse(_hud.HasGraphicRaycaster, "the forced raycaster is cleaned up again");
            Assert.AreEqual(0, _hud.RaycastTargetCount, "and no raycastTarget is left armed");
        }

        private static void MuteSceneEnemy(string name)
        {
            GameObject enemy = GameObject.Find(name);
            if (enemy != null)
                enemy.SetActive(false);
        }
    }
}

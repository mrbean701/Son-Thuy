using SonThuy.Combat;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonThuy.UI
{
    /// <summary>
    /// Minimal, art-free HUD (the P2 gate): hit points, the two dash charges and the skill cooldown.
    /// It only READS state through the public API of <see cref="PlayerHealth"/>, <see cref="PlayerDash"/> and
    /// <see cref="PlayerSkill"/> and keeps no copy of any number, so a bar can never disagree with the simulation.
    /// uGUI only, no TextMeshPro (batchmode would have to import TMP essentials), no font, no sprite asset: every
    /// widget is a plain <see cref="Image"/> and the round dash dot is a circle generated in code.
    /// The canvas carries no GraphicRaycaster and every image has raycastTarget = false, so the HUD never eats a click.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerHud : MonoBehaviour
    {
        public const float ReferenceWidth = 1920f;
        public const float ReferenceHeight = 1080f;
        public const float Margin = 24f;
        public const float HpWidth = 320f;
        public const float HpHeight = 24f;
        public const float DashDotSize = 18f;
        public const float DashDotGap = 8f;
        public const float SkillWidth = 120f;
        public const float SkillHeight = 10f;

        /// <summary>Above 60 % the bar is green, 30-60 % yellow, below 30 % red (task t47).</summary>
        public const float HealthyThreshold = 0.60f;
        public const float WoundedThreshold = 0.30f;

        public const int SegmentHealthy = 0;
        public const int SegmentWounded = 1;
        public const int SegmentCritical = 2;

        public static readonly Color HpHealthyColour = new Color(0.247f, 0.749f, 0.416f, 1f);
        public static readonly Color HpWoundedColour = new Color(0.909f, 0.757f, 0.227f, 1f);
        public static readonly Color HpCriticalColour = new Color(0.851f, 0.263f, 0.247f, 1f);
        public static readonly Color TrackColour = new Color(0.106f, 0.122f, 0.141f, 0.85f);
        public static readonly Color DashLitColour = new Color(0.184f, 0.827f, 0.752f, 1f);
        public static readonly Color DashSpentColour = new Color(0.373f, 0.400f, 0.427f, 0.85f);
        public static readonly Color SkillFillColour = new Color(0.180f, 0.827f, 0.753f, 1f);

        private Canvas _canvas;
        private Image _hpTrack;
        private Image _hpFill;
        private Image _skillFill;
        private Image[] _dashDots;
        private bool _built;
        private static Sprite _circleSprite;

        /// <summary>True once the widget tree exists (Awake in play, or an explicit <see cref="EnsureBuilt"/>).</summary>
        public bool IsBuilt => _built;

        /// <summary>The player actually being followed; null until the scene has a <see cref="PlayerHealth"/>.</summary>
        public bool HasPlayer => Health != null;

        public PlayerHealth Health { get; private set; }

        public PlayerDash Dash { get; private set; }

        public PlayerSkill Skill { get; private set; }

        /// <summary>Width of the hit point fill, 0..1, read back from the rect that is on screen.</summary>
        public float HpFillRatio => _hpFill != null ? _hpFill.rectTransform.anchorMax.x : 0f;

        /// <summary>Colour band currently shown: 0 healthy, 1 wounded, 2 critical.</summary>
        public int HpSegment { get; private set; }

        public Color HpColour => _hpFill != null ? _hpFill.color : Color.clear;

        public int DashDotCount => _dashDots == null ? 0 : _dashDots.Length;

        /// <summary>How many dash dots are drawn bright; the rest are grey.</summary>
        public int LitCharges { get; private set; }

        /// <summary>Colour of one dash dot as drawn (index 0 is the leftmost, the one spent last).</summary>
        public Color DashDotColour(int index)
        {
            EnsureBuilt();
            if (_dashDots == null || index < 0 || index >= _dashDots.Length)
                return Color.clear;

            return _dashDots[index].color;
        }

        /// <summary>Skill bar fill, 0..1, read back from the rect that is on screen (1 = ready).</summary>
        public float SkillFillRatio => _skillFill != null ? _skillFill.rectTransform.anchorMax.x : 0f;

        public int GraphicCount { get; private set; }

        /// <summary>Images that would answer a pointer; the HUD must always report 0.</summary>
        public int RaycastTargetCount { get; private set; }

        public bool HasGraphicRaycaster => _canvas != null && _canvas.GetComponent<GraphicRaycaster>() != null;

        public Canvas Canvas => _canvas;

        /// <summary>Clock seam, same pattern as the gameplay components.</summary>
        protected virtual float Now => Time.time;

        private void Awake()
        {
            EnsureBuilt();
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void OnDestroy()
        {
            if (_circleSprite != null && _circleSprite.texture != null)
                DestroyNow(_circleSprite.texture);
            if (_circleSprite != null)
                DestroyNow(_circleSprite);
            _circleSprite = null;
        }

        /// <summary>
        /// Builds the canvas and the widgets once. Called from Awake in play and explicitly by the EditMode capture,
        /// because the editor never runs Awake.
        /// </summary>
        public void EnsureBuilt()
        {
            if (_built)
                return;

            _built = true;

            GameObject canvasGo = new GameObject("HudCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);

            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceCamera;
            _canvas.worldCamera = ResolveCamera();
            if (_canvas.worldCamera == null)
            {
                // Headless editing with no camera at all: overlay still draws and the layout maths is identical.
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            _canvas.planeDistance = 10f;
            _canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // No GraphicRaycaster on purpose: the canvas must stay invisible to the pointer.

            _hpTrack = CreateImage("HpTrack", canvasGo.transform, TrackColour, HpWidth, HpHeight,
                new Vector2(Margin, -Margin));
            _hpFill = CreateFill("HpFill", _hpTrack.transform, HpHealthyColour);

            float dotTop = -(Margin + HpHeight + DashDotGap);
            _dashDots = new Image[PlayerDash.MaxCharges];
            for (int i = 0; i < _dashDots.Length; i++)
            {
                _dashDots[i] = CreateImage("DashDot" + i, canvasGo.transform, DashLitColour, DashDotSize, DashDotSize,
                    new Vector2(Margin + i * (DashDotSize + DashDotGap), dotTop));
                _dashDots[i].sprite = CircleSprite;
            }

            float skillTop = dotTop - DashDotSize - DashDotGap;
            Image skillTrack = CreateImage("SkillTrack", canvasGo.transform, TrackColour, SkillWidth, SkillHeight,
                new Vector2(Margin, skillTop));
            _skillFill = CreateFill("SkillFill", skillTrack.transform, SkillFillColour);

            RefreshRaycastFacts();
        }

        /// <summary>Recomputes every bar from the live components. Cheap enough to run once a frame.</summary>
        public void Refresh()
        {
            EnsureBuilt();
            ResolveReferences();

            if (Health != null)
            {
                float max = Mathf.Max(1, Health.MaxHealth);
                float ratio = Mathf.Clamp01(Health.Health / max);
                HpSegment = ratio > HealthyThreshold
                    ? SegmentHealthy
                    : (ratio >= WoundedThreshold ? SegmentWounded : SegmentCritical);
                if (_hpFill != null)
                {
                    _hpFill.color = HpSegment == SegmentHealthy
                        ? HpHealthyColour
                        : (HpSegment == SegmentWounded ? HpWoundedColour : HpCriticalColour);
                    SetFill(_hpFill, ratio);
                }
            }

            if (Dash != null && _dashDots != null)
            {
                LitCharges = Mathf.Clamp(Dash.Charges, 0, _dashDots.Length);
                for (int i = 0; i < _dashDots.Length; i++)
                    _dashDots[i].color = i < LitCharges ? DashLitColour : DashSpentColour;
            }

            if (Skill != null && _skillFill != null)
            {
                float remaining = Mathf.Max(0f, Skill.CooldownUntil - Now);
                SetFill(_skillFill, Mathf.Clamp01(1f - remaining / PlayerSkill.CooldownSeconds));
            }

            RefreshRaycastFacts();
        }

        /// <summary>
        /// Fires a real uGUI raycast at the middle of the hit point bar. <paramref name="forceBlocking"/> temporarily
        /// arms a GraphicRaycaster and raycastTarget so the caller can prove the probe itself is alive; the shipped
        /// configuration must always answer "none".
        /// </summary>
        public string RaycastProbe(bool forceBlocking)
        {
            EnsureBuilt();

            GraphicRaycaster raycaster = null;
            bool[] previousTargets = null;
            if (forceBlocking)
            {
                Image[] images = GetComponentsInChildren<Image>(true);
                previousTargets = new bool[images.Length];
                for (int i = 0; i < images.Length; i++)
                {
                    previousTargets[i] = images[i].raycastTarget;
                    images[i].raycastTarget = true;
                }

                raycaster = _canvas.gameObject.GetComponent<GraphicRaycaster>();
                if (raycaster == null)
                    raycaster = _canvas.gameObject.AddComponent<GraphicRaycaster>();

                Canvas.ForceUpdateCanvases();
            }

            Vector2 point = ScreenPointOfProbe();
            string target = ProbeAt(point);

            if (forceBlocking)
            {
                Image[] images = GetComponentsInChildren<Image>(true);
                for (int i = 0; i < images.Length && previousTargets != null && i < previousTargets.Length; i++)
                    images[i].raycastTarget = previousTargets[i];
                if (raycaster != null)
                    DestroyNow(raycaster);
                RefreshRaycastFacts();
            }

            return target;
        }

        private Vector2 ScreenPointOfProbe()
        {
            if (_hpTrack == null)
                return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            Camera eventCamera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _canvas.worldCamera
                : null;
            return RectTransformUtility.WorldToScreenPoint(eventCamera, _hpTrack.transform.position);
        }

        private string ProbeAt(Vector2 screenPoint)
        {
            EventSystem system = EventSystem.current;
            GameObject temporary = null;
            if (system == null)
            {
                temporary = new GameObject("HudProbeEventSystem");
                system = temporary.AddComponent<EventSystem>();
            }

            string target = "<none>";
            try
            {
                PointerEventData data = new PointerEventData(system) { position = screenPoint };
                var hits = new System.Collections.Generic.List<RaycastResult>();
                system.RaycastAll(data, hits);
                if (hits.Count > 0 && hits[0].gameObject != null)
                    target = hits[0].gameObject.name;
            }
            finally
            {
                if (temporary != null)
                    DestroyNow(temporary);
            }

            return target;
        }

        private void RefreshRaycastFacts()
        {
            Image[] images = GetComponentsInChildren<Image>(true);
            GraphicCount = images.Length;
            int targets = 0;
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i].raycastTarget)
                    targets++;
            }

            RaycastTargetCount = targets;
        }

        private void ResolveReferences()
        {
            if (Health == null)
                Health = Object.FindAnyObjectByType<PlayerHealth>();
            if (Dash == null)
                Dash = Object.FindAnyObjectByType<PlayerDash>();
            if (Skill == null)
                Skill = Object.FindAnyObjectByType<PlayerSkill>();
        }

        private static Camera ResolveCamera()
        {
            Camera main = Camera.main;
            if (main != null)
                return main;

            Camera[] cameras = Object.FindObjectsByType<Camera>();
            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != null && cameras[i].enabled && cameras[i].gameObject.activeInHierarchy)
                    return cameras[i];
            }

            return cameras.Length > 0 ? cameras[0] : null;
        }

        private static Sprite CircleSprite
        {
            get
            {
                if (_circleSprite == null)
                    _circleSprite = CreateCircleSprite(64);
                return _circleSprite;
            }
        }

        private static Sprite CreateCircleSprite(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "HudCircle"
            };

            float centre = (size - 1) * 0.5f;
            float radius = size * 0.5f - 1f;
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - centre;
                    float dy = y - centre;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - distance);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Image CreateImage(string name, Transform parent, Color colour, float width, float height,
            Vector2 anchoredPosition)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = anchoredPosition;
            rect.localScale = Vector3.one;

            Image image = go.AddComponent<Image>();
            image.color = colour;
            image.raycastTarget = false;
            image.type = Image.Type.Simple;
            return image;
        }

        private static Image CreateFill(string name, Transform parent, Color colour)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0f, 0.5f);
            rect.localScale = Vector3.one;

            Image image = go.AddComponent<Image>();
            image.color = colour;
            image.raycastTarget = false;
            image.type = Image.Type.Simple;
            return image;
        }

        private static void SetFill(Image image, float ratio)
        {
            RectTransform rect = image.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void DestroyNow(Object victim)
        {
            if (victim == null)
                return;

            if (Application.isPlaying)
                Destroy(victim);
            else
                DestroyImmediate(victim);
        }
    }
}

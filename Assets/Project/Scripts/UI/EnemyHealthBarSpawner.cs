using ActionCombat.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace ActionCombat.UI
{
    /// <summary>
    /// Automatically creates a world-space health bar Canvas above any entity
    /// with a HealthComponent. No prefab needed — builds UI at runtime.
    /// 
    /// Attach to any enemy or entity that should display a floating health bar.
    /// Shows on first damage, hides when full health (optional).
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyHealthBarSpawner : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float heightOffset = 2.2f;
        [SerializeField] private float barWidth = 1.0f;
        [SerializeField] private float barHeight = 0.12f;
        [SerializeField] private bool showOnlyWhenDamaged = true;
        [SerializeField] private float hideDelay = 3f;

        [Header("Colors")]
        [SerializeField] private Color healthColor = new Color(0.15f, 0.85f, 0.15f);
        [SerializeField] private Color damagedColor = new Color(0.85f, 0.15f, 0.15f);
        [SerializeField] private Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        [SerializeField] private Color ghostColor = new Color(0.85f, 0.85f, 0.15f, 0.5f);

        private HealthComponent health;
        private Canvas canvas;
        private Image fillBar;
        private Image ghostBar;
        private Image nameBackground;
        private float ghostFillAmount = 1f;
        private float hideTimer;
        private bool hasBeenDamaged;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            BuildHealthBarUI();

            health.OnDamaged += OnDamaged;
            health.OnHealthChanged += OnHealthChanged;

            if (showOnlyWhenDamaged)
                canvas.enabled = false;
        }

        private void BuildHealthBarUI()
        {
            // Create Canvas
            GameObject canvasObj = new GameObject("HealthBarCanvas");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = Vector3.up * heightOffset;

            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(barWidth, barHeight + 0.05f);
            canvasRect.localScale = Vector3.one * 0.01f; // Scale down for world space

            canvasObj.AddComponent<CanvasScaler>();

            // Background
            GameObject bgObj = CreateUIImage("Background", canvasObj.transform, backgroundColor);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // Ghost bar (delayed damage indicator)
            GameObject ghostObj = CreateUIImage("GhostBar", canvasObj.transform, ghostColor);
            ghostBar = ghostObj.GetComponent<Image>();
            ghostBar.type = Image.Type.Filled;
            ghostBar.fillMethod = Image.FillMethod.Horizontal;
            ghostBar.fillAmount = 1f;
            RectTransform ghostRect = ghostObj.GetComponent<RectTransform>();
            SetBarAnchors(ghostRect);

            // Health fill bar
            GameObject fillObj = CreateUIImage("FillBar", canvasObj.transform, healthColor);
            fillBar = fillObj.GetComponent<Image>();
            fillBar.type = Image.Type.Filled;
            fillBar.fillMethod = Image.FillMethod.Horizontal;
            fillBar.fillAmount = 1f;
            RectTransform fillRect = fillObj.GetComponent<RectTransform>();
            SetBarAnchors(fillRect);

            // Enemy name text (uses UnityEngine.UI.Text for compatibility)
            GameObject nameObj = new GameObject("EnemyName");
            nameObj.transform.SetParent(canvasObj.transform, false);
            var nameText = nameObj.AddComponent<UnityEngine.UI.Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.text = gameObject.name.Replace("Enemy_", "").Replace("_", " ");
            nameText.fontSize = 10;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.color = Color.white;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0f, 1f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.pivot = new Vector2(0.5f, 0f);
            nameRect.offsetMin = new Vector2(0f, 2f);
            nameRect.offsetMax = new Vector2(0f, 16f);
        }

        private GameObject CreateUIImage(string name, Transform parent, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Image img = obj.AddComponent<Image>();
            img.color = color;
            return obj;
        }

        private void SetBarAnchors(RectTransform rect)
        {
            rect.anchorMin = new Vector2(0.02f, 0.1f);
            rect.anchorMax = new Vector2(0.98f, 0.9f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void Update()
        {
            if (canvas == null) return;

            // Face camera
            if (Camera.main != null)
                canvas.transform.forward = Camera.main.transform.forward;

            // Smooth ghost bar
            if (ghostBar != null && fillBar != null)
            {
                ghostFillAmount = Mathf.MoveTowards(ghostFillAmount, fillBar.fillAmount, 1.5f * Time.deltaTime);
                ghostBar.fillAmount = ghostFillAmount;
            }

            // Hide after delay
            if (showOnlyWhenDamaged && hasBeenDamaged && health.NormalisedHealth >= 1f)
            {
                hideTimer -= Time.deltaTime;
                if (hideTimer <= 0f)
                {
                    canvas.enabled = false;
                    hasBeenDamaged = false;
                }
            }
        }

        private void OnDamaged(DamageData data)
        {
            if (!canvas.enabled)
            {
                canvas.enabled = true;
                hasBeenDamaged = true;
            }
            hideTimer = hideDelay;
        }

        private void OnHealthChanged(float current, float max)
        {
            if (fillBar == null) return;

            float normalised = max > 0f ? current / max : 0f;
            fillBar.fillAmount = normalised;

            // Color lerp: green -> red
            fillBar.color = Color.Lerp(damagedColor, healthColor, normalised);
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.OnDamaged -= OnDamaged;
                health.OnHealthChanged -= OnHealthChanged;
            }
        }
    }
}

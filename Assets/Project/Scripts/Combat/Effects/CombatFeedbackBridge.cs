using ActionCombat.UI;
using UnityEngine;

namespace ActionCombat.Combat.Effects
{
    /// <summary>
    /// Attach to any entity (player or enemy) that should trigger
    /// visual feedback when hit. Connects HealthComponent events
    /// to HitStop, ScreenShake, DamagePopups, and Hit VFX automatically.
    /// 
    /// No prefab assignment needed — uses HitSparkFactory for procedural VFX.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class CombatFeedbackBridge : MonoBehaviour
    {
        [Header("Feature Toggles")]
        [SerializeField] private bool triggerHitStop = true;
        [SerializeField] private bool triggerScreenShake = true;
        [SerializeField] private bool triggerDamagePopup = true;
        [SerializeField] private bool triggerHitVFX = true;
        [SerializeField] private bool triggerHitFlash = true;

        [Header("Override VFX (leave empty for procedural sparks)")]
        [SerializeField] private GameObject hitVFXPrefab;
        [SerializeField] private float vfxLifetime = 0.5f;

        [Header("Hit Flash")]
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float flashDuration = 0.08f;

        private HealthComponent health;
        private Renderer[] renderers;
        private Color[][] originalColors;
        private float flashTimer;
        private bool isFlashing;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            health.OnDamaged += OnDamaged;

            // Cache renderers for hit flash
            renderers = GetComponentsInChildren<Renderer>();
            CacheOriginalColors();
        }

        private void Update()
        {
            if (isFlashing)
            {
                flashTimer -= Time.deltaTime;
                if (flashTimer <= 0f)
                {
                    RestoreOriginalColors();
                    isFlashing = false;
                }
            }
        }

        private void OnDamaged(DamageData data)
        {
            if (triggerHitStop)
                HitStop.Trigger(data.Type);

            if (triggerScreenShake)
                ScreenShake.Trigger(data.Type);

            if (triggerDamagePopup)
                DamagePopupSpawner.Spawn(data.BaseDamage, data.HitPoint, data.Type);

            if (triggerHitVFX)
            {
                if (hitVFXPrefab != null)
                {
                    // Use assigned prefab
                    GameObject vfx = Instantiate(hitVFXPrefab, data.HitPoint, Quaternion.identity);
                    Destroy(vfx, vfxLifetime);
                }
                else
                {
                    // Use procedural hit sparks — no prefab needed
                    HitSparkFactory.SpawnHitSpark(data.HitPoint, data.HitDirection, data.Type);
                }
            }

            if (triggerHitFlash)
            {
                ApplyFlash();
            }
        }

        private void CacheOriginalColors()
        {
            originalColors = new Color[renderers.Length][];
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] mats = renderers[i].materials;
                originalColors[i] = new Color[mats.Length];
                for (int j = 0; j < mats.Length; j++)
                {
                    if (mats[j].HasProperty("_Color"))
                        originalColors[i][j] = mats[j].color;
                    else if (mats[j].HasProperty("_BaseColor"))
                        originalColors[i][j] = mats[j].GetColor("_BaseColor");
                    else
                        originalColors[i][j] = Color.white;
                }
            }
        }

        private void ApplyFlash()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] mats = renderers[i].materials;
                for (int j = 0; j < mats.Length; j++)
                {
                    if (mats[j].HasProperty("_Color"))
                        mats[j].color = flashColor;
                    else if (mats[j].HasProperty("_BaseColor"))
                        mats[j].SetColor("_BaseColor", flashColor);
                }
            }
            flashTimer = flashDuration;
            isFlashing = true;
        }

        private void RestoreOriginalColors()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] mats = renderers[i].materials;
                for (int j = 0; j < mats.Length; j++)
                {
                    if (mats[j].HasProperty("_Color"))
                        mats[j].color = originalColors[i][j];
                    else if (mats[j].HasProperty("_BaseColor"))
                        mats[j].SetColor("_BaseColor", originalColors[i][j]);
                }
            }
        }

        private void OnDestroy()
        {
            if (health != null)
                health.OnDamaged -= OnDamaged;
        }
    }
}

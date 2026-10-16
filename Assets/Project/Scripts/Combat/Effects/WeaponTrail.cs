using UnityEngine;

namespace ActionCombat.Combat.Effects
{
    /// <summary>
    /// Renders a weapon swing trail using a Trail Renderer.
    /// Activated/deactivated by attack states to show the arc of each swing.
    /// Attach to a child transform at the weapon tip position.
    /// 
    /// Setup: Create an empty child on the player (or weapon bone) named "WeaponTrailPoint",
    /// position it where the weapon tip would be. This script adds a TrailRenderer at runtime.
    /// </summary>
    public class WeaponTrail : MonoBehaviour
    {
        [Header("Trail Settings")]
        [SerializeField] private float trailTime = 0.15f;
        [SerializeField] private float startWidth = 0.3f;
        [SerializeField] private float endWidth = 0.01f;
        [SerializeField] private Color startColor = new Color(1f, 1f, 1f, 0.8f);
        [SerializeField] private Color endColor = new Color(0.5f, 0.8f, 1f, 0f);

        [Header("Light Attack")]
        [SerializeField] private Color lightAttackColor = new Color(0.7f, 0.9f, 1f, 0.8f);

        [Header("Heavy Attack")]
        [SerializeField] private Color heavyAttackColor = new Color(1f, 0.4f, 0.2f, 0.9f);
        [SerializeField] private float heavyTrailWidth = 0.5f;

        private TrailRenderer trail;
        private bool isInitialised;

        private void Awake()
        {
            SetupTrail();
        }

        private void SetupTrail()
        {
            trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = trailTime;
            trail.startWidth = startWidth;
            trail.endWidth = endWidth;
            trail.numCapVertices = 3;
            trail.numCornerVertices = 3;
            trail.generateLightingData = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;

            // Use additive shader for glowing trail effect
            Material trailMat = new Material(Shader.Find("Particles/Standard Unlit"));
            if (trailMat.shader == null)
                trailMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));

            trailMat.SetFloat("_Mode", 1); // Additive
            trail.material = trailMat;

            SetColors(startColor, endColor);

            // Start hidden
            trail.emitting = false;
            trail.Clear();
            isInitialised = true;
        }

        /// <summary>
        /// Start emitting the trail. Call at the beginning of an attack's active frames.
        /// </summary>
        public void StartTrail(bool isHeavy = false)
        {
            if (!isInitialised) return;

            trail.Clear();

            if (isHeavy)
            {
                SetColors(heavyAttackColor, new Color(heavyAttackColor.r, heavyAttackColor.g, heavyAttackColor.b, 0f));
                trail.startWidth = heavyTrailWidth;
            }
            else
            {
                SetColors(lightAttackColor, new Color(lightAttackColor.r, lightAttackColor.g, lightAttackColor.b, 0f));
                trail.startWidth = startWidth;
            }

            trail.emitting = true;
        }

        /// <summary>
        /// Stop emitting. The existing trail fades naturally.
        /// </summary>
        public void StopTrail()
        {
            if (!isInitialised) return;
            trail.emitting = false;
        }

        private void SetColors(Color start, Color end)
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(start, 0f),
                    new GradientColorKey(end, 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(start.a, 0f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            trail.colorGradient = gradient;
        }
    }
}

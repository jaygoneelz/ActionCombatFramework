using UnityEngine;

namespace ActionCombat.Combat.Effects
{
    /// <summary>
    /// Creates hit spark particle systems at runtime via code.
    /// No prefab required — generates professional-looking hit VFX procedurally.
    /// 
    /// Usage: Call HitSparkFactory.CreateHitSpark(position, normal) to spawn a burst.
    /// The factory creates a ParticleSystem configured for a radial spark burst
    /// with secondary smoke puff. Auto-destroys after playing.
    /// </summary>
    public static class HitSparkFactory
    {
        /// <summary>
        /// Spawn a burst of hit sparks at the given position.
        /// </summary>
        public static void SpawnHitSpark(Vector3 position, Vector3 hitNormal, DamageType type = DamageType.Light)
        {
            GameObject sparkObj = new GameObject("HitSpark");
            sparkObj.transform.position = position;

            if (hitNormal.sqrMagnitude > 0.01f)
                sparkObj.transform.rotation = Quaternion.LookRotation(hitNormal);

            // Main spark particles
            ParticleSystem ps = sparkObj.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = 0.3f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.08f);
            main.gravityModifier = 2f;
            main.maxParticles = 30;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;

            // Color by damage type
            Color sparkColor;
            int burstCount;
            switch (type)
            {
                case DamageType.Heavy:
                    sparkColor = new Color(1f, 0.5f, 0.1f); // Orange
                    burstCount = 25;
                    break;
                case DamageType.Critical:
                    sparkColor = new Color(1f, 0.2f, 0.2f); // Red
                    burstCount = 30;
                    break;
                default:
                    sparkColor = new Color(1f, 0.9f, 0.5f); // Yellow-white
                    burstCount = 15;
                    break;
            }

            main.startColor = new ParticleSystem.MinMaxGradient(
                sparkColor,
                new Color(sparkColor.r, sparkColor.g, sparkColor.b, 0.5f));

            // Emission — single burst
            var emission = ps.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(0f, (short)burstCount)
            });

            // Shape — hemisphere facing hit normal
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.1f;

            // Size over lifetime — shrink
            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve();
            sizeCurve.AddKey(0f, 1f);
            sizeCurve.AddKey(1f, 0f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            // Color over lifetime — fade out
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(sparkColor, 0f),
                    new GradientColorKey(sparkColor * 0.5f, 1f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 0.8f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(grad);

            // Renderer — use default particle material
            var renderer = sparkObj.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2f;
            renderer.velocityScale = 0.1f;

            // Use built-in default particle material
            Material particleMat = new Material(Shader.Find("Particles/Standard Unlit"));
            if (particleMat.shader != null)
            {
                particleMat.SetFloat("_Mode", 1); // Additive blending
            }
            renderer.material = particleMat;

            ps.Play();

            // Auto-destroy after particles finish
            Object.Destroy(sparkObj, main.duration + main.startLifetime.constantMax + 0.1f);
        }
    }
}

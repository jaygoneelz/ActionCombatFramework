using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;

namespace ActionCombat.Editor
{
    /// <summary>
    /// Complete visual upgrade for the Action Combat Framework.
    /// Sets up URP post-processing, upgraded materials, and arena lighting
    /// to make the project portfolio-presentable.
    ///
    /// Usage: ActionCombat > Visual Upgrade > Full Setup
    /// </summary>
    public static class VisualUpgradeSetup
    {
        private const string ArtPath = "Assets/Project/Art";
        private const string MatPath = "Assets/Project/Art/Materials";
        private const string PPPath  = "Assets/Project/Art/PostProcessing";

        // ===========================
        //  FULL SETUP (runs everything)
        // ===========================
        [MenuItem("ActionCombat/Visual Upgrade/Full Setup")]
        public static void FullSetup()
        {
            EnsureFolder(MatPath);
            EnsureFolder(PPPath);
            CreateURPMaterials();
            CreatePostProcessingProfile();
            UpgradeArenaLighting();
            SetupFog();
            UnityEngine.Debug.Log("[VisualUpgrade] Full visual upgrade complete!");
        }

        // ===========================
        //  URP MATERIALS
        // ===========================
        [MenuItem("ActionCombat/Visual Upgrade/Create URP Materials")]
        public static void CreateURPMaterials()
        {
            EnsureFolder(MatPath);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                UnityEngine.Debug.LogError("[VisualUpgrade] URP Lit shader not found. Ensure URP is installed.");
                return;
            }

            // --- Arena Floor: dark stone with subtle metallic ---
            var floor = new Material(urpLit);
            floor.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
            floor.SetFloat("_Smoothness", 0.7f);
            floor.SetFloat("_Metallic", 0.1f);
            // Emission for subtle glow lines
            floor.EnableKeyword("_EMISSION");
            floor.SetColor("_EmissionColor", new Color(0.02f, 0.04f, 0.08f));
            SaveMaterial(floor, MatPath + "/M_ArenaFloor.mat");

            // --- Arena Walls: dark blue-grey ---
            var wall = new Material(urpLit);
            wall.SetColor("_BaseColor", new Color(0.12f, 0.11f, 0.15f));
            wall.SetFloat("_Smoothness", 0.3f);
            wall.SetFloat("_Metallic", 0.0f);
            SaveMaterial(wall, MatPath + "/M_ArenaWall.mat");

            // --- Pillars: weathered stone ---
            var pillar = new Material(urpLit);
            pillar.SetColor("_BaseColor", new Color(0.2f, 0.18f, 0.16f));
            pillar.SetFloat("_Smoothness", 0.2f);
            pillar.SetFloat("_Metallic", 0.0f);
            SaveMaterial(pillar, MatPath + "/M_ArenaPillar.mat");

            // --- Combat Ring: subtle red glow ---
            var ring = new Material(urpLit);
            ring.SetColor("_BaseColor", new Color(0.15f, 0.05f, 0.03f));
            ring.SetFloat("_Smoothness", 0.8f);
            ring.SetFloat("_Metallic", 0.0f);
            ring.EnableKeyword("_EMISSION");
            ring.SetColor("_EmissionColor", new Color(0.4f, 0.08f, 0.02f) * 0.5f);
            SaveMaterial(ring, MatPath + "/M_CombatRing.mat");

            // --- Player highlight material (optional overlay for Y Bot) ---
            var playerHighlight = new Material(urpLit);
            playerHighlight.SetColor("_BaseColor", new Color(0.15f, 0.3f, 0.8f));
            playerHighlight.SetFloat("_Smoothness", 0.6f);
            playerHighlight.SetFloat("_Metallic", 0.4f);
            playerHighlight.EnableKeyword("_EMISSION");
            playerHighlight.SetColor("_EmissionColor", new Color(0.05f, 0.1f, 0.3f));
            SaveMaterial(playerHighlight, MatPath + "/M_PlayerAccent.mat");

            // --- Enemy materials per archetype ---
            CreateEnemyMaterial("HeavyBrute",  new Color(0.5f, 0.15f, 0.1f),  0.3f, 0.2f,
                new Color(0.3f, 0.05f, 0.02f) * 0.3f);
            CreateEnemyMaterial("FastRusher",   new Color(0.15f, 0.1f, 0.3f),  0.5f, 0.3f,
                new Color(0.1f, 0.02f, 0.25f) * 0.3f);
            CreateEnemyMaterial("MeleeGrunt",   new Color(0.25f, 0.25f, 0.2f), 0.4f, 0.1f,
                new Color(0.1f, 0.1f, 0.05f) * 0.2f);

            UnityEngine.Debug.Log("[VisualUpgrade] URP materials created.");
        }

        private static void CreateEnemyMaterial(string name, Color baseColor, float smoothness,
            float metallic, Color emission)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            var mat = new Material(urpLit);
            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (emission != Color.black)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission);
            }
            SaveMaterial(mat, $"{MatPath}/M_Enemy_{name}.mat");
        }

        // ===========================
        //  POST-PROCESSING
        // ===========================
        [MenuItem("ActionCombat/Visual Upgrade/Create Post-Processing")]
        public static void CreatePostProcessingProfile()
        {
            EnsureFolder(PPPath);

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            // --- Bloom ---
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.9f;
            bloom.intensity.value = 0.8f;
            bloom.scatter.value = 0.7f;
            bloom.tint.value = new Color(1f, 0.95f, 0.9f);
            bloom.threshold.overrideState = true;
            bloom.intensity.overrideState = true;
            bloom.scatter.overrideState = true;
            bloom.tint.overrideState = true;

            // --- Color Adjustments ---
            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.value = 0.3f;
            colorAdj.contrast.value = 15f;
            colorAdj.saturation.value = 10f;
            colorAdj.postExposure.overrideState = true;
            colorAdj.contrast.overrideState = true;
            colorAdj.saturation.overrideState = true;

            // --- Tonemapping ---
            var tonemap = profile.Add<Tonemapping>(true);
            tonemap.mode.value = TonemappingMode.ACES;
            tonemap.mode.overrideState = true;

            // --- Vignette ---
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = 0.3f;
            vignette.smoothness.value = 0.5f;
            vignette.color.value = new Color(0.05f, 0.02f, 0.1f);
            vignette.intensity.overrideState = true;
            vignette.smoothness.overrideState = true;
            vignette.color.overrideState = true;

            // --- Film Grain (subtle) ---
            var grain = profile.Add<FilmGrain>(true);
            grain.intensity.value = 0.15f;
            grain.intensity.overrideState = true;

            string profilePath = PPPath + "/CombatPostProcess.asset";
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) != null)
                AssetDatabase.DeleteAsset(profilePath);
            AssetDatabase.CreateAsset(profile, profilePath);

            // Create Global Volume in scene if not exists
            var existingVolume = Object.FindObjectOfType<Volume>();
            if (existingVolume == null)
            {
                var volumeGO = new GameObject("PostProcess_Volume");
                var volume = volumeGO.AddComponent<Volume>();
                volume.isGlobal = true;
                volume.profile = profile;
                UnityEngine.Debug.Log("[VisualUpgrade] Created PostProcess_Volume in scene.");
            }
            else
            {
                existingVolume.profile = profile;
                UnityEngine.Debug.Log("[VisualUpgrade] Updated existing Volume with new profile.");
            }

            UnityEngine.Debug.Log("[VisualUpgrade] Post-processing profile created.");
        }

        // ===========================
        //  ARENA LIGHTING UPGRADE
        // ===========================
        [MenuItem("ActionCombat/Visual Upgrade/Upgrade Arena Lighting")]
        public static void UpgradeArenaLighting()
        {
            // --- Directional Light (Sun) ---
            foreach (Light l in Object.FindObjectsOfType<Light>())
            {
                if (l.type == LightType.Directional)
                {
                    l.color = new Color(0.85f, 0.9f, 1f); // cool moonlight feel
                    l.intensity = 0.8f;
                    l.transform.rotation = Quaternion.Euler(50, -30, 0);
                    l.shadows = LightShadows.Soft;
                    l.shadowStrength = 0.7f;
                    l.shadowBias = 0.05f;
                    l.shadowNormalBias = 0.4f;
                }
            }

            // --- Remove old accent lights ---
            var oldLights = GameObject.Find("ArenaLights");
            if (oldLights != null)
                Object.DestroyImmediate(oldLights);

            // --- Create cinematic accent lighting ---
            var lightsParent = new GameObject("CinematicLighting");

            // Key rim lights — creates dramatic silhouette edges
            CreatePointLight("RimLight_Blue",    new Vector3(8, 5, -8),   new Color(0.2f, 0.4f, 1f),    3f, 20f, lightsParent.transform);
            CreatePointLight("RimLight_Orange",  new Vector3(-8, 5, 8),   new Color(1f, 0.4f, 0.1f),    2.5f, 18f, lightsParent.transform);

            // Fill lights — softer, prevents pure black shadows
            CreatePointLight("Fill_Left",   new Vector3(-12, 3, 0),  new Color(0.3f, 0.35f, 0.5f),  1.2f, 15f, lightsParent.transform);
            CreatePointLight("Fill_Right",  new Vector3(12, 3, 0),   new Color(0.4f, 0.3f, 0.25f),  1f, 15f, lightsParent.transform);

            // Combat zone spotlight — draws the eye to the centre
            var spotGO = new GameObject("CombatSpotlight");
            var spot = spotGO.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1f, 0.95f, 0.85f);
            spot.intensity = 4f;
            spot.range = 25f;
            spot.spotAngle = 60f;
            spot.innerSpotAngle = 40f;
            spot.shadows = LightShadows.Soft;
            spotGO.transform.position = new Vector3(0, 12, 0);
            spotGO.transform.rotation = Quaternion.Euler(90, 0, 0);
            spotGO.transform.SetParent(lightsParent.transform);

            // Corner ambient lights for depth
            CreatePointLight("Corner_NE", new Vector3(13, 2, 13),  new Color(0.15f, 0.25f, 0.5f),  1.5f, 10f, lightsParent.transform);
            CreatePointLight("Corner_NW", new Vector3(-13, 2, 13), new Color(0.5f, 0.15f, 0.25f),  1.5f, 10f, lightsParent.transform);
            CreatePointLight("Corner_SE", new Vector3(13, 2, -13), new Color(0.25f, 0.5f, 0.15f),  1.5f, 10f, lightsParent.transform);
            CreatePointLight("Corner_SW", new Vector3(-13, 2, -13),new Color(0.5f, 0.4f, 0.1f),    1.5f, 10f, lightsParent.transform);

            // Apply upgraded materials to existing arena objects
            ApplyMaterialToObject("ArenaFloor", MatPath + "/M_ArenaFloor.mat");
            ApplyMaterialsToChildren("Walls",   MatPath + "/M_ArenaWall.mat");
            ApplyMaterialsToChildren("Pillars", MatPath + "/M_ArenaPillar.mat");
            ApplyMaterialToObject("CombatRing", MatPath + "/M_CombatRing.mat");

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());

            UnityEngine.Debug.Log("[VisualUpgrade] Cinematic arena lighting setup complete.");
        }

        // ===========================
        //  FOG SETUP
        // ===========================
        [MenuItem("ActionCombat/Visual Upgrade/Setup Fog")]
        public static void SetupFog()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.015f;
            RenderSettings.fogColor = new Color(0.05f, 0.04f, 0.08f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.07f, 0.12f);

            UnityEngine.Debug.Log("[VisualUpgrade] Fog and ambient configured.");
        }

        // ===========================
        //  HELPERS
        // ===========================

        private static void CreatePointLight(string name, Vector3 pos, Color color,
            float intensity, float range, Transform parent)
        {
            var go = new GameObject(name);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None; // point light shadows are expensive
            go.transform.position = pos;
            go.transform.SetParent(parent);
        }

        private static void ApplyMaterialToObject(string objectName, string matPath)
        {
            var go = GameObject.Find(objectName);
            if (go == null) return;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) return;
            var rend = go.GetComponent<Renderer>();
            if (rend != null) rend.sharedMaterial = mat;
        }

        private static void ApplyMaterialsToChildren(string parentName, string matPath)
        {
            var parent = GameObject.Find(parentName);
            if (parent == null) return;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) return;
            foreach (Renderer rend in parent.GetComponentsInChildren<Renderer>())
                rend.sharedMaterial = mat;
        }

        private static void SaveMaterial(Material mat, string path)
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
                AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mat, path);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}

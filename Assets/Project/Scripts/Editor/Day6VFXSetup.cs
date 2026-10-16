using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class Day6VFXSetup
{
    [MenuItem("ActionCombat/Setup Day 6 VFX")]
    static void Setup()
    {
        // 1. Add WeaponTrail to Player
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            Transform trailPoint = player.transform.Find("WeaponTrailPoint");
            if (trailPoint == null)
            {
                GameObject trailObj = new GameObject("WeaponTrailPoint");
                trailObj.transform.SetParent(player.transform);
                trailObj.transform.localPosition = new Vector3(0.5f, 1.2f, 0.8f);
                trailPoint = trailObj.transform;
                UnityEngine.Debug.Log("[Day6VFX] Created WeaponTrailPoint on Player");
            }

            var trail = trailPoint.GetComponent<ActionCombat.Combat.Effects.WeaponTrail>();
            if (trail == null)
            {
                trailPoint.gameObject.AddComponent<ActionCombat.Combat.Effects.WeaponTrail>();
                UnityEngine.Debug.Log("[Day6VFX] Added WeaponTrail component");
            }
        }

        // 2. Add CameraEffects to Main Camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var camEffects = mainCam.GetComponent<ActionCombat.Combat.Effects.CameraEffects>();
            if (camEffects == null)
            {
                mainCam.gameObject.AddComponent<ActionCombat.Combat.Effects.CameraEffects>();
                UnityEngine.Debug.Log("[Day6VFX] Added CameraEffects to Main Camera");
            }
        }

        // 3. Verify CombatFeedbackBridge + add EnemyHealthBarSpawner on all entities
        string[] entityNames = { "Player", "Enemy_MeleeGrunt", "Enemy_FastRusher", "Enemy_HeavyBrute" };
        foreach (string name in entityNames)
        {
            GameObject entity = GameObject.Find(name);
            if (entity == null) continue;

            var hp = entity.GetComponent<ActionCombat.Combat.HealthComponent>();
            if (hp == null) continue;

            // CombatFeedbackBridge
            var bridge = entity.GetComponent<ActionCombat.Combat.Effects.CombatFeedbackBridge>();
            if (bridge == null)
            {
                entity.AddComponent<ActionCombat.Combat.Effects.CombatFeedbackBridge>();
                UnityEngine.Debug.Log($"[Day6VFX] Added CombatFeedbackBridge to {name}");
            }

            // EnemyHealthBarSpawner (enemies only)
            if (name.StartsWith("Enemy_"))
            {
                var hpBar = entity.GetComponent<ActionCombat.UI.EnemyHealthBarSpawner>();
                if (hpBar == null)
                {
                    entity.AddComponent<ActionCombat.UI.EnemyHealthBarSpawner>();
                    UnityEngine.Debug.Log($"[Day6VFX] Added EnemyHealthBarSpawner to {name}");
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        UnityEngine.Debug.Log("[Day6VFX] Setup complete!");
        EditorUtility.DisplayDialog("Day 6 VFX Setup", 
            "Added:\n- WeaponTrail on Player\n- CameraEffects on Camera\n- CombatFeedbackBridge on all entities\n- EnemyHealthBarSpawner on all enemies\n\nSave the scene!", "OK");
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public class Day6VFXAutoRun
{
    static int frameCount = 0;

    static Day6VFXAutoRun()
    {
        if (SessionState.GetBool("Day6VFX_v5", false)) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        SessionState.SetBool("Day6VFX_v5", true);
        frameCount = 0;
        EditorApplication.update += WaitAndRun;
        // Write to file to confirm execution
        System.IO.File.WriteAllText(
            System.IO.Path.Combine(Application.dataPath, "..", "vfx_setup_log.txt"),
            "Constructor ran at " + System.DateTime.Now.ToString() + "\n");
    }

    static void WaitAndRun()
    {
        frameCount++;
        if (frameCount < 30) return;
        EditorApplication.update -= WaitAndRun;
        RunSetup();
    }

    static void RunSetup()
    {
        string logPath = System.IO.Path.Combine(Application.dataPath, "..", "vfx_setup_log.txt");
        System.IO.File.AppendAllText(logPath, "RunSetup started at " + System.DateTime.Now.ToString() + "\n");

        if (EditorApplication.isPlaying)
        {
            System.IO.File.AppendAllText(logPath, "SKIPPED: play mode\n");
            return;
        }

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        System.IO.File.AppendAllText(logPath, "Scene: " + scene.name + "\n");

        if (!scene.name.Contains("CombatArena"))
        {
            System.IO.File.AppendAllText(logPath, "Wrong scene\n");
            return;
        }

        int added = 0;

        // WeaponTrail
        GameObject player = GameObject.Find("Player");
        System.IO.File.AppendAllText(logPath, "Player: " + (player != null) + "\n");
        if (player != null)
        {
            Transform trailPoint = player.transform.Find("WeaponTrailPoint");
            System.IO.File.AppendAllText(logPath, "TrailPoint: " + (trailPoint != null) + "\n");
            if (trailPoint != null && trailPoint.GetComponent<ActionCombat.Combat.Effects.WeaponTrail>() == null)
            {
                trailPoint.gameObject.AddComponent<ActionCombat.Combat.Effects.WeaponTrail>();
                added++;
            }
        }

        // CameraEffects
        Camera mainCam = Camera.main;
        System.IO.File.AppendAllText(logPath, "MainCam: " + (mainCam != null) + "\n");
        if (mainCam != null && mainCam.GetComponent<ActionCombat.Combat.Effects.CameraEffects>() == null)
        {
            mainCam.gameObject.AddComponent<ActionCombat.Combat.Effects.CameraEffects>();
            added++;
        }

        // CombatFeedbackBridge + EnemyHealthBarSpawner on all HealthComponents
        var allGOs = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        System.IO.File.AppendAllText(logPath, "RootGOs: " + allGOs.Length + "\n");
        foreach (var root in allGOs)
        {
            var healthComps = root.GetComponentsInChildren<ActionCombat.Combat.HealthComponent>(true);
            foreach (var hp in healthComps)
            {
                GameObject go = hp.gameObject;
                System.IO.File.AppendAllText(logPath, "HealthComp on: " + go.name + "\n");
                if (go.GetComponent<ActionCombat.Combat.Effects.CombatFeedbackBridge>() == null)
                {
                    go.AddComponent<ActionCombat.Combat.Effects.CombatFeedbackBridge>();
                    added++;
                }
                if (go.name != "Player" && go.GetComponent<ActionCombat.UI.EnemyHealthBarSpawner>() == null)
                {
                    go.AddComponent<ActionCombat.UI.EnemyHealthBarSpawner>();
                    added++;
                }
            }
        }

        System.IO.File.AppendAllText(logPath, "Added: " + added + "\n");

        if (added > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            System.IO.File.AppendAllText(logPath, "Scene saved!\n");
        }
    }
}

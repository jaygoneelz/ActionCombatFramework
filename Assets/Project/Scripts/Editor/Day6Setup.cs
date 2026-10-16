using UnityEngine;
using UnityEditor;
using ActionCombat.AI;

public class Day6Setup : EditorWindow
{
    [MenuItem("ActionCombat/Day6 Setup Enemies")]
    static void SetupEnemies()
    {
        // Find enemy data assets
        string[] guids = AssetDatabase.FindAssets("t:EnemyData", new[] { "Assets/Project/Data/Enemies" });
        
        EnemyData meleeGrunt = null;
        EnemyData fastRusher = null;
        EnemyData heavyBrute = null;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
            if (data == null) continue;
            
            if (data.name == "MeleeGrunt") meleeGrunt = data;
            else if (data.name == "FastRusher") fastRusher = data;
            else if (data.name == "HeavyBrute") heavyBrute = data;
        }

        if (meleeGrunt == null || fastRusher == null || heavyBrute == null)
        {
            UnityEngine.Debug.LogError($"Missing EnemyData assets! Grunt:{meleeGrunt != null} Rusher:{fastRusher != null} Brute:{heavyBrute != null}");
            return;
        }

        // Find existing Enemy in scene
        GameObject originalEnemy = GameObject.Find("Enemy");
        if (originalEnemy == null)
        {
            UnityEngine.Debug.LogError("No 'Enemy' GameObject found in scene!");
            return;
        }

        // Assign MeleeGrunt to the original enemy
        EnemyController origController = originalEnemy.GetComponent<EnemyController>();
        if (origController != null)
        {
            SerializedObject so = new SerializedObject(origController);
            SerializedProperty dataProp = so.FindProperty("enemyData");
            dataProp.objectReferenceValue = meleeGrunt;
            so.ApplyModifiedProperties();
            UnityEngine.Debug.Log("Assigned MeleeGrunt to original Enemy");
        }

        // Position original enemy
        originalEnemy.transform.position = new Vector3(5f, 0f, 5f);

        // Duplicate for FastRusher
        GameObject rusherObj = Instantiate(originalEnemy);
        rusherObj.name = "Enemy_FastRusher";
        rusherObj.transform.position = new Vector3(-5f, 0f, 5f);
        rusherObj.transform.SetParent(null);
        EnemyController rusherController = rusherObj.GetComponent<EnemyController>();
        if (rusherController != null)
        {
            SerializedObject so = new SerializedObject(rusherController);
            SerializedProperty dataProp = so.FindProperty("enemyData");
            dataProp.objectReferenceValue = fastRusher;
            so.ApplyModifiedProperties();
            UnityEngine.Debug.Log("Created FastRusher enemy");
        }

        // Duplicate for HeavyBrute
        GameObject bruteObj = Instantiate(originalEnemy);
        bruteObj.name = "Enemy_HeavyBrute";
        bruteObj.transform.position = new Vector3(0f, 0f, 8f);
        bruteObj.transform.SetParent(null);
        EnemyController bruteController = bruteObj.GetComponent<EnemyController>();
        if (bruteController != null)
        {
            SerializedObject so = new SerializedObject(bruteController);
            SerializedProperty dataProp = so.FindProperty("enemyData");
            dataProp.objectReferenceValue = heavyBrute;
            so.ApplyModifiedProperties();
            UnityEngine.Debug.Log("Created HeavyBrute enemy");
        }

        // Rename original
        originalEnemy.name = "Enemy_MeleeGrunt";

        // Mark scene dirty so it saves
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        UnityEngine.Debug.Log("Day 6 enemy setup complete! 3 enemies placed in scene.");
        
        EditorUtility.DisplayDialog("Day 6 Setup", "Enemy setup complete!\n\n- Enemy_MeleeGrunt at (5, 0, 5)\n- Enemy_FastRusher at (-5, 0, 5)\n- Enemy_HeavyBrute at (0, 0, 8)\n\nSave the scene (Ctrl+S)!", "OK");
    }
}

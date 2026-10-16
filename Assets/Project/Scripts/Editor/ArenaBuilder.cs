using UnityEngine;
using UnityEditor;

public class ArenaBuilder
{
    [MenuItem("ActionCombat/Build Arena")]
    static void BuildArena()
    {
        // Check if arena already exists
        if (GameObject.Find("Walls") != null)
        {
            if (!EditorUtility.DisplayDialog("Arena Builder", 
                "Arena already exists. Rebuild?", "Yes", "No"))
                return;
                
            // Clean up existing
            Object.DestroyImmediate(GameObject.Find("Walls"));
            Object.DestroyImmediate(GameObject.Find("Pillars"));
            Object.DestroyImmediate(GameObject.Find("ArenaLights"));
            Object.DestroyImmediate(GameObject.Find("CombatRing"));
        }

        // ---- FLOOR ----
        GameObject existingPlane = GameObject.Find("Plane");
        if (existingPlane == null)
            existingPlane = GameObject.Find("ArenaFloor");
        
        if (existingPlane != null)
        {
            existingPlane.transform.localScale = new Vector3(3f, 1f, 3f);
            existingPlane.name = "ArenaFloor";
            Material floorMat = MakeMat(new Color(0.15f, 0.15f, 0.18f));
            existingPlane.GetComponent<Renderer>().sharedMaterial = floorMat;
            SaveMat(floorMat, "Assets/Project/Art/Materials/ArenaFloor.mat");
        }

        // ---- WALLS ----
        Material wallMat = MakeMat(new Color(0.25f, 0.22f, 0.3f));
        SaveMat(wallMat, "Assets/Project/Art/Materials/ArenaWall.mat");
        GameObject wallsParent = new GameObject("Walls");
        float arenaSize = 14.5f, wallHeight = 3f, wallThick = 0.5f;
        MakeWall("Wall_North", new Vector3(0,wallHeight/2f,arenaSize), new Vector3(arenaSize*2f,wallHeight,wallThick), wallMat, wallsParent.transform);
        MakeWall("Wall_South", new Vector3(0,wallHeight/2f,-arenaSize), new Vector3(arenaSize*2f,wallHeight,wallThick), wallMat, wallsParent.transform);
        MakeWall("Wall_East", new Vector3(arenaSize,wallHeight/2f,0), new Vector3(wallThick,wallHeight,arenaSize*2f), wallMat, wallsParent.transform);
        MakeWall("Wall_West", new Vector3(-arenaSize,wallHeight/2f,0), new Vector3(wallThick,wallHeight,arenaSize*2f), wallMat, wallsParent.transform);

        // ---- PILLARS ----
        Material pillarMat = MakeMat(new Color(0.35f, 0.3f, 0.25f));
        SaveMat(pillarMat, "Assets/Project/Art/Materials/ArenaPillar.mat");
        GameObject pillarsParent = new GameObject("Pillars");
        Vector3[] ppos = { new Vector3(7,0,7), new Vector3(-7,0,7), new Vector3(7,0,-7), new Vector3(-7,0,-7), new Vector3(0,0,10), new Vector3(0,0,-10) };
        for (int i = 0; i < ppos.Length; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            p.name = "Pillar_" + i;
            p.transform.position = ppos[i] + Vector3.up * 2f;
            p.transform.localScale = new Vector3(1f, 2f, 1f);
            p.GetComponent<Renderer>().sharedMaterial = pillarMat;
            p.transform.SetParent(pillarsParent.transform);
            p.isStatic = true;
        }

        // ---- LIGHTING ----
        foreach (Light l in Object.FindObjectsOfType<Light>())
            if (l.type == LightType.Directional)
            { l.color = new Color(1f,0.95f,0.85f); l.intensity = 1.2f; l.transform.rotation = Quaternion.Euler(45,-30,0); l.shadows = LightShadows.Soft; }

        GameObject lightsParent = new GameObject("ArenaLights");
        Color[] colors = { new Color(0.3f,0.5f,1f), new Color(1f,0.3f,0.2f), new Color(0.2f,1f,0.3f), new Color(1f,0.8f,0.2f) };
        Vector3[] lpos = { new Vector3(12,3,12), new Vector3(-12,3,12), new Vector3(12,3,-12), new Vector3(-12,3,-12) };
        for (int i = 0; i < 4; i++)
        { GameObject lo = new GameObject("AccentLight_"+i); Light pl = lo.AddComponent<Light>(); pl.type = LightType.Point; pl.color = colors[i]; pl.intensity = 2f; pl.range = 12f; lo.transform.position = lpos[i]; lo.transform.SetParent(lightsParent.transform); }

        // ---- COMBAT RING ----
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "CombatRing";
        ring.transform.position = new Vector3(0, 0.01f, 0);
        ring.transform.localScale = new Vector3(16f, 0.01f, 16f);
        Material ringMat = MakeMat(new Color(0.3f, 0.15f, 0.1f));
        ring.GetComponent<Renderer>().sharedMaterial = ringMat;
        SaveMat(ringMat, "Assets/Project/Art/Materials/CombatRing.mat");
        Object.DestroyImmediate(ring.GetComponent<Collider>());

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log("[ArenaBuilder] Arena construction complete!");
    }

    static Material MakeMat(Color c)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Diffuse");
        return new Material(s) { color = c };
    }

    static void SaveMat(Material m, string path)
    {
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
    }

    static void MakeWall(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name; w.transform.position = pos; w.transform.localScale = scale;
        w.GetComponent<Renderer>().sharedMaterial = mat; w.transform.SetParent(parent); w.isStatic = true;
    }
}

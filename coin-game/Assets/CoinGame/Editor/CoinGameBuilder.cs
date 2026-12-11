using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Sahnani kod orqali yig'adi: Tools > Coin Game > Build Scene.
// Birinchi marta kompilyatsiyadan keyin o'zi ham bir marta ishga tushadi.
[InitializeOnLoad]
public static class CoinGameBuilder
{
    const string Root = "Assets/CoinGame";
    const string ScenePath = Root + "/Scenes/CoinGame.unity";
    const string AutoBuildKey = "CoinGame.AutoBuildTried";

    static CoinGameBuilder()
    {
        if (File.Exists(ScenePath) || SessionState.GetBool(AutoBuildKey, false)) return;
        SessionState.SetBool(AutoBuildKey, true);
        EditorApplication.delayCall += Build;
    }

    [MenuItem("Tools/Coin Game/Build Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Directory.CreateDirectory(Root + "/Scenes");
        Directory.CreateDirectory(Root + "/Materials");
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var groundMat = GetMaterial("Ground", new Color(0.25f, 0.55f, 0.3f));
        var wallMat = GetMaterial("Wall", new Color(0.45f, 0.35f, 0.3f));
        var playerMat = GetMaterial("Player", new Color(0.2f, 0.5f, 1f));
        var coinMat = GetMaterial("Coin", new Color(1f, 0.8f, 0.1f), emission: true);
        var obstacleMat = GetMaterial("Obstacle", new Color(0.8f, 0.25f, 0.25f));

        // Yer (30x30)
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(3f, 1f, 3f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Devorlar
        var walls = new GameObject("Walls").transform;
        CreateBox("Wall N", new Vector3(0, 0.5f, 15), new Vector3(30, 1, 0.5f), wallMat, walls);
        CreateBox("Wall S", new Vector3(0, 0.5f, -15), new Vector3(30, 1, 0.5f), wallMat, walls);
        CreateBox("Wall E", new Vector3(15, 0.5f, 0), new Vector3(0.5f, 1, 30), wallMat, walls);
        CreateBox("Wall W", new Vector3(-15, 0.5f, 0), new Vector3(0.5f, 1, 30), wallMat, walls);

        // To'siqlar
        var obstacles = new GameObject("Obstacles").transform;
        CreateBox("Obstacle 1", new Vector3(5, 0.75f, 5), new Vector3(2, 1.5f, 2), obstacleMat, obstacles);
        CreateBox("Obstacle 2", new Vector3(-6, 0.75f, 4), new Vector3(3, 1.5f, 1), obstacleMat, obstacles);
        CreateBox("Obstacle 3", new Vector3(-4, 0.75f, -7), new Vector3(1, 1.5f, 4), obstacleMat, obstacles);
        CreateBox("Obstacle 4", new Vector3(7, 0.75f, -5), new Vector3(2, 1.5f, 2), obstacleMat, obstacles);

        // O'yinchi
        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 0.5f, 0);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
        player.AddComponent<PlayerController>();

        // Tangalar
        var coins = new GameObject("Coins").transform;
        var coinPositions = new[]
        {
            new Vector3(0, 0, 8), new Vector3(8, 0, 0), new Vector3(0, 0, -8), new Vector3(-8, 0, 0),
            new Vector3(11, 0, 11), new Vector3(-11, 0, 11), new Vector3(11, 0, -11), new Vector3(-11, 0, -11),
            new Vector3(5, 0, 8), new Vector3(-10, 0, 4), new Vector3(-4, 0, -11), new Vector3(10, 0, -8),
        };
        for (int i = 0; i < coinPositions.Length; i++)
        {
            var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Coin " + (i + 1);
            coin.transform.SetParent(coins);
            coin.transform.position = coinPositions[i] + Vector3.up * 0.8f;
            coin.transform.rotation = Quaternion.Euler(90, 0, 0);
            coin.transform.localScale = new Vector3(0.8f, 0.06f, 0.8f);
            coin.GetComponent<Renderer>().sharedMaterial = coinMat;
            Object.DestroyImmediate(coin.GetComponent<Collider>());
            var trigger = coin.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            coin.AddComponent<Coin>();
        }

        // Kamera
        var cam = Camera.main;
        cam.transform.position = new Vector3(0, 10, -10);
        cam.transform.LookAt(player.transform);
        cam.gameObject.AddComponent<CameraFollow>().target = player.transform;

        // O'yin boshqaruvchisi
        new GameObject("GameManager").AddComponent<GameManager>();

        EditorSceneManager.SaveScene(scene, ScenePath);

        // Qayta boshlash (R) ishlashi uchun sahna Build Settings'da birinchi bo'lishi kerak
        var others = EditorBuildSettings.scenes.Where(s => s.path != ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }.Concat(others).ToArray();

        AssetDatabase.SaveAssets();
        Debug.Log("Coin Game sahnasi tayyor! Play (▶) tugmasini bosing.");
    }

    static GameObject CreateBox(string name, Vector3 pos, Vector3 size, Material mat, Transform parent)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent);
        box.transform.position = pos;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = mat;
        return box;
    }

    static Material GetMaterial(string name, Color color, bool emission = false)
    {
        string path = $"{Root}/Materials/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (emission)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 0.6f);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }
}

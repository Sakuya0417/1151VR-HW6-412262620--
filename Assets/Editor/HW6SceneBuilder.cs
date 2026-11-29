using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// 一鍵建立 HW6 場景：選單 HW6 → Build Scene
/// 會建立：Tag(Apple/Bomb)、材質、Apple/Bomb Prefab、3x3 舞台、相機、Directional Light(陰影)、
/// 籐籃、ItemFactory、Canvas UI（Score / Time / GameOver）、GameDirector，並存成 Assets/Scenes/Main.unity。
/// </summary>
public static class HW6SceneBuilder
{
    [MenuItem("HW6/Build Scene")]
    public static void Build()
    {
        UnityEditorInternal.InternalEditorUtility.AddTag("Apple");
        UnityEditorInternal.InternalEditorUtility.AddTag("Bomb");

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- 材質 ----------
        Material matA = MakeMat("StageA", new Color(0.93f, 0.93f, 0.85f));
        Material matB = MakeMat("StageB", new Color(0.55f, 0.75f, 0.45f));
        Material matBasket = MakeMat("Basket", new Color(0.65f, 0.45f, 0.22f));
        Material matApple = MakeMat("Apple", new Color(0.85f, 0.1f, 0.1f));
        Material matStem = MakeMat("Stem", new Color(0.35f, 0.2f, 0.08f));
        Material matBomb = MakeMat("Bomb", new Color(0.08f, 0.08f, 0.08f));
        Material matFuse = MakeMat("Fuse", new Color(0.5f, 0.5f, 0.5f));
        Material matSpark = MakeMat("Spark", new Color(1f, 0.55f, 0.05f));

        // ---------- 相機 ----------
        Camera cam = Camera.main;
        // 偏俯視的角度：舞台在畫面中較大，掉落物落在哪一格一目了然
        cam.transform.position = new Vector3(0f, 10.5f, -7f);
        cam.transform.LookAt(new Vector3(0f, 0f, 0.5f));
        cam.fieldOfView = 65f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.72f, 0.86f, 0.97f);

        // ---------- Directional Light（有陰影）----------
        GameObject lightGo = GameObject.Find("Directional Light");
        if (lightGo != null)
        {
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light l = lightGo.GetComponent<Light>();
            l.type = LightType.Directional;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 1f;
        }

        // ---------- 3x3 舞台 ----------
        var stage = new GameObject("Stage").transform;
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                var cell = Prim(PrimitiveType.Cube, "Cell_" + x + "_" + z, stage,
                    new Vector3(x * 2f, -0.1f, z * 2f), new Vector3(1.96f, 0.2f, 1.96f),
                    ((x + z) & 1) == 0 ? matA : matB);
            }
        }

        // ---------- 籐籃 ----------
        var basket = new GameObject("Basket");
        basket.transform.position = Vector3.zero;
        var rb = basket.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var bc = basket.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = new Vector3(0f, 0.4f, 0f);
        bc.size = new Vector3(1.3f, 0.3f, 1.3f);
        basket.AddComponent<BasketController>();
        Prim(PrimitiveType.Cube, "Bottom", basket.transform, new Vector3(0, 0.05f, 0), new Vector3(1.6f, 0.1f, 1.6f), matBasket);
        Prim(PrimitiveType.Cube, "WallL", basket.transform, new Vector3(-0.75f, 0.35f, 0), new Vector3(0.1f, 0.6f, 1.6f), matBasket);
        Prim(PrimitiveType.Cube, "WallR", basket.transform, new Vector3(0.75f, 0.35f, 0), new Vector3(0.1f, 0.6f, 1.6f), matBasket);
        Prim(PrimitiveType.Cube, "WallF", basket.transform, new Vector3(0, 0.35f, -0.75f), new Vector3(1.6f, 0.6f, 0.1f), matBasket);
        Prim(PrimitiveType.Cube, "WallB", basket.transform, new Vector3(0, 0.35f, 0.75f), new Vector3(1.6f, 0.6f, 0.1f), matBasket);

        // ---------- Prefab：Apple / Bomb ----------
        GameObject apple = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        apple.name = "Apple";
        apple.transform.localScale = Vector3.one * 0.6f;
        apple.GetComponent<Renderer>().sharedMaterial = matApple;
        apple.GetComponent<SphereCollider>().isTrigger = true;
        Prim(PrimitiveType.Cylinder, "Stem", apple.transform, new Vector3(0, 0.55f, 0), new Vector3(0.12f, 0.2f, 0.12f), matStem);
        SetupItem(apple, "Apple");
        GameObject applePrefab = PrefabUtility.SaveAsPrefabAsset(apple, "Assets/Prefabs/Apple.prefab");
        Object.DestroyImmediate(apple);

        GameObject bomb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bomb.name = "Bomb";
        bomb.transform.localScale = Vector3.one * 0.6f;
        bomb.GetComponent<Renderer>().sharedMaterial = matBomb;
        bomb.GetComponent<SphereCollider>().isTrigger = true;
        Prim(PrimitiveType.Cylinder, "Fuse", bomb.transform, new Vector3(0, 0.55f, 0), new Vector3(0.12f, 0.15f, 0.12f), matFuse);
        Prim(PrimitiveType.Sphere, "Spark", bomb.transform, new Vector3(0, 0.85f, 0), Vector3.one * 0.25f, matSpark);
        SetupItem(bomb, "Bomb");
        GameObject bombPrefab = PrefabUtility.SaveAsPrefabAsset(bomb, "Assets/Prefabs/Bomb.prefab");
        Object.DestroyImmediate(bomb);

        // ---------- Factory ----------
        var factoryGo = new GameObject("ItemFactory");
        var factory = factoryGo.AddComponent<ItemFactory>();
        factory.applePrefab = applePrefab;
        factory.bombPrefab = bombPrefab;

        // ---------- UI ----------
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Text score = MakeText(canvasGo.transform, "ScoreText", "Score: 0", 60, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(40, -30), new Vector2(700, 100));
        Text timer = MakeText(canvasGo.transform, "TimerText", "Time: 60", 60, TextAnchor.UpperRight,
            new Vector2(1, 1), new Vector2(-40, -30), new Vector2(700, 100));
        Text bombs = MakeText(canvasGo.transform, "BombText", "Bombs: 0 / 3", 60, TextAnchor.UpperCenter,
            new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(700, 100));
        Text over = MakeText(canvasGo.transform, "GameOverText", "", 90, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 600));
        over.gameObject.SetActive(false);

        // ---------- Director ----------
        var directorGo = new GameObject("GameDirector");
        var director = directorGo.AddComponent<GameDirector>();
        director.scoreText = score;
        director.timerText = timer;
        director.bombText = bombs;
        director.gameOverText = over;
        var audio = directorGo.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 0f;
        director.sfx = audio;
        director.factory = factory;

        // ---------- 存檔 ----------
        const string scenePath = "Assets/Scenes/Main.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[HW6] 場景建立完成：" + scenePath + "。按 Play 開始遊玩。");
    }

    // ---------- helpers ----------

    static void SetupItem(GameObject go, string tag)
    {
        go.tag = tag;
        var rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;      // 由 FallingItem 控制下落速度
        rb.isKinematic = false;
        go.AddComponent<FallingItem>();
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static Material MakeMat(string name, Color c)
    {
        string path = "Assets/Materials/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        Shader sh = GraphicsSettings.currentRenderPipeline != null
            ? Shader.Find("Universal Render Pipeline/Lit")
            : Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Standard");
        var m = new Material(sh);
        m.color = c;
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = localScale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>()); // 僅作視覺，不參與碰撞
        return g;
    }

    static Font GetFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return f;
    }

    static Text MakeText(Transform parent, string name, string content, int size, TextAnchor align,
        Vector2 anchor, Vector2 pos, Vector2 sizeDelta)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Shadow));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;
        var t = go.GetComponent<Text>();
        t.font = GetFont();
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}

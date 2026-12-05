using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SkyStrongholdBuilder
{
    private const string Root = "Assets/Levels/Level3_SkyStronghold";
    private const string Art = Root + "/Art";
    private const string ScenePath = Root + "/TheSkyStronghold.unity";

public static string Build()
    {
        EnsureFolders();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            throw new InvalidOperationException("The new Level 3 scene already exists; refusing to overwrite it.");
        Scene previous = SceneManager.GetActiveScene();
        if (previous.IsValid() && previous.isDirty)
            throw new InvalidOperationException("The active scene has unsaved changes; save it before building Level 3.");
        GenerateArt();
        PrepareHunterAtlas();
        AssetDatabase.Refresh();
        ConfigureSprites();
        AssetDatabase.SaveAssets();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneManager.SetActiveScene(scene);
        BuildScene(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new InvalidOperationException("Could not save Level 3 scene.");
        AssetDatabase.SaveAssets();
        AddToBuildSettings();
        return "Built and saved " + ScenePath;
    }

    private static void EnsureFolders()
    {
        string[] folders = {Root, Art, Root + "/Scripts", Root + "/Scripts/Editor", Root + "/Prefabs"};
        for (int i = 0; i < folders.Length; i++)
        {
            if (AssetDatabase.IsValidFolder(folders[i])) continue;
            int slash = folders[i].LastIndexOf('/');
            AssetDatabase.CreateFolder(folders[i].Substring(0, slash), folders[i].Substring(slash + 1));
        }
    }

    private static void AddToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int i = 0; i < scenes.Count; i++) if (scenes[i].path == ScenePath) return;
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

private static void PrepareHunterAtlas()
    {
        const string src = "Assets/Kareem/HUNTER (1).png";
        const string dst = Art + "/Hunter_Atlas.png";
        string diskPath = Path.Combine(Application.dataPath, "Levels/Level3_SkyStronghold/Art/Hunter_Atlas.png");
        if (!File.Exists(diskPath) && !AssetDatabase.CopyAsset(src, dst)) throw new Exception("Could not duplicate Hunter sprite sheet.");
        AssetDatabase.ImportAsset(dst, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(dst) as TextureImporter;
        if (importer == null) throw new Exception("Hunter atlas importer unavailable.");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 200f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        List<SpriteMetaData> cells = new List<SpriteMetaData>();
        for (int row = 0; row < 6; row++)
        for (int col = 0; col < 5; col++)
        {
            SpriteMetaData data = new SpriteMetaData();
            data.name = "Hunter_R" + row + "_" + col;
            data.rect = new Rect(col * 240f, 4f + (5 - row) * 218f, 239f, 218f);
            data.alignment = (int)SpriteAlignment.Custom;
            data.pivot = new Vector2(0.5f, 0.02f);
            cells.Add(data);
        }
        importer.spritesheet = cells.ToArray();
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
    }

    private static void ConfigureSprites()
    {
        string directory = Path.Combine(Application.dataPath, "Levels/Level3_SkyStronghold/Art");
        string[] files = Directory.GetFiles(directory, "*.png");
        for (int i = 0; i < files.Length; i++)
        {
            string path = "Assets" + files[i].Substring(Application.dataPath.Length).Replace('\\', '/');
            if (path.EndsWith("Hunter_Atlas.png")) continue;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
    }

    private static void GenerateArt()
    {
        Canvas sky = new Canvas(1536, 768, new Color(0.055f, 0.08f, 0.2f, 1f));
        System.Random random = new System.Random(713);
        for (int y = 0; y < sky.height; y++)
        {
            float t = (float)y / (sky.height - 1);
            Color baseColor = Color.Lerp(new Color(0.28f, 0.57f, 0.72f), new Color(0.055f, 0.075f, 0.19f), t);
            for (int x = 0; x < sky.width; x++)
            {
                float wave = Mathf.Sin((x * 0.004f) + y * 0.006f) * 0.018f;
                float noise = ((float)random.NextDouble() - 0.5f) * 0.025f;
                sky.Set(x, y, new Color(baseColor.r + wave + noise, baseColor.g + wave + noise, baseColor.b + wave + noise, 1f));
            }
        }
        for (int i = 0; i < 430; i++)
        {
            int x = random.Next(sky.width);
            int y = random.Next(sky.height);
            Color star = new Color(0.62f, 0.87f, 1f, (float)random.NextDouble() * 0.75f + 0.15f);
            sky.Over(x, y, star);
            if (i % 7 == 0) { sky.Over(x + 1, y, star * new Color(1f, 1f, 1f, 0.55f)); sky.Over(x, y + 1, star * new Color(1f, 1f, 1f, 0.55f)); }
        }
        for (int i = 0; i < 4; i++)
        {
            int y = 360 + i * 55;
            for (int x = 0; x < sky.width; x += 2)
            {
                int yy = y + Mathf.RoundToInt(Mathf.Sin(x * 0.006f + i) * 22f + Mathf.Sin(x * 0.018f) * 8f);
                sky.Over(x, yy, new Color(0.23f, 0.75f, 0.9f, 0.055f));
                sky.Over(x + 1, yy + 1, new Color(0.5f, 0.84f, 1f, 0.035f));
            }
        }
        SaveCanvas("SkyGradient.png", sky);

        Canvas clouds = new Canvas(2048, 512, Color.clear);
        random = new System.Random(284);
        for (int cluster = 0; cluster < 27; cluster++)
        {
            int cx = cluster * 82 - 25 + random.Next(-18, 19);
            int cy = 35 + random.Next(0, 170);
            int rx = 85 + random.Next(20, 85);
            for (int puff = 0; puff < 11; puff++)
            {
                int px = cx + random.Next(-rx, rx + 1);
                int py = cy + random.Next(-30, 42);
                int prx = random.Next(35, 100);
                int pry = random.Next(25, 68);
                clouds.Ellipse(px + 4, py - 17, prx, pry, new Color(0.23f, 0.39f, 0.64f, 0.16f));
                clouds.Ellipse(px, py, prx, pry, new Color(0.62f, 0.79f, 0.92f, 0.34f));
                clouds.Ellipse(px - 8, py + 11, prx * 2 / 3, pry * 2 / 3, new Color(0.86f, 0.92f, 0.98f, 0.43f));
                clouds.Ellipse(px - 12, py + 22, prx / 3, pry / 3, new Color(0.96f, 0.98f, 1f, 0.45f));
            }
        }
        SaveCanvas("Clouds_Parallax.png", clouds);

        Canvas fortress = new Canvas(2048, 720, Color.clear);
        Color far = new Color(0.20f, 0.24f, 0.43f, 0.92f);
        Color mid = new Color(0.15f, 0.18f, 0.34f, 0.97f);
        DrawIsland(fortress, 210, 230, 340, 95, far, random);
        DrawIsland(fortress, 745, 185, 450, 120, far, random);
        DrawIsland(fortress, 1450, 225, 390, 105, far, random);
        DrawTower(fortress, 330, 290, 76, 195, far);
        DrawTower(fortress, 825, 285, 58, 210, mid);
        DrawTower(fortress, 930, 285, 72, 300, mid);
        DrawTower(fortress, 1040, 285, 58, 235, mid);
        DrawTower(fortress, 1510, 290, 84, 220, far);
        DrawTower(fortress, 1680, 280, 62, 255, far);
        fortress.Polygon(new Vector2[] { new Vector2(758, 310), new Vector2(800, 310), new Vector2(800, 500), new Vector2(777, 548), new Vector2(758, 500) }, mid);
        fortress.Polygon(new Vector2[] { new Vector2(1005, 310), new Vector2(1045, 310), new Vector2(1045, 540), new Vector2(1025, 590), new Vector2(1005, 540) }, mid);
        DrawTower(fortress, 1150, 288, 70, 260, mid);
        for (int i = 0; i < 19; i++)
        {
            int x = 800 + i * 24;
            fortress.Rect(x, 285, 11, 25, new Color(0.18f, 0.22f, 0.39f, 1f));
        }
        for (int i = 0; i < 18; i++)
        {
            int x = 810 + i * 22;
            fortress.Rect(x, 326 + (i % 3) * 7, 7, 19, new Color(0.34f, 0.81f, 0.9f, 0.78f));
        }
        SaveCanvas("Fortress_Silhouette.png", fortress);

        Canvas platform = new Canvas(384, 112, Color.clear);
        platform.Polygon(new Vector2[] { new Vector2(0, 77), new Vector2(28, 83), new Vector2(67, 78), new Vector2(102, 86), new Vector2(144, 80), new Vector2(185, 86), new Vector2(225, 79), new Vector2(275, 84), new Vector2(320, 78), new Vector2(384, 82), new Vector2(384, 26), new Vector2(355, 16), new Vector2(315, 23), new Vector2(268, 12), new Vector2(230, 20), new Vector2(191, 10), new Vector2(145, 18), new Vector2(106, 12), new Vector2(65, 24), new Vector2(25, 15), new Vector2(0, 27) }, new Color(0.22f, 0.25f, 0.39f, 1f));
        platform.Rect(0, 77, 384, 14, new Color(0.48f, 0.55f, 0.68f, 1f));
        platform.Rect(0, 75, 384, 4, new Color(0.28f, 0.85f, 0.91f, 1f));
        platform.Line(0, 91, 383, 91, 3, new Color(0.72f, 0.76f, 0.84f, 1f));
        random = new System.Random(511);
        for (int i = 0; i < 1500; i++)
        {
            int x = random.Next(384); int y = random.Next(14, 78);
            platform.Over(x, y, new Color(0.61f, 0.69f, 0.8f, (float)random.NextDouble() * 0.24f));
        }
        for (int x = 28; x < 384; x += 61)
        {
            platform.Line(x, 37, x + 17, 33, 2, new Color(0.1f, 0.15f, 0.29f, 0.8f));
            platform.Line(x + 17, 33, x + 22, 24, 2, new Color(0.12f, 0.18f, 0.31f, 0.8f));
            platform.Rect(x + 37, 46, 2, 14, new Color(0.26f, 0.76f, 0.84f, 0.7f));
        }
        SaveCanvas("Stone_Platform.png", platform);

        Canvas spikes = new Canvas(192, 88, Color.clear);
        for (int i = 0; i < 4; i++)
        {
            int x = 8 + i * 46;
            spikes.Polygon(new Vector2[] { new Vector2(x, 7), new Vector2(x + 35, 7), new Vector2(x + 26, 22), new Vector2(x + 17, 68), new Vector2(x + 8, 22) }, new Color(0.15f, 0.2f, 0.31f, 1f));
            spikes.Polygon(new Vector2[] { new Vector2(x + 8, 21), new Vector2(x + 17, 67), new Vector2(x + 19, 25), new Vector2(x + 27, 21) }, new Color(0.62f, 0.72f, 0.82f, 1f));
            spikes.Line(x + 17, 67, x + 18, 26, 2, new Color(0.94f, 0.98f, 1f, 1f));
        }
        spikes.Rect(0, 3, 192, 8, new Color(0.12f, 0.16f, 0.28f, 1f));
        SaveCanvas("Void_Spikes.png", spikes);

        Canvas crystal = new Canvas(128, 176, Color.clear);
        crystal.Ellipse(64, 81, 57, 69, new Color(0.13f, 0.83f, 1f, 0.12f));
        crystal.Ellipse(64, 81, 42, 56, new Color(0.16f, 0.84f, 1f, 0.12f));
        crystal.Polygon(new Vector2[] { new Vector2(64, 163), new Vector2(96, 114), new Vector2(88, 52), new Vector2(64, 17), new Vector2(38, 54), new Vector2(32, 113) }, new Color(0.05f, 0.48f, 0.66f, 1f));
        crystal.Polygon(new Vector2[] { new Vector2(64, 163), new Vector2(64, 22), new Vector2(40, 56), new Vector2(46, 112) }, new Color(0.45f, 0.96f, 1f, 1f));
        crystal.Polygon(new Vector2[] { new Vector2(64, 163), new Vector2(87, 56), new Vector2(94, 113) }, new Color(0.05f, 0.67f, 0.84f, 1f));
        crystal.Polygon(new Vector2[] { new Vector2(64, 143), new Vector2(50, 106), new Vector2(64, 83), new Vector2(77, 108) }, new Color(0.72f, 1f, 1f, 0.9f));
        crystal.Line(64, 164, 64, 21, 3, new Color(0.92f, 1f, 1f, 1f));
        crystal.Line(40, 57, 62, 83, 2, new Color(0.83f, 1f, 1f, 1f));
        SaveCanvas("Crystal_Fragment.png", crystal);

        Canvas sentinel = new Canvas(144, 128, Color.clear);
        sentinel.Ellipse(72, 57, 58, 55, new Color(0.33f, 0.16f, 0.44f, 0.28f));
        sentinel.Polygon(new Vector2[] { new Vector2(72, 113), new Vector2(112, 82), new Vector2(103, 27), new Vector2(73, 12), new Vector2(42, 27), new Vector2(32, 80) }, new Color(0.18f, 0.21f, 0.37f, 1f));
        sentinel.Polygon(new Vector2[] { new Vector2(72, 104), new Vector2(72, 27), new Vector2(43, 42), new Vector2(48, 80) }, new Color(0.39f, 0.34f, 0.52f, 1f));
        sentinel.Polygon(new Vector2[] { new Vector2(72, 104), new Vector2(100, 42), new Vector2(97, 81) }, new Color(0.25f, 0.28f, 0.45f, 1f));
        sentinel.Polygon(new Vector2[] { new Vector2(41, 79), new Vector2(20, 54), new Vector2(46, 65) }, new Color(0.22f, 0.25f, 0.41f, 1f));
        sentinel.Polygon(new Vector2[] { new Vector2(103, 78), new Vector2(124, 54), new Vector2(99, 65) }, new Color(0.22f, 0.25f, 0.41f, 1f));
        sentinel.Ellipse(58, 75, 7, 5, new Color(0.29f, 0.96f, 1f, 1f));
        sentinel.Ellipse(86, 75, 7, 5, new Color(0.29f, 0.96f, 1f, 1f));
        sentinel.Line(58, 39, 72, 32, 3, new Color(0.77f, 0.62f, 0.95f, 1f));
        sentinel.Line(72, 32, 86, 39, 3, new Color(0.77f, 0.62f, 0.95f, 1f));
        SaveCanvas("Ruin_Sentinel.png", sentinel);

        Canvas beacon = new Canvas(128, 192, Color.clear);
        beacon.Ellipse(64, 76, 57, 69, new Color(0.14f, 0.72f, 1f, 0.12f));
        beacon.Polygon(new Vector2[] { new Vector2(51, 22), new Vector2(77, 22), new Vector2(87, 107), new Vector2(42, 107) }, new Color(0.24f, 0.29f, 0.45f, 1f));
        beacon.Rect(43, 107, 42, 12, new Color(0.55f, 0.62f, 0.72f, 1f));
        beacon.Polygon(new Vector2[] { new Vector2(64, 182), new Vector2(87, 139), new Vector2(64, 111), new Vector2(41, 139) }, new Color(0.18f, 0.66f, 0.84f, 1f));
        beacon.Polygon(new Vector2[] { new Vector2(64, 182), new Vector2(64, 117), new Vector2(43, 140) }, new Color(0.58f, 0.98f, 1f, 1f));
        beacon.Line(64, 181, 64, 117, 3, Color.white);
        beacon.Rect(58, 62, 12, 4, new Color(0.45f, 0.95f, 1f, 1f));
        SaveCanvas("Checkpoint_Beacon.png", beacon);

        Canvas guardian = new Canvas(256, 352, Color.clear);
        guardian.Ellipse(128, 170, 116, 153, new Color(0.03f, 0.76f, 1f, 0.11f));
        guardian.Ellipse(128, 170, 92, 130, new Color(0.09f, 0.79f, 1f, 0.12f));
        guardian.Polygon(new Vector2[] { new Vector2(128, 327), new Vector2(185, 224), new Vector2(169, 80), new Vector2(128, 25), new Vector2(82, 81), new Vector2(70, 224) }, new Color(0.03f, 0.42f, 0.63f, 1f));
        guardian.Polygon(new Vector2[] { new Vector2(128, 327), new Vector2(128, 35), new Vector2(83, 82), new Vector2(96, 224) }, new Color(0.44f, 0.96f, 1f, 1f));
        guardian.Polygon(new Vector2[] { new Vector2(128, 327), new Vector2(165, 82), new Vector2(181, 223) }, new Color(0.03f, 0.64f, 0.82f, 1f));
        guardian.Polygon(new Vector2[] { new Vector2(128, 284), new Vector2(101, 194), new Vector2(128, 146), new Vector2(154, 195) }, new Color(0.78f, 1f, 1f, 0.94f));
        guardian.Line(128, 326, 128, 35, 5, Color.white);
        guardian.Line(83, 84, 126, 145, 3, new Color(0.81f, 1f, 1f, 1f));
        SaveCanvas("Guardian_Shard.png", guardian);

        Canvas rune = new Canvas(128, 128, Color.clear);
        rune.Ellipse(64, 64, 59, 59, new Color(0.12f, 0.87f, 1f, 0.1f));
        rune.Line(64, 13, 64, 115, 3, new Color(0.39f, 0.96f, 1f, 0.9f));
        rune.Line(20, 38, 108, 90, 3, new Color(0.34f, 0.87f, 1f, 0.9f));
        rune.Line(20, 90, 108, 38, 3, new Color(0.34f, 0.87f, 1f, 0.9f));
        rune.Ellipse(64, 64, 23, 23, new Color(0.16f, 0.75f, 0.93f, 0.85f));
        rune.Ellipse(64, 64, 11, 11, new Color(0.8f, 1f, 1f, 1f));
        SaveCanvas("Rune_Orb.png", rune);

        Canvas arch = new Canvas(512, 768, Color.clear);
        Color stone = new Color(0.13f, 0.16f, 0.29f, 0.8f);
        arch.Polygon(new Vector2[] { new Vector2(20, 0), new Vector2(123, 0), new Vector2(112, 608), new Vector2(55, 652) }, stone);
        arch.Polygon(new Vector2[] { new Vector2(388, 0), new Vector2(492, 0), new Vector2(459, 652), new Vector2(401, 608) }, stone);
        arch.Polygon(new Vector2[] { new Vector2(58, 570), new Vector2(90, 701), new Vector2(160, 735), new Vector2(256, 752), new Vector2(352, 735), new Vector2(421, 701), new Vector2(454, 570), new Vector2(398, 589), new Vector2(366, 663), new Vector2(256, 684), new Vector2(146, 663), new Vector2(112, 589) }, stone);
        arch.Rect(13, 0, 119, 36, new Color(0.27f, 0.3f, 0.44f, 0.9f));
        arch.Rect(380, 0, 119, 36, new Color(0.27f, 0.3f, 0.44f, 0.9f));
        for (int y = 85; y < 570; y += 86)
        {
            arch.Line(24, y, 120, y + 5, 3, new Color(0.38f, 0.47f, 0.61f, 0.48f));
            arch.Line(390, y + 5, 485, y, 3, new Color(0.38f, 0.47f, 0.61f, 0.48f));
        }
        arch.Line(84, 633, 105, 691, 4, new Color(0.34f, 0.76f, 0.86f, 0.66f));
        arch.Line(428, 633, 406, 691, 4, new Color(0.34f, 0.76f, 0.86f, 0.66f));
        SaveCanvas("Ruined_Arch.png", arch);

        Canvas rock = new Canvas(112, 112, Color.clear);
        rock.Ellipse(56, 55, 52, 48, new Color(0.12f, 0.16f, 0.29f, 1f));
        rock.Polygon(new Vector2[] { new Vector2(9, 49), new Vector2(24, 25), new Vector2(45, 17), new Vector2(66, 22), new Vector2(92, 32), new Vector2(104, 57), new Vector2(88, 85), new Vector2(56, 96), new Vector2(27, 83) }, new Color(0.36f, 0.4f, 0.52f, 1f));
        rock.Polygon(new Vector2[] { new Vector2(24, 25), new Vector2(45, 17), new Vector2(66, 22), new Vector2(57, 47), new Vector2(31, 51) }, new Color(0.6f, 0.65f, 0.74f, 1f));
        rock.Line(31, 54, 45, 71, 3, new Color(0.17f, 0.21f, 0.34f, 1f));
        SaveCanvas("Falling_Rock.png", rock);
    }

    private static void BuildScene(Scene scene)
    {
        Sprite sky = LoadSprite("SkyGradient.png");
        Sprite clouds = LoadSprite("Clouds_Parallax.png");
        Sprite fortress = LoadSprite("Fortress_Silhouette.png");
        Sprite platformSprite = LoadSprite("Stone_Platform.png");
        Sprite spikeSprite = LoadSprite("Void_Spikes.png");
        Sprite crystalSprite = LoadSprite("Crystal_Fragment.png");
        Sprite enemySprite = LoadSprite("Ruin_Sentinel.png");
        Sprite beaconSprite = LoadSprite("Checkpoint_Beacon.png");
        Sprite shardSprite = LoadSprite("Guardian_Shard.png");
        Sprite runeSprite = LoadSprite("Rune_Orb.png");
        Sprite archSprite = LoadSprite("Ruined_Arch.png");
        Sprite rockSprite = LoadSprite("Falling_Rock.png");
        Sprite[] sheet = LoadHunterFrames();

        GameObject cameraObject = new GameObject("Sky Stronghold Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6.5f;
        camera.backgroundColor = new Color(0.055f, 0.075f, 0.19f, 1f);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<AudioListener>();
        cameraObject.transform.position = new Vector3(11.5f, 2.4f, -10f);

        GameObject bg = AddSprite("Procedural Twilight Sky", sky, new Vector3(64f, 3f, 0f), new Vector3(6f, 2.5f, 1f), -100);
        GameObject far = AddSprite("Distant Sky Fortresses", fortress, new Vector3(64f, 3f, 0f), new Vector3(4.6f, 2.35f, 1f), -90);
        GameObject cloud = AddSprite("Cloud Sea Parallax", clouds, new Vector3(64f, 1.5f, 0f), new Vector3(4.6f, 2.1f, 1f), -80);
        SkyParallax farParallax = far.AddComponent<SkyParallax>(); farParallax.cameraTransform = cameraObject.transform; farParallax.parallaxFactor = 0.12f;
        SkyParallax cloudParallax = cloud.AddComponent<SkyParallax>(); cloudParallax.cameraTransform = cameraObject.transform; cloudParallax.parallaxFactor = 0.24f;
        AddSprite("Ancient Arch - West", archSprite, new Vector3(18f, 0f, 0f), new Vector3(0.72f, 0.82f, 1f), -55);
        AddSprite("Ancient Arch - East", archSprite, new Vector3(74f, 0f, 0f), new Vector3(0.66f, 0.78f, 1f), -55);
        AddSprite("Crystal Chamber Arch", archSprite, new Vector3(109f, 0.1f, 0f), new Vector3(0.95f, 0.95f, 1f), -35);

        GameObject playerObject = new GameObject("Hunter");
        SpriteRenderer playerRenderer = playerObject.AddComponent<SpriteRenderer>();
        playerRenderer.sprite = sheet[0]; playerRenderer.sortingOrder = 12;
        playerObject.transform.position = new Vector3(1.25f, 0.06f, 0f);
        Rigidbody2D playerBody = playerObject.AddComponent<Rigidbody2D>();
        playerBody.gravityScale = 2.8f; playerBody.freezeRotation = true; playerBody.interpolation = RigidbodyInterpolation2D.Interpolate; playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CapsuleCollider2D playerCollider = playerObject.AddComponent<CapsuleCollider2D>();
        playerCollider.size = new Vector2(0.68f, 0.98f); playerCollider.offset = new Vector2(0f, 0.49f);
        HunterController controller = playerObject.AddComponent<HunterController>();
        controller.idleFrames = new Sprite[] {sheet[0], sheet[1], sheet[2], sheet[3], sheet[4]};
        controller.runFrames = new Sprite[] {sheet[5], sheet[6], sheet[7], sheet[8], sheet[9]};
        controller.jumpFrame = sheet[12];

        GameObject managerObject = new GameObject("Sky Stronghold Game Manager");
        SkyStrongholdManager manager = managerObject.AddComponent<SkyStrongholdManager>();
        manager.player = controller;
        SkyCameraFollow follow = cameraObject.AddComponent<SkyCameraFollow>();
        follow.target = playerObject.transform; follow.minBounds = new Vector2(-1f, -2f); follow.maxBounds = new Vector2(128f, 8f); follow.offset = new Vector2(0f, 2.3f);

        AddPlatform("Dawnwatch Landing", 1f, 0f, 11f, platformSprite, false, 0f, 0f);
        AddPlatform("Broken Causeway I", 9.1f, 0.72f, 3.2f, platformSprite, false, 0f, 0f);
        AddPlatform("Broken Causeway II", 14f, 1.42f, 3.1f, platformSprite, false, 0f, 0f);
        AddPlatform("Lower Ruin Shelf", 18.8f, 0.12f, 4.7f, platformSprite, false, 0f, 0f);
        AddPlatform("Gale Lift", 25.3f, 1.12f, 3.2f, platformSprite, true, 2.1f, 0.75f);
        AddPlatform("Northwatch Steps", 31f, 1.92f, 3.4f, platformSprite, false, 0f, 0f);
        AddPlatform("Windcut Ledge", 36.3f, 0.82f, 4.7f, platformSprite, false, 0f, 0f);
        AddPlatform("Broken Bridge", 42f, 1.55f, 3.2f, platformSprite, false, 0f, 0f);
        AddPlatform("First Spire Shelf", 47.3f, 2.15f, 4.2f, platformSprite, false, 0f, 0f);
        AddPlatform("Aerie Checkpoint", 55f, 1.72f, 8f, platformSprite, false, 0f, 0f);
        AddPlatform("Cyan Stair I", 63.8f, 2.52f, 3.2f, platformSprite, false, 0f, 0f);
        AddPlatform("Cyan Stair II", 69f, 1.62f, 3.2f, platformSprite, false, 0f, 0f);
        AddPlatform("Broken Skybridge", 74.2f, 2.22f, 3.3f, platformSprite, false, 0f, 0f);
        AddPlatform("Cloudfall Shelf", 79.4f, 1.02f, 4.6f, platformSprite, false, 0f, 0f);
        AddPlatform("High Ruin Shelf", 85.9f, 2.35f, 3.3f, platformSprite, false, 0f, 0f);
        AddPlatform("Aether Crossing", 92f, 3.02f, 3.2f, platformSprite, true, 2.25f, 0.65f);
        AddPlatform("Last Shard Ledge", 99f, 2.02f, 4.2f, platformSprite, false, 0f, 0f);
        AddPlatform("Guardian Chamber Floor", 112f, 0.08f, 25f, platformSprite, false, 0f, 0f);
        AddPlatform("Crystal Altar", 111.5f, 1.45f, 5.2f, platformSprite, false, 0f, 0f);

        AddCrystal(crystalSprite, 9.1f, 2.15f); AddCrystal(crystalSprite, 14f, 2.85f); AddCrystal(crystalSprite, 19f, 1.55f);
        AddCrystal(crystalSprite, 25.3f, 2.0f); AddCrystal(crystalSprite, 31f, 3.15f); AddCrystal(crystalSprite, 36.4f, 1.9f);
        AddCrystal(crystalSprite, 42f, 2.75f); AddCrystal(crystalSprite, 47.2f, 3.25f); AddCrystal(crystalSprite, 55f, 2.8f);
        AddCrystal(crystalSprite, 63.8f, 3.55f); AddCrystal(crystalSprite, 69f, 2.55f); AddCrystal(crystalSprite, 74f, 3.25f);
        AddCrystal(crystalSprite, 79.4f, 2.05f); AddCrystal(crystalSprite, 85.8f, 3.4f); AddCrystal(crystalSprite, 92f, 4.0f);
        AddCrystal(crystalSprite, 99f, 3.0f);

        AddEnemy(enemySprite, 15f, 2.33f, 0.72f);
        AddEnemy(enemySprite, 36.5f, 1.72f, 1.25f);
        AddEnemy(enemySprite, 47.3f, 3.05f, 0.9f);
        AddEnemy(enemySprite, 69f, 2.52f, 0.8f);
        AddEnemy(enemySprite, 85.9f, 3.25f, 0.75f);
        AddEnemy(enemySprite, 99f, 2.92f, 1.15f);

        AddSpike(spikeSprite, 18.2f, 0.2f, 1.25f);
        AddSpike(spikeSprite, 42f, 1.65f, 1.35f);
        AddSpike(spikeSprite, 74.2f, 2.32f, 1.3f);
        AddSpike(spikeSprite, 85.9f, 2.45f, 1.15f);
        AddFallingRock(rockSprite, 27f, 8f);
        AddFallingRock(rockSprite, 77f, 9f);
        AddFallingRock(rockSprite, 96f, 9f);
        AddCheckpoint(beaconSprite, 55f, 2.9f);

        AddDecoration(runeSprite, 6f, 0.6f, 0.33f, -1);
        AddDecoration(runeSprite, 23f, 3.7f, 0.42f, -4);
        AddDecoration(runeSprite, 39f, 4.5f, 0.5f, -4);
        AddDecoration(runeSprite, 61f, 4.4f, 0.45f, -4);
        AddDecoration(runeSprite, 83f, 4.8f, 0.5f, -4);
        AddDecoration(runeSprite, 105f, 4.8f, 0.55f, -4);
        AddDecoration(shardSprite, 111.5f, 4.8f, 0.82f, 8).AddComponent<SkyCrystalPulse>().speed = 1.5f;

        GameObject exit = new GameObject("The Sky Shard - Level Exit");
        exit.transform.position = new Vector3(121.5f, 1.9f, 0f);
        BoxCollider2D exitCollider = exit.AddComponent<BoxCollider2D>(); exitCollider.isTrigger = true; exitCollider.size = new Vector2(2.4f, 4.2f);
        exit.AddComponent<SkyLevelExit>();
        AddDecoration(runeSprite, 121.5f, 1.9f, 0.8f, 9);

        GameObject ambient = new GameObject("Aether Dust - Ambient Particles");
        ambient.transform.position = new Vector3(64f, 0f, 0f);
        ParticleSystem particles = ambient.AddComponent<ParticleSystem>();
        var main = particles.main; main.loop = true; main.startLifetime = 5f; main.startSpeed = 0.16f; main.startSize = 0.075f; main.startColor = new Color(0.42f, 0.9f, 1f, 0.62f); main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = particles.emission; emission.rateOverTime = 20f;
        var shape = particles.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(130f, 10f, 0.1f);
        ParticleSystemRenderer particleRenderer = ambient.GetComponent<ParticleSystemRenderer>(); particleRenderer.sortingOrder = 4;
        particles.Play();

        if (!scene.IsValid()) throw new InvalidOperationException("Scene setup lost its active scene.");
    }

private static void AddPlatform(string name, float x, float top, float width, Sprite sprite, bool moving, float distance, float speed)
    {
        GameObject platform = new GameObject(name);
        platform.transform.position = new Vector3(x, top - 0.875f, 0f);
        AddSpriteChild(platform, sprite, new Vector3(width / 6f, 1f, 1f), 0);
        BoxCollider2D box = platform.AddComponent<BoxCollider2D>(); box.size = new Vector2(width, 1.35f); box.offset = new Vector2(0f, 0.2f);
        if (moving)
        {
            Rigidbody2D body = platform.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            SkyMovingPlatform mover = platform.AddComponent<SkyMovingPlatform>(); mover.distance = distance; mover.speed = speed;
        }
    }

private static void AddCrystal(Sprite sprite, float x, float y)
    {
        GameObject item = new GameObject("Aether Shard"); item.transform.position = new Vector3(x, y, 0f);
        CircleCollider2D collider = item.AddComponent<CircleCollider2D>(); collider.isTrigger = true; collider.radius = 0.23f;
        item.AddComponent<SkyCrystalPickup>();
        GameObject visual = AddSpriteChild(item, sprite, new Vector3(0.47f, 0.59f, 1f), 8);
        visual.AddComponent<SkyCrystalPulse>();
    }

private static void AddEnemy(Sprite sprite, float x, float y, float patrol)
    {
        GameObject enemy = new GameObject("Ruin Sentinel"); enemy.transform.position = new Vector3(x, y, 0f);
        AddSpriteChild(enemy, sprite, new Vector3(0.67f, 0.67f, 1f), 10);
        BoxCollider2D collider = enemy.AddComponent<BoxCollider2D>(); collider.isTrigger = true; collider.size = new Vector2(0.77f, 0.84f);
        SkyPatrolEnemy script = enemy.AddComponent<SkyPatrolEnemy>(); script.patrolDistance = patrol;
    }

private static void AddSpike(Sprite sprite, float x, float platformTop, float width)
    {
        GameObject spikes = new GameObject("Void Spikes"); spikes.transform.position = new Vector3(x, platformTop + 0.47f, 0f);
        AddSpriteChild(spikes, sprite, new Vector3(width / 3f, 0.72f, 1f), 2);
        BoxCollider2D collider = spikes.AddComponent<BoxCollider2D>(); collider.isTrigger = true; collider.size = new Vector2(width * 0.73f, 0.374f); collider.offset = new Vector2(0f, -0.137f);
        spikes.AddComponent<SkyHazard>();
    }

private static void AddFallingRock(Sprite sprite, float x, float y)
    {
        GameObject rock = new GameObject("Falling Ruin Debris"); rock.transform.position = new Vector3(x, y, 0f);
        AddSpriteChild(rock, sprite, new Vector3(0.72f, 0.72f, 1f), 5);
        Rigidbody2D body = rock.AddComponent<Rigidbody2D>(); body.gravityScale = 0f; body.freezeRotation = true; body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D collider = rock.AddComponent<CircleCollider2D>(); collider.isTrigger = true; collider.radius = 0.396f;
        rock.AddComponent<SkyFallingRock>();
    }

private static void AddCheckpoint(Sprite sprite, float x, float y)
    {
        GameObject beacon = new GameObject("Aerie Checkpoint"); beacon.transform.position = new Vector3(x, y, 0f);
        GameObject visual = AddSpriteChild(beacon, sprite, new Vector3(0.62f, 0.72f, 1f), 9);
        BoxCollider2D collider = beacon.AddComponent<BoxCollider2D>(); collider.isTrigger = true; collider.size = new Vector2(0.775f, 1.512f);
        SkyCheckpoint checkpoint = beacon.AddComponent<SkyCheckpoint>(); checkpoint.beacon = visual.GetComponent<SpriteRenderer>();
    }

    private static GameObject AddDecoration(Sprite sprite, float x, float y, float scale, int order)
    {
        GameObject decoration = AddSprite(sprite.name, sprite, new Vector3(x, y, 0f), new Vector3(scale, scale, 1f), order);
        return decoration;
    }

    private static GameObject AddSprite(string name, Sprite sprite, Vector3 position, Vector3 scale, int order)
    {
        if (sprite == null) throw new InvalidOperationException("Missing sprite for " + name);
        GameObject gameObject = new GameObject(name);
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sortingOrder = order;
        return gameObject;
    }

private static GameObject AddSpriteChild(GameObject parent, Sprite sprite, Vector3 scale, int order)
    {
        if (sprite == null) throw new InvalidOperationException("Missing child sprite.");
        GameObject visual = new GameObject(sprite.name + " Visual");
        visual.transform.SetParent(parent.transform, false);
        visual.transform.localScale = scale;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sortingOrder = order;
        return visual;
    }


    private static Sprite LoadSprite(string name)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/" + name);
        if (sprite == null) throw new InvalidOperationException("Could not load generated sprite " + name);
        return sprite;
    }

private static Sprite[] LoadHunterFrames()
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(Art + "/Hunter_Atlas.png");
        List<Sprite> sprites = new List<Sprite>();
        for (int i = 0; i < assets.Length; i++) if (assets[i] is Sprite) sprites.Add((Sprite)assets[i]);
        sprites.Sort(delegate(Sprite a, Sprite b) { return string.CompareOrdinal(a.name, b.name); });
        if (sprites.Count < 15) throw new InvalidOperationException("Hunter idle, run, and jump frames are missing; found " + sprites.Count);
        return sprites.ToArray();
    }

    private static void DrawIsland(Canvas canvas, int x, int baseY, int width, int height, Color color, System.Random random)
    {
        Vector2[] points = new Vector2[12];
        points[0] = new Vector2(x, baseY + 45);
        points[1] = new Vector2(x + width * 0.12f, baseY + 78);
        points[2] = new Vector2(x + width * 0.27f, baseY + 60);
        points[3] = new Vector2(x + width * 0.41f, baseY + 97);
        points[4] = new Vector2(x + width * 0.59f, baseY + 72);
        points[5] = new Vector2(x + width * 0.77f, baseY + 93);
        points[6] = new Vector2(x + width, baseY + 52);
        points[7] = new Vector2(x + width * 0.89f, baseY + 4);
        points[8] = new Vector2(x + width * 0.73f, baseY - height * 0.55f);
        points[9] = new Vector2(x + width * 0.51f, baseY - height);
        points[10] = new Vector2(x + width * 0.28f, baseY - height * 0.6f);
        points[11] = new Vector2(x + width * 0.11f, baseY + 3);
        canvas.Polygon(points, color);
        Color top = new Color(color.r * 1.32f, color.g * 1.32f, color.b * 1.35f, color.a);
        canvas.Line(x + 5, baseY + 49, x + width - 7, baseY + 49, 5, top);
        for (int i = 0; i < 48; i++)
        {
            int px = x + random.Next(width);
            int py = baseY - random.Next(Math.Max(1, height));
            canvas.Over(px, py, new Color(0.39f, 0.54f, 0.67f, 0.22f));
        }
    }

    private static void DrawTower(Canvas canvas, int x, int y, int width, int height, Color color)
    {
        canvas.Rect(x, y, width, height * 2 / 3, color);
        canvas.Rect(x - 9, y + height * 2 / 3, width + 18, 16, color);
        canvas.Polygon(new Vector2[] { new Vector2(x - 4, y + height * 2 / 3 + 16), new Vector2(x + width / 2, y + height), new Vector2(x + width + 4, y + height * 2 / 3 + 16) }, color);
        for (int wy = y + 28; wy < y + height * 2 / 3 - 10; wy += 45)
        {
            canvas.Rect(x + width / 2 - 4, wy, 8, 17, new Color(0.36f, 0.83f, 0.91f, 0.78f));
        }
        canvas.Line(x + 2, y + 18, x + width - 2, y + 18, 3, new Color(color.r * 1.35f, color.g * 1.35f, color.b * 1.35f, color.a));
    }

    private static void SaveCanvas(string name, Canvas canvas)
    {
        string relative = Art + "/" + name;
        string absolute = Path.Combine(Application.dataPath, "Levels/Level3_SkyStronghold/Art/" + name);
        if (File.Exists(absolute)) return;
        Texture2D texture = new Texture2D(canvas.width, canvas.height, TextureFormat.RGBA32, false, true);
        texture.SetPixels32(canvas.pixels);
        texture.Apply(false, false);
        File.WriteAllBytes(absolute, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(relative, ImportAssetOptions.ForceUpdate);
    }

    private sealed class Canvas
    {
        public readonly int width;
        public readonly int height;
        public readonly Color32[] pixels;
        public Canvas(int w, int h, Color fill)
        {
            width = w; height = h; pixels = new Color32[w * h];
            Color32 c = fill;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = c;
        }
        public void Set(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return;
            pixels[y * width + x] = color;
        }
        public void Over(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return;
            int index = y * width + x;
            Color old = pixels[index];
            float a = Mathf.Clamp01(color.a);
            float outA = a + old.a * (1f - a);
            if (outA <= 0.0001f) { pixels[index] = new Color32(0, 0, 0, 0); return; }
            Color blend = (color * a + old * (old.a * (1f - a))) / outA;
            blend.a = outA;
            pixels[index] = blend;
        }
        public void Rect(int x, int y, int w, int h, Color color)
        {
            int x0 = Mathf.Max(0, x); int x1 = Mathf.Min(width, x + w);
            int y0 = Mathf.Max(0, y); int y1 = Mathf.Min(height, y + h);
            for (int py = y0; py < y1; py++) for (int px = x0; px < x1; px++) Over(px, py, color);
        }
        public void Ellipse(int cx, int cy, int rx, int ry, Color color)
        {
            if (rx <= 0 || ry <= 0) return;
            int x0 = Mathf.Max(0, cx - rx); int x1 = Mathf.Min(width - 1, cx + rx);
            int y0 = Mathf.Max(0, cy - ry); int y1 = Mathf.Min(height - 1, cy + ry);
            float irx = 1f / (rx * rx); float iry = 1f / (ry * ry);
            for (int py = y0; py <= y1; py++) for (int px = x0; px <= x1; px++)
            {
                float dx = px - cx; float dy = py - cy;
                if (dx * dx * irx + dy * dy * iry <= 1f) Over(px, py, color);
            }
        }
        public void Polygon(Vector2[] points, Color color)
        {
            float minX = points[0].x, maxX = points[0].x, minY = points[0].y, maxY = points[0].y;
            for (int i = 1; i < points.Length; i++) { minX = Mathf.Min(minX, points[i].x); maxX = Mathf.Max(maxX, points[i].x); minY = Mathf.Min(minY, points[i].y); maxY = Mathf.Max(maxY, points[i].y); }
            int x0 = Mathf.Max(0, Mathf.FloorToInt(minX)); int x1 = Mathf.Min(width - 1, Mathf.CeilToInt(maxX));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY)); int y1 = Mathf.Min(height - 1, Mathf.CeilToInt(maxY));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                bool inside = false;
                for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
                {
                    Vector2 a = points[i]; Vector2 b = points[j];
                    if (((a.y > y) != (b.y > y)) && (x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x)) inside = !inside;
                }
                if (inside) Over(x, y, color);
            }
        }
        public void Line(int x0, int y0, int x1, int y1, int thickness, Color color)
        {
            int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            while (true)
            {
                int radius = Mathf.Max(1, thickness) / 2;
                for (int oy = -radius; oy <= radius; oy++) for (int ox = -radius; ox <= radius; ox++) Over(x0 + ox, y0 + oy, color);
                if (x0 == x1 && y0 == y1) break;
                int twice = 2 * error;
                if (twice >= dy) { error += dy; x0 += sx; }
                if (twice <= dx) { error += dx; y0 += sy; }
            }
        }
    }
}

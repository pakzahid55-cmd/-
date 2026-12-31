using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Builds real 3D geometry for Phase 01. No lobby photograph is used as a environment substitute.
/// Decorative objects share materials and large objects have LOD proxies.
/// </summary>
public static class Phase01EnvironmentBuilder
{
    private static readonly Color Black = new Color(0.025f, 0.022f, 0.035f);
    private static readonly Color Purple = new Color(0.58f, 0.20f, 0.92f);
    private static readonly Color Stone = new Color(0.25f, 0.27f, 0.31f);
    private static readonly Color Concrete = new Color(0.38f, 0.40f, 0.43f);

    public static GameObject Build(Transform parent, bool waitingArea)
    {
        GameObject root = new GameObject(waitingArea ? "Waiting Area 3D Environment" : "Main Lobby 3D Environment");
        root.transform.SetParent(parent, false);

        Material groundMaterial = Phase01MaterialLibrary.GetAsset("stryker_plaza");
        if (groundMaterial == null) groundMaterial = Phase01MaterialLibrary.Get(new Color(0.42f, 0.44f, 0.48f), Phase01MaterialLibrary.Texture("plaza"), 0.05f, 0.32f);
        Material wallMaterial = Phase01MaterialLibrary.GetAsset("stryker_facade");
        if (wallMaterial == null) wallMaterial = Phase01MaterialLibrary.Get(new Color(0.48f, 0.50f, 0.55f), Phase01MaterialLibrary.Texture("facade"), 0.08f, 0.38f);
        Material darkMaterial = Phase01MaterialLibrary.Get(Black, null, 0.25f, 0.28f);
        Material purpleMaterial = Phase01MaterialLibrary.GetAsset("stryker_purple_emission");
        if (purpleMaterial == null) purpleMaterial = Phase01MaterialLibrary.Get(Purple, null, 0.15f, 0.25f, true);
        Material screenMaterial = Phase01MaterialLibrary.GetAsset("stryker_screen");
        if (screenMaterial == null) screenMaterial = Phase01MaterialLibrary.Get(Color.white, Phase01MaterialLibrary.Texture("screen"), 0.0f, 0.22f, true);

        Part(root.transform, PrimitiveType.Cube, "Walkable plaza ground", new Vector3(0f, -0.25f, 0f), new Vector3(76f, 0.5f, 76f), groundMaterial, true);
        BuildPlazaDetails(root.transform, darkMaterial, purpleMaterial);
        BuildBuildings(root.transform, wallMaterial, darkMaterial, purpleMaterial, waitingArea);
        BuildTower(root.transform, wallMaterial, darkMaterial, purpleMaterial);
        BuildVegetation(root.transform);
        BuildWaterFeature(root.transform);
        BuildDigitalScreens(root.transform, darkMaterial, screenMaterial, purpleMaterial);
        BuildDecorations(root.transform, darkMaterial, purpleMaterial);
        BuildSkyline(root.transform);
        BuildClouds(root.transform);
        ConfigureAtmosphere();
        CreateLighting();

        if (waitingArea) BuildSpawnPads(root.transform, purpleMaterial);
        return root;
    }

    private static void BuildPlazaDetails(Transform root, Material dark, Material purple)
    {
        for (int i = -3; i <= 3; i++)
        {
            Part(root, PrimitiveType.Cube, "Plaza expansion joint X", new Vector3(i * 9f, 0.015f, 0f), new Vector3(0.055f, 0.025f, 68f), dark);
            Part(root, PrimitiveType.Cube, "Plaza expansion joint Z", new Vector3(0f, 0.018f, i * 9f), new Vector3(68f, 0.025f, 0.055f), dark);
        }

        Part(root, PrimitiveType.Cylinder, "Central display plinth", new Vector3(0f, 0.09f, 0f), new Vector3(3.4f, 0.18f, 3.4f), dark, true);
        Part(root, PrimitiveType.Cylinder, "Purple plinth ring", new Vector3(0f, 0.20f, 0f), new Vector3(2.85f, 0.035f, 2.85f), purple);
    }

    private static void BuildBuildings(Transform root, Material wall, Material dark, Material purple, bool waitingArea)
    {
        Vector3[] positions =
        {
            new Vector3(-25f, 0f, -18f), new Vector3(25f, 0f, -18f),
            new Vector3(-29f, 0f, 9f), new Vector3(29f, 0f, 9f),
            new Vector3(-17f, 0f, -39f), new Vector3(17f, 0f, -39f)
        };
        Vector3[] sizes =
        {
            new Vector3(12f, 10f, 10f), new Vector3(12f, 12f, 10f),
            new Vector3(10f, 7f, 12f), new Vector3(10f, 8f, 12f),
            new Vector3(13f, 9f, 9f), new Vector3(13f, 11f, 9f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            if (waitingArea && i == 2) continue;
            BuildBuilding(root, positions[i], sizes[i], i, wall, dark, purple);
        }
    }

    private static void BuildBuilding(Transform parent, Vector3 position, Vector3 size, int index, Material wall, Material dark, Material purple)
    {
        GameObject building = new GameObject("Modern building " + index);
        building.transform.SetParent(parent, false);
        building.transform.position = position;
        GameObject high = new GameObject("High detail");
        high.transform.SetParent(building.transform, false);

        Part(high.transform, PrimitiveType.Cube, "Building mass", new Vector3(0f, size.y * 0.5f, 0f), size, wall, true);
        Part(high.transform, PrimitiveType.Cube, "Roof cap", new Vector3(0f, size.y + 0.18f, 0f), new Vector3(size.x * 0.92f, 0.36f, size.z * 0.92f), dark);
        Part(high.transform, PrimitiveType.Cube, "Purple vertical accent", new Vector3(-size.x * 0.38f, size.y * 0.52f, size.z * 0.51f), new Vector3(0.16f, size.y * 0.78f, 0.08f), purple);

        int floors = Mathf.Max(2, Mathf.RoundToInt(size.y / 2.4f));
        for (int floor = 0; floor < floors; floor++)
        {
            float y = 1.25f + floor * 2.15f;
            if (y > size.y - 0.7f) continue;
            for (int column = -1; column <= 1; column++)
            {
                Color windowColor = (floor + column + index) % 3 == 0 ? new Color(0.24f, 0.58f, 0.72f) : new Color(0.10f, 0.12f, 0.18f);
                Material window = Phase01MaterialLibrary.Get(windowColor, null, 0.25f, 0.18f);
                Part(high.transform, PrimitiveType.Cube, "Facade window", new Vector3(column * size.x * 0.25f, y, size.z * 0.5f + 0.04f), new Vector3(1.25f, 0.85f, 0.07f), window);
            }
        }

        GameObject low = Part(building.transform, PrimitiveType.Cube, "LOD proxy", new Vector3(0f, size.y * 0.5f, 0f), size, wall);
        AddLOD(building, high, low);
        OcclusionArea area = building.AddComponent<OcclusionArea>();
        area.volume = new Bounds(Vector3.up * size.y * 0.5f, size);
    }

    private static void BuildTower(Transform root, Material wall, Material dark, Material purple)
    {
        GameObject tower = new GameObject("Central STRYKER tower");
        tower.transform.SetParent(root, false);
        tower.transform.position = new Vector3(0f, 0f, -23f);

        Part(tower.transform, PrimitiveType.Cylinder, "Tower base", new Vector3(0f, 1.1f, 0f), new Vector3(5.2f, 2.2f, 5.2f), dark, true);
        Part(tower.transform, PrimitiveType.Cube, "Tower shaft", new Vector3(0f, 8f, 0f), new Vector3(4.2f, 14f, 4.2f), wall, true);
        Part(tower.transform, PrimitiveType.Cube, "Tower crown", new Vector3(0f, 15.4f, 0f), new Vector3(5.4f, 1.2f, 5.4f), dark);
        Part(tower.transform, PrimitiveType.Cube, "Illuminated STRYKER spine", new Vector3(0f, 8.2f, 2.14f), new Vector3(0.32f, 11.5f, 0.08f), purple);
        Part(tower.transform, PrimitiveType.Cube, "Illuminated crossbar", new Vector3(0f, 11.8f, 2.15f), new Vector3(3.1f, 0.22f, 0.08f), purple);
        CreateText3D(tower.transform, "STRYKER tower sign", "STRYKER", new Vector3(0f, 13.1f, 2.18f), new Vector3(1f, 1f, 1f), Purple, 54, 0.075f);
    }

    private static void BuildVegetation(Transform root)
    {
        Vector3[] positions =
        {
            new Vector3(-14f, 0f, 4f), new Vector3(14f, 0f, 4f),
            new Vector3(-12f, 0f, -10f), new Vector3(12f, 0f, -10f),
            new Vector3(-38f, 0f, -4f), new Vector3(38f, 0f, -4f),
            new Vector3(-7f, 0f, 25f), new Vector3(7f, 0f, 25f)
        };
        for (int i = 0; i < positions.Length; i++) BuildPalm(root, positions[i], 5.5f + (i % 3) * 0.8f, i);
    }

    private static void BuildPalm(Transform parent, Vector3 position, float height, int index)
    {
        GameObject palm = new GameObject("Palm tree " + index);
        palm.transform.SetParent(parent, false);
        palm.transform.position = position;
        GameObject high = new GameObject("High detail");
        high.transform.SetParent(palm.transform, false);
        Material trunk = Phase01MaterialLibrary.Get(new Color(0.30f, 0.19f, 0.11f), null, 0f, 0.75f);
        Material leaves = Phase01MaterialLibrary.Get(new Color(0.10f, 0.34f, 0.16f), null, 0f, 0.62f);
        Material leavesLight = Phase01MaterialLibrary.Get(new Color(0.18f, 0.46f, 0.20f), null, 0f, 0.58f);

        Part(high.transform, PrimitiveType.Cylinder, "Palm trunk", new Vector3(0f, height * 0.5f, 0f), new Vector3(0.38f, height, 0.38f), trunk, true);
        for (int leaf = 0; leaf < 7; leaf++)
        {
            float angle = leaf * 360f / 7f + index * 13f;
            Vector3 offset = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * 1.15f, height + 0.15f, Mathf.Cos(angle * Mathf.Deg2Rad) * 1.15f);
            Part(high.transform, PrimitiveType.Cone, "Palm frond", offset, new Vector3(0.42f, 3.0f, 0.42f), leaf % 2 == 0 ? leaves : leavesLight, false, Quaternion.Euler(72f, angle, 0f));
        }
        Part(high.transform, PrimitiveType.Sphere, "Palm crown", new Vector3(0f, height, 0f), new Vector3(1.0f, 0.65f, 1.0f), leaves);

        GameObject low = new GameObject("LOD proxy");
        low.transform.SetParent(palm.transform, false);
        Part(low.transform, PrimitiveType.Cylinder, "Low trunk", new Vector3(0f, height * 0.5f, 0f), new Vector3(0.38f, height, 0.38f), trunk);
        Part(low.transform, PrimitiveType.Sphere, "Low crown", new Vector3(0f, height, 0f), new Vector3(2.2f, 1.4f, 2.2f), leaves);
        AddLOD(palm, high, low);
    }

    private static void BuildWaterFeature(Transform root)
    {
        Material water = Phase01MaterialLibrary.GetAsset("stryker_water");
        if (water == null) water = Phase01MaterialLibrary.Get(new Color(0.08f, 0.38f, 0.58f), Phase01MaterialLibrary.Texture("water"), 0.15f, 0.82f);
        Material stone = Phase01MaterialLibrary.Get(Stone, null, 0.05f, 0.5f);
        Vector3 center = new Vector3(15f, 0f, 13f);
        Part(root, PrimitiveType.Cube, "Water basin", center + new Vector3(0f, 0.08f, 0f), new Vector3(10f, 0.16f, 5f), water);
        Part(root, PrimitiveType.Cube, "Basin front rim", center + new Vector3(0f, 0.20f, 2.55f), new Vector3(10.5f, 0.4f, 0.35f), stone, true);
        Part(root, PrimitiveType.Cube, "Basin back rim", center + new Vector3(0f, 0.20f, -2.55f), new Vector3(10.5f, 0.4f, 0.35f), stone, true);
        Part(root, PrimitiveType.Cylinder, "Fountain column", center + new Vector3(0f, 0.65f, 0f), new Vector3(0.7f, 1.3f, 0.7f), stone, true);
        Part(root, PrimitiveType.Cylinder, "Fountain bowl", center + new Vector3(0f, 1.35f, 0f), new Vector3(2.0f, 0.18f, 2.0f), stone);
    }

    private static void BuildDigitalScreens(Transform root, Material dark, Material screen, Material purple)
    {
        CreateScreen(root, new Vector3(-13f, 4.2f, -12.5f), 0f, screen, dark, purple);
        CreateScreen(root, new Vector3(13f, 4.8f, -12.5f), 0f, screen, dark, purple);
        CreateScreen(root, new Vector3(-20f, 3.4f, 15f), 180f, screen, dark, purple);
    }

    private static void CreateScreen(Transform parent, Vector3 position, float yaw, Material screen, Material dark, Material purple)
    {
        GameObject screenRoot = new GameObject("Digital advertising screen");
        screenRoot.transform.SetParent(parent, false);
        screenRoot.transform.position = position;
        screenRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        Part(screenRoot.transform, PrimitiveType.Cube, "Screen frame", Vector3.zero, new Vector3(7.2f, 3.8f, 0.28f), dark);
        Part(screenRoot.transform, PrimitiveType.Cube, "Original STRYKER screen", new Vector3(0f, 0f, 0.16f), new Vector3(6.7f, 3.3f, 0.06f), screen);
        Part(screenRoot.transform, PrimitiveType.Cube, "Screen lower light", new Vector3(0f, -1.82f, 0.18f), new Vector3(6.7f, 0.08f, 0.06f), purple);
    }

    private static void BuildDecorations(Transform root, Material dark, Material purple)
    {
        Material green = Phase01MaterialLibrary.Get(new Color(0.12f, 0.30f, 0.15f), null, 0f, 0.7f);
        Vector3[] planters = { new Vector3(-7f, 0f, 8f), new Vector3(7f, 0f, 8f), new Vector3(-7f, 0f, -7f), new Vector3(7f, 0f, -7f) };
        for (int i = 0; i < planters.Length; i++)
        {
            Part(root, PrimitiveType.Cube, "Planter", planters[i] + new Vector3(0f, 0.35f, 0f), new Vector3(2.2f, 0.7f, 1.2f), dark, true);
            Part(root, PrimitiveType.Sphere, "Shrub", planters[i] + new Vector3(0f, 0.95f, 0f), new Vector3(1.5f, 0.8f, 0.9f), green);
        }

        for (int i = -1; i <= 1; i += 2)
        {
            Part(root, PrimitiveType.Cylinder, "Street light pole", new Vector3(i * 10f, 2.2f, 18f), new Vector3(0.16f, 4.4f, 0.16f), dark, true);
            Part(root, PrimitiveType.Cube, "Street light head", new Vector3(i * 10f, 4.45f, 18f), new Vector3(1.1f, 0.18f, 0.5f), purple);
        }

        Part(root, PrimitiveType.Cube, "Decorative barrier", new Vector3(-17f, 0.55f, 18f), new Vector3(5f, 1.1f, 0.5f), dark, true);
        Part(root, PrimitiveType.Cube, "Barrier purple stripe", new Vector3(-17f, 0.72f, 18.28f), new Vector3(4.5f, 0.12f, 0.04f), purple);
    }

    private static void BuildSkyline(Transform root)
    {
        Material skyline = Phase01MaterialLibrary.Get(new Color(0.16f, 0.19f, 0.26f), null, 0.1f, 0.5f);
        for (int i = 0; i < 18; i++)
        {
            float height = 8f + (i * 7 % 18);
            float x = -68f + i * 8f;
            float z = -66f - (i % 3) * 7f;
            Part(root, PrimitiveType.Cube, "Distant city tower", new Vector3(x, height * 0.5f, z), new Vector3(5.5f, height, 5.5f), skyline);
        }
    }

    private static void BuildClouds(Transform root)
    {
        Material cloud = Phase01MaterialLibrary.Get(new Color(0.72f, 0.76f, 0.84f), null, 0f, 0.9f);
        for (int i = 0; i < 6; i++)
        {
            Part(root, PrimitiveType.Sphere, "Atmospheric cloud", new Vector3(-45f + i * 18f, 25f + (i % 2) * 3f, -55f - (i % 3) * 8f), new Vector3(9f, 1.4f, 4f), cloud);
        }
    }

    private static void BuildSpawnPads(Transform root, Material purple)
    {
        Vector3[] positions = Phase01PlayerSpawnManager.SpawnPositions;
        for (int i = 0; i < positions.Length; i++)
        {
            Part(root, PrimitiveType.Cylinder, "Player spawn pad " + i, positions[i] + new Vector3(0f, 0.035f, 0f), new Vector3(2.1f, 0.07f, 2.1f), purple);
        }
    }

    private static void ConfigureAtmosphere()
    {
        RenderSettings.ambientLight = new Color(0.40f, 0.43f, 0.52f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.42f, 0.53f, 0.68f);
        RenderSettings.fogDensity = 0.0025f;
    }

    private static void CreateLighting()
    {
        if (Object.FindObjectOfType<Light>() == null)
        {
            GameObject sunObject = new GameObject("Phase 01 sun");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.color = new Color(1f, 0.94f, 0.86f);
            sun.shadows = LightShadows.Soft;
            sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        CreatePointLight(new Vector3(0f, 8f, -20f), Purple, 14f);
        CreatePointLight(new Vector3(14f, 4f, 12f), new Color(0.25f, 0.48f, 0.85f), 10f);
    }

    private static void CreatePointLight(Vector3 position, Color color, float range)
    {
        GameObject lightObject = new GameObject("Phase 01 accent light");
        lightObject.transform.position = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = 1.1f;
        light.range = range;
        light.shadows = LightShadows.None;
    }

    private static void AddLOD(GameObject root, GameObject high, GameObject low)
    {
        Renderer[] highRenderers = high.GetComponentsInChildren<Renderer>();
        Renderer[] lowRenderers = low.GetComponentsInChildren<Renderer>();
        if (highRenderers.Length == 0 || lowRenderers.Length == 0) return;

        LODGroup group = root.AddComponent<LODGroup>();
        group.SetLODs(new[]
        {
            new LOD(0.65f, highRenderers),
            new LOD(0.12f, lowRenderers)
        });
        group.RecalculateBounds();
    }

    private static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material, bool collider = false, Quaternion? rotation = null)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        if (rotation.HasValue) part.transform.localRotation = rotation.Value;

        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null)
        {
            if (collider) partCollider.enabled = true;
            else Object.Destroy(partCollider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = collider ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }
        return part;
    }

    private static void CreateText3D(Transform parent, string name, string value, Vector3 position, Vector3 scale, Color color, int fontSize, float characterSize)
    {
        GameObject textObject = new GameObject(name, typeof(TextMesh), typeof(MeshFilter), typeof(MeshRenderer));
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = position;
        textObject.transform.localScale = scale;
        TextMesh text = textObject.GetComponent<TextMesh>();
        text.text = value;
        text.font = Phase01UIFactory.GetFont();
        text.fontSize = fontSize;
        text.characterSize = characterSize;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
        MeshRenderer renderer = textObject.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = Phase01MaterialLibrary.Get(color, null, 0f, 0.3f, true);
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }
}

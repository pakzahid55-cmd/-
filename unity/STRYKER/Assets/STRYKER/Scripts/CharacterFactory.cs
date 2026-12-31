using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Creates lightweight humanoid geometry for the playable phase. Final production
/// characters should replace these primitives with rigged FBX assets.
/// </summary>
public static class CharacterFactory
{
    private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();

    public static Material GetMaterial(Color color)
    {
        string key = color.ToString();
        if (Materials.TryGetValue(key, out Material cached)) return cached;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        Material material = new Material(shader);
        material.color = color;
        material.SetColor("_BaseColor", color);
        Materials[key] = material;
        return material;
    }

    public static GameObject Create(CharacterDefinition definition, Vector3 position)
    {
        GameObject root = new GameObject(definition.displayName + " Visual");
        root.transform.position = position;
        CharacterVisual visual = root.AddComponent<CharacterVisual>();
        visual.Definition = definition;

        Color dark = new Color(0.025f, 0.025f, 0.035f);
        Color boot = new Color(0.018f, 0.018f, 0.025f);

        visual.LeftLeg = CreateLeg(root, "Left leg", -0.18f, definition.outfitColor, boot);
        visual.RightLeg = CreateLeg(root, "Right leg", 0.18f, definition.outfitColor, boot);

        Part(root, PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.18f, 0f), new Vector3(0.58f, 0.72f, 0.36f), definition.outfitColor);
        Part(root, PrimitiveType.Cube, "Chest accent", new Vector3(0f, 1.27f, 0.20f), new Vector3(0.34f, 0.08f, 0.035f), definition.accentColor);
        Part(root, PrimitiveType.Cube, "Utility belt", new Vector3(0f, 0.88f, 0.02f), new Vector3(0.62f, 0.12f, 0.40f), dark);

        if (definition.id == "liana" || definition.id == "ray")
        {
            Part(root, PrimitiveType.Cube, "Midriff", new Vector3(0f, 1.02f, 0.19f), new Vector3(0.40f, 0.26f, 0.035f), definition.skinColor);
            Part(root, PrimitiveType.Cube, "Crop top", new Vector3(0f, 1.34f, 0.20f), new Vector3(0.48f, 0.20f, 0.04f), definition.outfitColor);
        }
        if (definition.id == "kaiden")
        {
            Part(root, PrimitiveType.Cube, "Inner shirt", new Vector3(0f, 1.25f, 0.20f), new Vector3(0.26f, 0.48f, 0.035f), dark);
            Part(root, PrimitiveType.Cube, "Jacket left", new Vector3(-0.22f, 1.18f, 0.20f), new Vector3(0.12f, 0.58f, 0.04f), definition.outfitColor);
            Part(root, PrimitiveType.Cube, "Jacket right", new Vector3(0.22f, 1.18f, 0.20f), new Vector3(0.12f, 0.58f, 0.04f), definition.outfitColor);
        }

        visual.LeftArm = CreateArm(root, "Left arm", -0.39f, definition.outfitColor, dark);
        visual.RightArm = CreateArm(root, "Right arm", 0.39f, definition.outfitColor, dark);

        Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.82f, 0f), new Vector3(0.43f, 0.46f, 0.43f), definition.skinColor);
        Part(root, PrimitiveType.Sphere, "Hair cap", new Vector3(0f, 2.02f, -0.01f), new Vector3(0.46f, 0.24f, 0.46f), definition.hairColor);
        Part(root, PrimitiveType.Sphere, "Left eye", new Vector3(-0.11f, 1.86f, 0.195f), new Vector3(0.055f, 0.055f, 0.035f), definition.accentColor);
        Part(root, PrimitiveType.Sphere, "Right eye", new Vector3(0.11f, 1.86f, 0.195f), new Vector3(0.055f, 0.055f, 0.035f), definition.accentColor);

        if (definition.hairStyle == HairStyle.Bob)
        {
            Part(root, PrimitiveType.Cube, "Bob left", new Vector3(-0.23f, 1.76f, -0.01f), new Vector3(0.12f, 0.52f, 0.36f), definition.hairColor);
            Part(root, PrimitiveType.Cube, "Bob right", new Vector3(0.23f, 1.76f, -0.01f), new Vector3(0.12f, 0.52f, 0.36f), definition.hairColor);
        }
        else if (definition.hairStyle == HairStyle.Ponytail)
        {
            GameObject tail = Part(root, PrimitiveType.Cylinder, "Ponytail", new Vector3(0f, 1.72f, 0.29f), new Vector3(0.17f, 0.72f, 0.17f), definition.hairColor);
            tail.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
            Part(root, PrimitiveType.Sphere, "Hair tie", new Vector3(0f, 1.98f, 0.22f), new Vector3(0.13f, 0.13f, 0.13f), definition.accentColor);
        }

        Part(root, PrimitiveType.Cube, "Tactical rifle", new Vector3(0.39f, 1.12f, 0.40f), new Vector3(0.13f, 0.13f, 0.72f), dark);
        Part(root, PrimitiveType.Cube, "Rifle accent", new Vector3(0.39f, 1.12f, 0.42f), new Vector3(0.15f, 0.04f, 0.30f), definition.accentColor);
        Part(root, PrimitiveType.Cube, "Rifle barrel", new Vector3(0.39f, 1.12f, 0.82f), new Vector3(0.07f, 0.07f, 0.28f), dark);
        Part(root, PrimitiveType.Cube, "Rifle magazine", new Vector3(0.39f, 0.94f, 0.38f), new Vector3(0.10f, 0.22f, 0.12f), definition.accentColor);

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(root.transform, false);
        muzzle.transform.localPosition = new Vector3(0.39f, 1.12f, 0.82f);
        visual.Muzzle = muzzle.transform;
        return root;
    }

    private static Transform CreateLeg(GameObject root, string name, float x, Color outfit, Color boot)
    {
        Transform pivot = CreatePivot(root, name + " pivot", new Vector3(x, 0.78f, 0f));
        Part(pivot.gameObject, PrimitiveType.Capsule, name, new Vector3(0f, -0.30f, 0f), new Vector3(0.22f, 0.78f, 0.22f), outfit);
        Part(pivot.gameObject, PrimitiveType.Cube, name + " boot", new Vector3(0f, -0.66f, 0.10f), new Vector3(0.25f, 0.24f, 0.42f), boot);
        return pivot;
    }

    private static Transform CreateArm(GameObject root, string name, float x, Color outfit, Color hand)
    {
        Transform pivot = CreatePivot(root, name + " pivot", new Vector3(x, 1.50f, 0f));
        Part(pivot.gameObject, PrimitiveType.Capsule, name, new Vector3(0f, -0.28f, 0f), new Vector3(0.16f, 0.66f, 0.16f), outfit);
        Part(pivot.gameObject, PrimitiveType.Sphere, name + " hand", new Vector3(0f, -0.62f, 0.03f), new Vector3(0.15f, 0.15f, 0.15f), hand);
        return pivot;
    }

    private static Transform CreatePivot(GameObject root, string name, Vector3 position)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(root.transform, false);
        pivot.transform.localPosition = position;
        return pivot.transform;
    }

    private static GameObject Part(GameObject root, PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(root.transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
            Object.Destroy(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = GetMaterial(color);
        return part;
    }
}

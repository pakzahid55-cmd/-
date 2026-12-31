using System.Collections.Generic;
using UnityEngine;

/// <summary>Shared URP materials and original Phase 01 textures.</summary>
public static class Phase01MaterialLibrary
{
    private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

    public static Texture2D Texture(string name)
    {
        return Resources.Load<Texture2D>("Textures/" + name);
    }

    public static Material GetAsset(string name)
    {
        return Resources.Load<Material>("Materials/" + name);
    }

    public static Material Get(Color color, Texture2D texture = null, float metallic = 0f, float smoothness = 0.45f, bool emissive = false)
    {
        string key = color.ToString() + "|" + (texture == null ? "none" : texture.name) + "|" + metallic + "|" + smoothness + "|" + emissive;
        Material cached;
        if (Cache.TryGetValue(key, out cached)) return cached;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        Material material = new Material(shader);
        material.name = "STRYKER Phase 01 " + key;
        material.color = color;
        material.SetColor("_BaseColor", color);
        material.SetColor("_Color", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        material.SetColor("_EmissionColor", emissive ? color : Color.black);
        if (emissive) material.EnableKeyword("_EMISSION");
        else material.DisableKeyword("_EMISSION");

        if (texture != null)
        {
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            material.SetTexture("_BaseMap", texture);
            material.SetTexture("_MainTex", texture);
        }

        Cache[key] = material;
        return material;
    }
}

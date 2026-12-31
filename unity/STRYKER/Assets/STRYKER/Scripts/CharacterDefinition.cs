using System;
using UnityEngine;

public enum HairStyle
{
    Short,
    Bob,
    Ponytail
}

[Serializable]
public sealed class CharacterDefinition
{
    public string id;
    public string displayName;
    public Color hairColor;
    public Color outfitColor;
    public Color accentColor;
    public Color skinColor;
    public HairStyle hairStyle;

    public CharacterDefinition(string id, string displayName, Color hairColor, Color outfitColor, Color accentColor, Color skinColor, HairStyle hairStyle)
    {
        this.id = id;
        this.displayName = displayName;
        this.hairColor = hairColor;
        this.outfitColor = outfitColor;
        this.accentColor = accentColor;
        this.skinColor = skinColor;
        this.hairStyle = hairStyle;
    }
}

/// <summary>
/// Colors and silhouettes follow the original uploaded character sheet.
/// The script's conflicting hair descriptions are intentionally not used.
/// </summary>
public static class CharacterRoster
{
    public static CharacterDefinition[] All()
    {
        Color purple = new Color(0.58f, 0.25f, 0.82f, 1f);
        Color dark = new Color(0.035f, 0.03f, 0.045f, 1f);
        Color skin = new Color(0.76f, 0.56f, 0.45f, 1f);

        return new[]
        {
            new CharacterDefinition("kaiden", "KAIDEN", new Color(0.82f, 0.86f, 0.95f), new Color(0.62f, 0.65f, 0.72f), purple, skin, HairStyle.Short),
            new CharacterDefinition("liana", "LIANA", new Color(0.025f, 0.02f, 0.035f), dark, purple, skin, HairStyle.Bob),
            new CharacterDefinition("zack", "ZACK", new Color(0.025f, 0.025f, 0.03f), dark, purple, new Color(0.68f, 0.48f, 0.36f), HairStyle.Short),
            new CharacterDefinition("maya", "MAYA", new Color(0.48f, 0.12f, 0.72f), new Color(0.12f, 0.04f, 0.20f), new Color(0.72f, 0.32f, 0.95f), skin, HairStyle.Ponytail),
            new CharacterDefinition("ray", "RAY", new Color(0.95f, 0.12f, 0.42f), dark, purple, new Color(0.80f, 0.60f, 0.50f), HairStyle.Ponytail)
        };
    }
}

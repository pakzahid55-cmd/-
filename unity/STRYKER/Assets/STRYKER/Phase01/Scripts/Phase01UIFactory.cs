using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Small runtime uGUI factory shared by the lobby and waiting area.</summary>
public static class Phase01UIFactory
{
    private static readonly Dictionary<Texture2D, Sprite> SpriteCache = new Dictionary<Texture2D, Sprite>();
    private static Font cachedFont;

    public static readonly Color PanelColor = new Color(0.035f, 0.025f, 0.055f, 0.96f);
    public static readonly Color Purple = new Color(0.58f, 0.22f, 0.92f, 1f);
    public static readonly Color PurpleDark = new Color(0.20f, 0.07f, 0.32f, 1f);
    public static readonly Color TextColor = new Color(0.96f, 0.94f, 1f, 1f);
    public static readonly Color MutedText = new Color(0.70f, 0.67f, 0.78f, 1f);

    public static Canvas CreateCanvas(string name)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.matchWidthOrHeight = 0.5f;

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("Phase 01 EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetParent(null, false);
        }
        return canvas;
    }

    public static RectTransform CreateFixedRect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject rectObject = new GameObject(name, typeof(RectTransform));
        RectTransform rect = rectObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        return rect;
    }

    public static RectTransform CreateStretchRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector4 margins)
    {
        GameObject rectObject = new GameObject(name, typeof(RectTransform));
        RectTransform rect = rectObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(margins.x, margins.y);
        rect.offsetMax = new Vector2(-margins.z, -margins.w);
        rect.localScale = Vector3.one;
        return rect;
    }

    public static Image CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector4 margins, Color color, bool border = true)
    {
        RectTransform rect = CreateStretchRect(parent, name, anchorMin, anchorMax, margins);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        if (border)
        {
            Outline outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.42f, 0.18f, 0.65f, 0.85f);
            outline.effectDistance = new Vector2(2f, -2f);
        }
        return image;
    }

    public static Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, string value, int fontSize = 22, TextAnchor alignment = TextAnchor.MiddleLeft, Color? color = null)
    {
        RectTransform rect = CreateFixedRect(parent, name, anchor, position, size);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = GetFont();
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color.HasValue ? color.Value : TextColor;
        text.supportRichText = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    public static Text CreateStretchText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector4 margins, string value, int fontSize = 22, TextAnchor alignment = TextAnchor.MiddleLeft, Color? color = null)
    {
        RectTransform rect = CreateStretchRect(parent, name, anchorMin, anchorMax, margins);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = GetFont();
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color.HasValue ? color.Value : TextColor;
        text.supportRichText = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    public static Button CreateButton(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, string label, UnityAction action, Color? color = null, int fontSize = 20)
    {
        RectTransform rect = CreateFixedRect(parent, name, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        Color buttonColor = color.HasValue ? color.Value : PurpleDark;
        image.color = buttonColor;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.12f, 1.25f, 1f);
        colors.pressedColor = new Color(0.72f, 0.62f, 0.82f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.65f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        if (action != null) button.onClick.AddListener(action);

        RectTransform labelRect = CreateStretchRect(rect, name + " Label", Vector2.zero, Vector2.one, new Vector4(8f, 3f, 8f, 3f));
        Text text = labelRect.gameObject.AddComponent<Text>();
        text.font = GetFont();
        text.text = label;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = TextColor;
        text.supportRichText = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return button;
    }

    public static Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Texture2D texture, Color? color = null)
    {
        RectTransform rect = CreateFixedRect(parent, name, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color.HasValue ? color.Value : Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (texture != null)
        {
            Sprite sprite;
            if (!SpriteCache.TryGetValue(texture, out sprite))
            {
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
                SpriteCache[texture] = sprite;
            }
            image.sprite = sprite;
        }
        return image;
    }

    public static Font GetFont()
    {
        if (cachedFont != null) return cachedFont;
        cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (cachedFont == null) cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (cachedFont == null) Debug.LogWarning("Phase 01 UI: built-in font was not found.");
        return cachedFont;
    }
}

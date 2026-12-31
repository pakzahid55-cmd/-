using System.Collections.Generic;
using UnityEngine;

/// <summary>Immediate-mode UI keeps the prototype self-contained and touch friendly.</summary>
public static class GameHUD
{
    private static readonly Dictionary<string, Texture2D> SolidTextures = new Dictionary<string, Texture2D>();
    private static readonly Color Gold = new Color(0.79f, 0.65f, 0.35f);
    private static readonly Color Purple = new Color(0.55f, 0.25f, 0.78f);
    private static readonly Color PanelColor = new Color(0.055f, 0.045f, 0.075f, 0.94f);
    private static readonly Color TextColor = new Color(0.94f, 0.92f, 0.96f);
    private static readonly Color MutedColor = new Color(0.62f, 0.58f, 0.68f);

    public static void Draw(GameController game)
    {
        if (game == null || game.Roster == null) return;
        if (game.OnlinePanelVisible)
        {
            DrawOnlinePanel(game);
            return;
        }
        if (game.State == GameController.GameState.Lobby)
        {
            DrawLobby(game);
            return;
        }

        if (game.State == GameController.GameState.Paused)
        {
            DrawPause(game);
            return;
        }
        if (game.State == GameController.GameState.Result)
        {
            DrawResult(game);
            return;
        }
        DrawHud(game);
    }

    private static void DrawLobby(GameController game)
    {
        float w = Screen.width;
        float h = Screen.height;
        float headerHeight = h < 500f ? 58f : 88f;
        Texture2D background = game.GetLobbyBackground();
        if (background != null) GUI.DrawTexture(new Rect(0f, 0f, w, h), background, ScaleMode.ScaleAndCrop);
        Panel(new Rect(0f, 0f, w, h), new Color(0.035f, 0.025f, 0.055f, 0.62f));
        Panel(new Rect(0f, 0f, w, headerHeight), PanelColor);
        Label(new Rect(w * 0.04f, 4f, w * 0.92f, headerHeight * 0.58f), "STRYKER", Mathf.RoundToInt(Mathf.Clamp(w * 0.045f, 26f, 52f)), Gold, TextAnchor.MiddleCenter, true);
        Label(new Rect(w * 0.04f, headerHeight * 0.62f, w * 0.92f, headerHeight * 0.30f), "BATTLE ROYALE  //  ANDROID PLAYABLE PHASE", 10, MutedColor, TextAnchor.MiddleCenter, false);

        if (w >= h) DrawLobbyLandscape(game, w, h, headerHeight);
        else DrawLobbyPortrait(game, w, h, headerHeight);
    }

    private static void DrawLobbyLandscape(GameController game, float w, float h, float headerHeight)
    {
        const float margin = 12f;
        float footerHeight = 78f;
        float contentY = headerHeight + 8f;
        float contentHeight = Mathf.Max(100f, h - contentY - footerHeight - 8f);
        float sideWidth = Mathf.Clamp(w * 0.23f, 150f, 250f);
        float previewX = margin + sideWidth + 10f;
        float previewWidth = Mathf.Max(100f, w - previewX - sideWidth - margin * 2f - 10f);

        Rect info = new Rect(margin, contentY, sideWidth, contentHeight);
        Panel(info, PanelColor);
        Label(new Rect(info.x + 12f, info.y + 14f, info.width - 24f, 28f), "SELECTED OPERATIVE", 10, MutedColor, TextAnchor.MiddleLeft, false);
        Label(new Rect(info.x + 12f, info.y + 44f, info.width - 24f, 34f), game.Roster[game.SelectedCharacter].displayName, 22, Gold, TextAnchor.MiddleLeft, true);
        Label(new Rect(info.x + 12f, info.y + 88f, info.width - 24f, 58f), "ORIGINAL CHARACTER ART\nFULL-BODY REFERENCE", 11, TextColor, TextAnchor.TopLeft, false);
        Label(new Rect(info.x + 12f, info.y + contentHeight - 66f, info.width - 24f, 52f), "LOCAL PHASE\n12 OPERATIVES · BOTS", 10, Purple, TextAnchor.BottomLeft, false);

        Rect preview = new Rect(previewX, contentY, previewWidth, contentHeight);
        Panel(preview, new Color(0.025f, 0.02f, 0.04f, 0.98f));
        DrawPortrait(game, game.SelectedCharacter, preview);

        Rect action = new Rect(w - sideWidth - margin, contentY + contentHeight * 0.30f, sideWidth, 54f);
        if (GUI.Button(action, "START LOCAL", ButtonStyle(Gold, Color.black, 16))) game.StartMatch();
        if (GUI.Button(new Rect(action.x, action.y + 64f, action.width, 34f), "ONLINE", ButtonStyle(new Color(0.24f, 0.12f, 0.34f), TextColor, 12))) game.ToggleOnlinePanel();
        Label(new Rect(action.x, action.y + 104f, action.width, 34f), "50 PLAYER SESSION", 9, MutedColor, TextAnchor.TopCenter, false);

        float gap = 6f;
        float cardWidth = (w - margin * 2f - gap * 4f) / 5f;
        for (int i = 0; i < game.Roster.Length; i++)
        {
            Rect card = new Rect(margin + i * (cardWidth + gap), h - footerHeight + 6f, cardWidth, footerHeight - 12f);
            DrawCharacterCard(game, i, card, false);
        }
    }

    private static void DrawLobbyPortrait(GameController game, float w, float h, float headerHeight)
    {
        float footerHeight = Mathf.Clamp(h * 0.28f, 120f, 190f);
        float footerY = h - footerHeight;
        float previewY = headerHeight + 8f;
        float previewHeight = Mathf.Max(100f, footerY - previewY - 48f);
        Rect preview = new Rect(12f, previewY, w - 24f, previewHeight);
        Panel(preview, new Color(0.025f, 0.02f, 0.04f, 0.72f));
        DrawPortrait(game, game.SelectedCharacter, preview);
        if (GUI.Button(new Rect(preview.x + preview.width - 96f, preview.y + 8f, 88f, 32f), "ONLINE", ButtonStyle(new Color(0.24f, 0.12f, 0.34f, 0.94f), TextColor, 11))) game.ToggleOnlinePanel();
        Label(new Rect(12f, previewY + previewHeight + 4f, w - 24f, 30f), game.Roster[game.SelectedCharacter].displayName + "  ·  ORIGINAL CHARACTER ART", 13, Gold, TextAnchor.MiddleCenter, true);

        float gap = 4f;
        float margin = 10f;
        float cardWidth = (w - margin * 2f - gap * 4f) / 5f;
        float cardHeight = Mathf.Max(44f, footerHeight - 70f);
        for (int i = 0; i < game.Roster.Length; i++)
        {
            Rect card = new Rect(margin + i * (cardWidth + gap), footerY + 6f, cardWidth, cardHeight);
            DrawCharacterCard(game, i, card, true);
        }
        if (GUI.Button(new Rect(w * 0.18f, h - 54f, w * 0.64f, 42f), "START MATCH", ButtonStyle(Gold, Color.black, 15))) game.StartMatch();
    }

    private static void DrawCharacterCard(GameController game, int index, Rect card, bool portraitLayout)
    {
        bool selected = index == game.SelectedCharacter;
        Color background = selected ? new Color(0.24f, 0.12f, 0.34f, 0.98f) : new Color(0.10f, 0.08f, 0.14f, 0.96f);
        if (GUI.Button(card, "", ButtonStyle(background, selected ? Gold : TextColor, 10))) game.SelectCharacter(index);

        Texture2D portrait = game.GetPortrait(index);
        if (portraitLayout)
        {
            Rect imageRect = new Rect(card.x + 3f, card.y + 3f, card.width - 6f, Mathf.Max(12f, card.height - 25f));
            if (portrait != null) GUI.DrawTexture(imageRect, portrait, ScaleMode.ScaleToFit);
            Label(new Rect(card.x + 2f, card.y + card.height - 21f, card.width - 4f, 18f), game.Roster[index].displayName, 9, selected ? Gold : TextColor, TextAnchor.MiddleCenter, true);
        }
        else
        {
            Rect imageRect = new Rect(card.x + 4f, card.y + 4f, card.width * 0.36f, card.height - 8f);
            if (portrait != null) GUI.DrawTexture(imageRect, portrait, ScaleMode.ScaleToFit);
            Label(new Rect(card.x + card.width * 0.40f, card.y + 4f, card.width * 0.56f, card.height - 8f), game.Roster[index].displayName, 10, selected ? Gold : TextColor, TextAnchor.MiddleCenter, true);
        }
    }

    private static void DrawPortrait(GameController game, int index, Rect rect)
    {
        Texture2D portrait = game.GetPortrait(index);
        if (portrait != null)
        {
            GUI.DrawTexture(rect, portrait, ScaleMode.ScaleToFit);
            return;
        }
        string initial = game.Roster[index].displayName.Length > 0 ? game.Roster[index].displayName.Substring(0, 1) : "?";
        Label(rect, initial, 32, Gold, TextAnchor.MiddleCenter, true);
    }

    private static void DrawOnlinePanel(GameController game)
    {
        float w = Screen.width;
        float h = Screen.height;
        Panel(new Rect(0f, 0f, w, h), new Color(0.02f, 0.015f, 0.035f, 0.90f));

        float panelWidth = Mathf.Min(540f, w - 24f);
        float panelHeight = Mathf.Min(340f, h - 24f);
        float x = (w - panelWidth) * 0.5f;
        float y = (h - panelHeight) * 0.5f;
        Panel(new Rect(x, y, panelWidth, panelHeight), PanelColor);
        Label(new Rect(x + 16f, y + 16f, panelWidth - 32f, 36f), "ONLINE BATTLE ROYALE", 25, Gold, TextAnchor.MiddleCenter, true);
        Label(new Rect(x + 16f, y + 56f, panelWidth - 32f, 22f), NetworkSession.MaxPlayers + " PLAYERS  ·  PHOTON FUSION 2", 11, Purple, TextAnchor.MiddleCenter, false);

        string status = game.Network != null ? game.Network.StatusMessage : "NETWORK UNAVAILABLE";
        Label(new Rect(x + 20f, y + 84f, panelWidth - 40f, 44f), status, 11, TextColor, TextAnchor.MiddleCenter, false);

        float buttonWidth = (panelWidth - 60f) * 0.5f;
        float buttonY = y + 140f;
        if (GUI.Button(new Rect(x + 20f, buttonY, buttonWidth, 42f), "HOST", ButtonStyle(Gold, Color.black, 14))) game.StartOnlineHost();
        if (GUI.Button(new Rect(x + 40f + buttonWidth, buttonY, buttonWidth, 42f), "JOIN", ButtonStyle(new Color(0.24f, 0.12f, 0.34f), TextColor, 14))) game.StartOnlineJoin();
        Label(new Rect(x + 20f, y + 192f, panelWidth - 40f, 28f), "SDK + APP ID REQUIRED\nAVATAR SYNC: NEXT MILESTONE", 9, MutedColor, TextAnchor.MiddleCenter, false);
        if (GUI.Button(new Rect(x + panelWidth * 0.5f - 70f, y + panelHeight - 50f, 140f, 38f), "BACK", ButtonStyle(new Color(0.12f, 0.09f, 0.16f), TextColor, 12))) game.CloseOnlinePanel();
    }

    private static void DrawHud(GameController game)
    {
        float w = Screen.width;
        float h = Screen.height;
        Panel(new Rect(0f, 0f, w, 54f), PanelColor);
        Label(new Rect(12f, 7f, 100f, 20f), "STRYKER", 15, Gold, TextAnchor.MiddleLeft, true);
        if (game.Player != null)
        {
            Label(new Rect(12f, 29f, 150f, 18f), "HP " + Mathf.CeilToInt(game.Player.Health) + "  ·  AMMO " + game.Player.Ammo + "/" + game.Player.Reserve, 11, TextColor, TextAnchor.MiddleLeft, false);
            Panel(new Rect(12f, 49f, 150f, 3f), new Color(0.20f, 0.16f, 0.24f));
            Panel(new Rect(12f, 49f, 150f * Mathf.Clamp01(game.Player.Health / 100f), 3f), new Color(0.90f, 0.86f, 0.90f));
        }
        Label(new Rect(w * 0.38f, 8f, w * 0.24f, 22f), "ALIVE  " + game.AliveCount, 16, TextColor, TextAnchor.MiddleCenter, true);
        Label(new Rect(w * 0.38f, 31f, w * 0.24f, 16f), "ZONE  " + FormatTime(game.ZoneTime) + "  ·  R " + Mathf.CeilToInt(game.ZoneRadius), 10, Purple, TextAnchor.MiddleCenter, false);

        GUIStyle pauseStyle = ButtonStyle(new Color(0.12f, 0.09f, 0.16f), TextColor, 15);
        if (GUI.Button(new Rect(w - 50f, 8f, 38f, 36f), "II", pauseStyle)) game.TogglePause();
        Label(new Rect(12f, 62f, w - 24f, 20f), game.LastEvent, 11, Gold, TextAnchor.MiddleCenter, true);

        DrawMinimap(game, new Rect(w - 154f, 88f, 142f, 142f));

        float instructionWidth = Mathf.Min(220f, w * 0.48f);
        Panel(new Rect(12f, h - 102f, instructionWidth, 88f), new Color(0.055f, 0.045f, 0.075f, 0.82f));
        string instructions = Application.isMobilePlatform ? "LEFT: MOVE\nRIGHT DRAG: AIM + FIRE" : "WASD: MOVE  ·  CLICK: FIRE\nR: RELOAD  ·  H: HEAL";
        Label(new Rect(20f, h - 94f, instructionWidth - 16f, 70f), instructions, 11, MutedColor, TextAnchor.MiddleLeft, false);

        float fireSize = Mathf.Clamp(w * 0.14f, 64f, 94f);
        Rect fireRect = new Rect(w - fireSize - 16f, h - fireSize - 16f, fireSize, fireSize);
        GUIStyle fireStyle = ButtonStyle(new Color(0.36f, 0.16f, 0.48f, 0.94f), TextColor, 15);
        if (GUI.Button(fireRect, "FIRE", fireStyle)) game.RequestFire();
        float smallButton = Mathf.Clamp(w * 0.10f, 42f, 54f);
        GUIStyle smallStyle = ButtonStyle(new Color(0.12f, 0.09f, 0.16f, 0.94f), Gold, 14);
        if (GUI.Button(new Rect(fireRect.x - smallButton - 8f, fireRect.y + fireSize - smallButton, smallButton, smallButton), "R", smallStyle)) game.RequestReload();
        if (GUI.Button(new Rect(fireRect.x - smallButton - 8f, fireRect.y, smallButton, smallButton), "+", smallStyle)) game.RequestHeal();
    }

    private static void DrawMinimap(GameController game, Rect map)
    {
        Panel(map, new Color(0.04f, 0.07f, 0.06f, 0.88f));
        Label(new Rect(map.x, map.y, map.width, 18f), "TACTICAL MAP", 9, Gold, TextAnchor.MiddleCenter, true);
        foreach (BotController bot in game.Bots)
        {
            if (bot == null || !bot.Alive) continue;
            DrawMapDot(map, bot.transform.position, 4f, new Color(0.85f, 0.25f, 0.35f));
        }
        if (game.Player != null) DrawMapDot(map, game.Player.transform.position, 7f, Gold);
    }

    private static void DrawMapDot(Rect map, Vector3 world, float size, Color color)
    {
        float x = map.x + (world.x + 60f) / 120f * map.width;
        float y = map.y + 18f + (world.z + 60f) / 120f * (map.height - 18f);
        GUI.DrawTexture(new Rect(x - size * 0.5f, y - size * 0.5f, size, size), Solid(color), ScaleMode.StretchToFill);
    }

    private static void DrawPause(GameController game)
    {
        float w = Screen.width;
        float h = Screen.height;
        Panel(new Rect(0f, 0f, w, h), new Color(0.02f, 0.015f, 0.035f, 0.82f));
        float panelWidth = Mathf.Min(420f, w - 32f);
        float x = (w - panelWidth) * 0.5f;
        float y = (h - 250f) * 0.5f;
        Panel(new Rect(x, y, panelWidth, 250f), PanelColor);
        Label(new Rect(x, y + 20f, panelWidth, 40f), "PAUSED", 30, Gold, TextAnchor.MiddleCenter, true);
        GUIStyle primary = ButtonStyle(Gold, Color.black, 15);
        GUIStyle secondary = ButtonStyle(new Color(0.12f, 0.09f, 0.16f), TextColor, 14);
        if (GUI.Button(new Rect(x + 35f, y + 82f, panelWidth - 70f, 44f), "RESUME", primary)) game.TogglePause();
        if (GUI.Button(new Rect(x + 35f, y + 136f, panelWidth - 70f, 44f), "RESTART MATCH", secondary)) game.StartMatch();
        if (GUI.Button(new Rect(x + 35f, y + 190f, panelWidth - 70f, 44f), "RETURN TO LOBBY", secondary)) game.ReturnToLobby();
    }

    private static void DrawResult(GameController game)
    {
        float w = Screen.width;
        float h = Screen.height;
        Panel(new Rect(0f, 0f, w, h), new Color(0.02f, 0.015f, 0.035f, 0.84f));
        float panelWidth = Mathf.Min(540f, w - 24f);
        float panelHeight = Mathf.Min(360f, h - 32f);
        float x = (w - panelWidth) * 0.5f;
        float y = (h - panelHeight) * 0.5f;
        Panel(new Rect(x, y, panelWidth, panelHeight), PanelColor);
        Label(new Rect(x, y + 20f, panelWidth, 48f), game.ResultWon ? "VICTORY" : "ELIMINATED", 34, game.ResultWon ? Gold : new Color(0.90f, 0.32f, 0.40f), TextAnchor.MiddleCenter, true);
        Label(new Rect(x, y + 72f, panelWidth, 26f), game.ResultWon ? "LAST OPERATIVE STANDING" : "THE ISLAND WINS THIS ROUND", 12, MutedColor, TextAnchor.MiddleCenter, false);
        string stats = "ELIMS  " + (game.Player != null ? game.Player.Kills : 0) + "     TIME  " + FormatTime(game.MatchTime);
        Label(new Rect(x, y + 112f, panelWidth, 30f), stats, 16, TextColor, TextAnchor.MiddleCenter, true);

        float buttonWidth = (panelWidth - 70f) * 0.5f;
        GUIStyle primary = ButtonStyle(Gold, Color.black, 14);
        GUIStyle secondary = ButtonStyle(new Color(0.12f, 0.09f, 0.16f), TextColor, 13);
        if (GUI.Button(new Rect(x + 20f, y + panelHeight - 76f, buttonWidth, 48f), "PLAY AGAIN", primary)) game.StartMatch();
        if (GUI.Button(new Rect(x + 30f + buttonWidth, y + panelHeight - 76f, buttonWidth, 48f), "LOBBY", secondary)) game.ReturnToLobby();
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return string.Format("{0:00}:{1:00}", total / 60, total % 60);
    }

    private static void Panel(Rect rect, Color color)
    {
        GUI.DrawTexture(rect, Solid(color), ScaleMode.StretchToFill);
    }

    private static void Label(Rect rect, string text, int size, Color color, TextAnchor anchor, bool bold)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.normal.textColor = color;
        style.alignment = anchor;
        style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        style.wordWrap = true;
        GUI.Label(rect, text, style);
    }

    private static GUIStyle ButtonStyle(Color background, Color text, int size)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.background = Solid(background);
        style.hover.background = Solid(background);
        style.active.background = Solid(background);
        style.focused.background = Solid(background);
        style.normal.textColor = text;
        style.hover.textColor = text;
        style.active.textColor = text;
        style.focused.textColor = text;
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        return style;
    }

    private static Texture2D Solid(Color color)
    {
        string key = color.ToString();
        if (SolidTextures.TryGetValue(key, out Texture2D cached)) return cached;
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        SolidTextures[key] = texture;
        return texture;
    }
}

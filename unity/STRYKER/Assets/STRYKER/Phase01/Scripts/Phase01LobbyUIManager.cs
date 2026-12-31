using UnityEngine;
using UnityEngine.UI;

/// <summary>Responsive mobile lobby UI. Backend-only sections are labelled integration points.</summary>
public sealed class Phase01LobbyUIManager : MonoBehaviour
{
    private Phase01MainLobbyController lobby;
    private Phase01Session session;
    private Canvas canvas;
    private Image avatarImage;
    private Text characterNameText;
    private Text modeSelectedText;
    private Text modeInfoText;
    private Text modeStatusText;
    private GameObject modePanel;
    private GameObject infoPanel;
    private Text infoTitle;
    private Text infoBody;
    private RectTransform infoActions;

    public void Initialize(Phase01MainLobbyController controller)
    {
        lobby = controller;
        session = Phase01Session.Instance;
        canvas = Phase01UIFactory.CreateCanvas("Phase 01 Lobby UI");
        BuildTopBar();
        BuildLeftMenu();
        BuildRightMenu();
        BuildBottomMenu();
        BuildCharacterControls();
        BuildModePanel();
        BuildInfoPanel();
        RefreshCharacter();
    }

    private void BuildTopBar()
    {
        Image bar = Phase01UIFactory.CreatePanel(canvas.transform, "Top bar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector4(12f, -76f, 12f, 0f), Phase01UIFactory.PanelColor);
        Transform parent = bar.transform;
        avatarImage = Phase01UIFactory.CreateImage(parent, "Player avatar", new Vector2(0f, 1f), new Vector2(43f, -38f), new Vector2(56f, 56f), null);
        Phase01UIFactory.CreateText(parent, "Username", new Vector2(0f, 1f), new Vector2(120f, -25f), new Vector2(220f, 26f), session.PlayerName, 23);
        Phase01UIFactory.CreateText(parent, "Level", new Vector2(0f, 1f), new Vector2(120f, -53f), new Vector2(220f, 24f), "LV " + session.PlayerLevel + "  |  XP " + session.Experience, 17, TextAnchor.MiddleLeft, Phase01UIFactory.MutedText);
        FixedPanel(parent, "XP background", new Vector2(0f, 1f), new Vector2(390f, -51f), new Vector2(210f, 12f), new Color(0.12f, 0.10f, 0.16f));
        FixedPanel(parent, "XP progress", new Vector2(0f, 1f), new Vector2(372f, -51f), new Vector2(174f, 7f), Phase01UIFactory.Purple);
        Phase01UIFactory.CreateText(parent, "Shilling", new Vector2(0f, 1f), new Vector2(625f, -37f), new Vector2(170f, 28f), "SHILLING  " + session.Shilling, 18, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.25f));
        Phase01UIFactory.CreateText(parent, "Pound", new Vector2(0f, 1f), new Vector2(795f, -37f), new Vector2(150f, 28f), "POUND  " + session.Pound, 18, TextAnchor.MiddleCenter, new Color(0.35f, 0.85f, 1f));
        Phase01UIFactory.CreateButton(parent, "Settings", new Vector2(1f, 1f), new Vector2(-42f, -38f), new Vector2(66f, 44f), "SET", delegate { lobby.ShowSettings(); }, Phase01UIFactory.PurpleDark, 16);
        Phase01UIFactory.CreateButton(parent, "Notifications", new Vector2(1f, 1f), new Vector2(-116f, -38f), new Vector2(66f, 44f), "ALERT", delegate { ShowInfo("NOTIFICATIONS", "NOTIFICATIONS INTEGRATION POINT\nNo remote notifications are simulated."); }, Phase01UIFactory.PurpleDark, 15);
        Phase01UIFactory.CreateButton(parent, "Friends", new Vector2(1f, 1f), new Vector2(-190f, -38f), new Vector2(66f, 44f), "FRIENDS", delegate { ShowInfo("FRIENDS", "FRIENDS INTEGRATION POINT\nConnect a real multiplayer provider to populate this list."); }, Phase01UIFactory.PurpleDark, 14);
    }

    private void BuildLeftMenu()
    {
        Image menu = Phase01UIFactory.CreatePanel(canvas.transform, "Left navigation", new Vector2(0f, 0f), new Vector2(0.17f, 1f), new Vector4(12f, 88f, 0f, -88f), Phase01UIFactory.PanelColor);
        Transform parent = menu.transform;
        string[] labels = { "STORE", "CHARACTER", "INVENTORY", "MISSIONS", "EVENTS", "BATTLE PASS", "SPECIAL OFFERS" };
        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            Phase01UIFactory.CreateButton(parent, labels[i], new Vector2(0f, 1f), new Vector2(86f, -122f - i * 62f), new Vector2(154f, 48f), labels[i], delegate { OnLeftMenu(index); }, Phase01UIFactory.PurpleDark, 17);
        }
    }

    private void BuildRightMenu()
    {
        Image menu = Phase01UIFactory.CreatePanel(canvas.transform, "Right social navigation", new Vector2(0.83f, 0f), new Vector2(1f, 1f), new Vector4(0f, 88f, 12f, -88f), Phase01UIFactory.PanelColor);
        Transform parent = menu.transform;
        string[] labels = { "CHARACTER", "FRIENDS", "TEAM INVITE", "SOCIAL" };
        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            Phase01UIFactory.CreateButton(parent, labels[i], new Vector2(1f, 1f), new Vector2(-82f, -122f - i * 66f), new Vector2(142f, 50f), labels[i], delegate { OnRightMenu(index); }, Phase01UIFactory.PurpleDark, 16);
        }
    }

    private void BuildBottomMenu()
    {
        Image menu = Phase01UIFactory.CreatePanel(canvas.transform, "Bottom navigation", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector4(12f, 12f, 260f, 76f), Phase01UIFactory.PanelColor);
        Transform parent = menu.transform;
        string[] labels = { "WEAPONS", "VAULT", "CHARACTER", "INVENTORY", "TRAINING", "GAME MODES" };
        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            Phase01UIFactory.CreateButton(parent, labels[i], new Vector2(0f, 0f), new Vector2(66f + i * 116f, 43f), new Vector2(106f, 44f), labels[i], delegate { OnBottomMenu(index); }, Phase01UIFactory.PurpleDark, 14);
        }
        Phase01UIFactory.CreateButton(canvas.transform, "START", new Vector2(1f, 0f), new Vector2(-140f, 116f), new Vector2(238f, 106f), "START\nBATTLE ROYALE", delegate { lobby.OpenModeSelection(); }, new Color(0.62f, 0.25f, 0.92f), 25);
    }

    private void BuildCharacterControls()
    {
        characterNameText = Phase01UIFactory.CreateText(canvas.transform, "Selected character", new Vector2(0.5f, 0f), new Vector2(0f, 112f), new Vector2(400f, 30f), "KAIDEN", 25, TextAnchor.MiddleCenter);
        Phase01UIFactory.CreateButton(canvas.transform, "Rotate left", new Vector2(0.5f, 0f), new Vector2(-92f, 60f), new Vector2(52f, 44f), "<", delegate { lobby.RotateCharacter(-15f); }, Phase01UIFactory.PurpleDark, 22);
        Phase01UIFactory.CreateButton(canvas.transform, "Reset rotation", new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(76f, 44f), "RESET", delegate { lobby.ResetCharacterRotation(); }, Phase01UIFactory.PurpleDark, 13);
        Phase01UIFactory.CreateButton(canvas.transform, "Rotate right", new Vector2(0.5f, 0f), new Vector2(92f, 60f), new Vector2(52f, 44f), ">", delegate { lobby.RotateCharacter(15f); }, Phase01UIFactory.PurpleDark, 22);
    }

    private void BuildModePanel()
    {
        Image overlay = Phase01UIFactory.CreatePanel(canvas.transform, "Game mode overlay", Vector2.zero, Vector2.one, Vector4.zero, new Color(0.015f, 0.01f, 0.025f, 0.96f));
        modePanel = overlay.gameObject;
        Image dialog = FixedPanel(modePanel.transform, "Game mode dialog", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(650f, 520f), Phase01UIFactory.PanelColor);
        Transform parent = dialog.transform;
        Phase01UIFactory.CreateText(parent, "Mode title", new Vector2(0.5f, 0.5f), new Vector2(0f, 215f), new Vector2(580f, 48f), "SELECT GAME MODE", 30, TextAnchor.MiddleCenter);
        Phase01UIFactory.CreateButton(parent, "Solo", new Vector2(0.5f, 0.5f), new Vector2(-190f, 125f), new Vector2(170f, 58f), "SOLO", delegate { SelectMode(Phase01GameMode.Solo); }, Phase01UIFactory.PurpleDark, 21);
        Phase01UIFactory.CreateButton(parent, "Duo", new Vector2(0.5f, 0.5f), new Vector2(0f, 125f), new Vector2(170f, 58f), "DUO", delegate { SelectMode(Phase01GameMode.Duo); }, Phase01UIFactory.PurpleDark, 21);
        Phase01UIFactory.CreateButton(parent, "Squad", new Vector2(0.5f, 0.5f), new Vector2(190f, 125f), new Vector2(170f, 58f), "SQUAD", delegate { SelectMode(Phase01GameMode.Squad); }, Phase01UIFactory.PurpleDark, 21);
        modeSelectedText = Phase01UIFactory.CreateText(parent, "Selected mode", new Vector2(0.5f, 0.5f), new Vector2(0f, 48f), new Vector2(570f, 32f), "SELECTED: SOLO | TEAM: 1", 21, TextAnchor.MiddleCenter);
        modeInfoText = Phase01UIFactory.CreateText(parent, "Match information", new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(570f, 30f), "MAP: STRYKER PLAZA", 18, TextAnchor.MiddleCenter, Phase01UIFactory.MutedText);
        modeStatusText = Phase01UIFactory.CreateText(parent, "Mode status", new Vector2(0.5f, 0.5f), new Vector2(0f, -48f), new Vector2(570f, 52f), "SELECT A MODE", 17, TextAnchor.MiddleCenter, new Color(1f, 0.78f, 0.35f));
        Phase01UIFactory.CreateButton(parent, "Confirm matchmaking", new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), new Vector2(290f, 58f), "CONFIRM / MATCHMAKE", delegate { lobby.ConfirmMatchmaking(); }, Phase01UIFactory.Purple, 18);
        Phase01UIFactory.CreateButton(parent, "Local preview", new Vector2(0.5f, 0.5f), new Vector2(0f, -190f), new Vector2(290f, 48f), "LOCAL WAITING PREVIEW", delegate { lobby.OpenLocalWaitingPreview(); }, Phase01UIFactory.PurpleDark, 15);
        Phase01UIFactory.CreateButton(parent, "Back", new Vector2(0.5f, 0.5f), new Vector2(235f, -220f), new Vector2(120f, 42f), "BACK", delegate { modePanel.SetActive(false); }, Phase01UIFactory.PurpleDark, 16);
        modePanel.SetActive(false);
    }

    private void BuildInfoPanel()
    {
        Image overlay = Phase01UIFactory.CreatePanel(canvas.transform, "Information overlay", Vector2.zero, Vector2.one, Vector4.zero, new Color(0.015f, 0.01f, 0.025f, 0.96f));
        infoPanel = overlay.gameObject;
        Image dialog = FixedPanel(infoPanel.transform, "Information dialog", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(650f, 430f), Phase01UIFactory.PanelColor);
        Transform parent = dialog.transform;
        infoTitle = Phase01UIFactory.CreateText(parent, "Information title", new Vector2(0.5f, 0.5f), new Vector2(0f, 165f), new Vector2(580f, 44f), "STRYKER", 28, TextAnchor.MiddleCenter);
        infoBody = Phase01UIFactory.CreateText(parent, "Information body", new Vector2(0.5f, 0.5f), new Vector2(0f, 72f), new Vector2(580f, 130f), "", 18, TextAnchor.MiddleCenter, Phase01UIFactory.MutedText);
        infoActions = Phase01UIFactory.CreateFixedRect(parent, "Information actions", new Vector2(0.5f, 0.5f), new Vector2(0f, -45f), new Vector2(580f, 80f));
        Phase01UIFactory.CreateButton(parent, "Close", new Vector2(0.5f, 0.5f), new Vector2(0f, -165f), new Vector2(160f, 48f), "BACK", delegate { infoPanel.SetActive(false); }, Phase01UIFactory.PurpleDark, 18);
        infoPanel.SetActive(false);
    }

    private void OnLeftMenu(int index)
    {
        switch (index)
        {
            case 0: ShowInfo("STORE", "STORE INTEGRATION POINT\nCatalog, currency and purchases require a backend."); break;
            case 1: ShowCharacter(); break;
            case 2: ShowInventory(); break;
            case 3: ShowInfo("MISSIONS", "MISSIONS INTEGRATION POINT\nNo remote mission progress is simulated."); break;
            case 4: ShowInfo("EVENTS", "EVENTS INTEGRATION POINT\nConnect the live-ops service when available."); break;
            case 5: ShowInfo("BATTLE PASS", "BATTLE PASS INTEGRATION POINT\nNo purchase or progression is pretended."); break;
            default: ShowInfo("SPECIAL OFFERS", "SPECIAL OFFERS INTEGRATION POINT\nOffers require a configured backend."); break;
        }
    }

    private void OnRightMenu(int index)
    {
        if (index == 0) ShowCharacter();
        else if (index == 1) ShowInfo("FRIENDS LIST", "FRIENDS INTEGRATION POINT\nOnly real provider entries may appear here.");
        else if (index == 2) ShowInfo("TEAM INVITATIONS", "TEAM INVITATIONS INTEGRATION POINT\nNo fake invitations or online players are created.");
        else ShowInfo("SOCIAL", "SOCIAL INTEGRATION POINT\nChat and social services are not connected.");
    }

    private void OnBottomMenu(int index)
    {
        switch (index)
        {
            case 0: ShowInfo("WEAPONS", "WEAPON SYSTEMS ARE OUTSIDE PHASE 01."); break;
            case 1: ShowInfo("VAULT", "VAULT INTEGRATION POINT\nItem storage requires a backend."); break;
            case 2: ShowCharacter(); break;
            case 3: ShowInventory(); break;
            case 4: ShowInfo("TRAINING", "TRAINING INTEGRATION POINT\nNo combat training is started in Phase 01."); break;
            default: ShowModeSelection(); break;
        }
    }

    private void SelectMode(Phase01GameMode mode)
    {
        lobby.ModeManager.SelectMode(mode);
        RefreshMode();
    }

    public void ShowModeSelection()
    {
        infoPanel.SetActive(false);
        modePanel.SetActive(true);
        RefreshMode();
    }

    public void ShowModeStatus(string value)
    {
        if (modeStatusText != null) modeStatusText.text = value;
    }

    private void RefreshMode()
    {
        if (lobby == null || lobby.ModeManager == null) return;
        modeSelectedText.text = "SELECTED: " + session.ModeName + "  |  TEAM: " + session.TeamSize;
        modeInfoText.text = "MAP: " + lobby.ModeManager.MapName + "  |  PHASE 01";
        modeStatusText.text = lobby.ModeManager.Status;
    }

    public void RefreshCharacter()
    {
        if (session == null || characterNameText == null) return;
        CharacterDefinition definition = session.SelectedCharacter;
        characterNameText.text = definition.displayName + "  |  DRAG RIGHT TO INSPECT";
        Texture2D portrait = Resources.Load<Texture2D>("Portraits/" + definition.id);
        if (portrait != null && avatarImage != null)
        {
            avatarImage.sprite = Sprite.Create(portrait, new Rect(0f, 0f, portrait.width, portrait.height), new Vector2(0.5f, 0.5f), 100f);
            avatarImage.enabled = true;
        }
    }

    public void ShowCharacter()
    {
        ShowInfo("CHARACTER INSPECTION", session.SelectedCharacter.displayName + "\nUse the arrow buttons or drag the right side of the 3D view to rotate the full-body model.");
        AddInfoAction("PREVIOUS", -180f, delegate { lobby.SelectCharacter((session.SelectedCharacterIndex + session.Roster.Length - 1) % session.Roster.Length); ShowCharacter(); });
        AddInfoAction("NEXT", 0f, delegate { lobby.SelectCharacter((session.SelectedCharacterIndex + 1) % session.Roster.Length); ShowCharacter(); });
        AddInfoAction("ROTATE", 180f, delegate { lobby.RotateCharacter(30f); });
    }

    public void ShowInventory()
    {
        ShowInfo("INVENTORY / LOADOUT", "APPROVED CHARACTER LOADOUT\nInventory backend integration point — no items are faked.");
        AddInfoAction("EQUIP KAIDEN", -180f, delegate { lobby.SelectCharacter(0); ShowInventory(); });
        AddInfoAction("EQUIP LIANA", 0f, delegate { lobby.SelectCharacter(1); ShowInventory(); });
        AddInfoAction("CLOSE", 180f, delegate { infoPanel.SetActive(false); });
    }

    public void ShowSettings()
    {
        ShowInfo("SETTINGS / GRAPHICS", "CURRENT QUALITY: " + Phase01PerformanceSettings.CurrentQualityName + "\nScalable URP settings; Android profiling is still required.");
        AddInfoAction("LOW", -180f, delegate { SetQuality(0); });
        AddInfoAction("MEDIUM", 0f, delegate { SetQuality(2); });
        AddInfoAction("HIGH", 180f, delegate { SetQuality(4); });
    }

    private void SetQuality(int index)
    {
        Phase01PerformanceSettings.SetQuality(index);
        ShowSettings();
    }

    private void ShowInfo(string title, string body)
    {
        modePanel.SetActive(false);
        infoPanel.SetActive(true);
        infoTitle.text = title;
        infoBody.text = body;
        ClearInfoActions();
    }

    private void AddInfoAction(string label, float x, UnityEngine.Events.UnityAction action)
    {
        Phase01UIFactory.CreateButton(infoActions, label, new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(170f, 54f), label, action, Phase01UIFactory.PurpleDark, 15);
    }

    private void ClearInfoActions()
    {
        for (int i = infoActions.childCount - 1; i >= 0; i--)
        {
            infoActions.GetChild(i).gameObject.SetActive(false);
            Destroy(infoActions.GetChild(i).gameObject);
        }
    }

    private static Image FixedPanel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        RectTransform rect = Phase01UIFactory.CreateFixedRect(parent, name, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.42f, 0.18f, 0.65f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);
        return image;
    }
}

using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Waiting-area status UI. Remote entries come only from Phase01MultiplayerBridge events.</summary>
public sealed class Phase01WaitingAreaManager : MonoBehaviour
{
    private Phase01WaitingAreaController controller;
    private Phase01Session session;
    private Canvas canvas;
    private Text countdownText;
    private Text connectionText;
    private Text playerCountText;
    private Text teamText;
    private Text statusText;
    private Button readyButton;
    private Button runButton;
    private bool localReady;
    private bool runEnabled;
    private float preparationSeconds = 60f;

    public void Initialize(Phase01WaitingAreaController waitingController)
    {
        controller = waitingController;
        session = Phase01Session.Instance;
        canvas = Phase01UIFactory.CreateCanvas("Phase 01 Waiting Area UI");
        BuildUI();
        if (session.Multiplayer != null) session.Multiplayer.PlayersChanged += RefreshPlayers;
        RefreshAll();
    }

    private void BuildUI()
    {
        Image top = Phase01UIFactory.CreatePanel(canvas.transform, "Waiting top bar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector4(12f, -84f, 12f, 0f), Phase01UIFactory.PanelColor);
        Transform topTransform = top.transform;
        Phase01UIFactory.CreateText(topTransform, "Waiting title", new Vector2(0f, 1f), new Vector2(28f, -27f), new Vector2(420f, 30f), "STRYKER  |  WAITING AREA", 25);
        Phase01UIFactory.CreateText(topTransform, "Mode", new Vector2(0f, 1f), new Vector2(28f, -59f), new Vector2(420f, 24f), session.ModeName + "  |  PHASE 01", 17, TextAnchor.MiddleLeft, Phase01UIFactory.MutedText);
        connectionText = Phase01UIFactory.CreateText(topTransform, "Connection", new Vector2(1f, 1f), new Vector2(-28f, -27f), new Vector2(570f, 28f), "CONNECTION", 17, TextAnchor.MiddleRight, new Color(1f, 0.78f, 0.35f));
        playerCountText = Phase01UIFactory.CreateText(topTransform, "Player count", new Vector2(1f, 1f), new Vector2(-28f, -59f), new Vector2(570f, 24f), "ONLINE: 0  |  LOCAL: 1", 17, TextAnchor.MiddleRight, Phase01UIFactory.MutedText);

        Image teamPanel = Phase01UIFactory.CreatePanel(canvas.transform, "Team panel", new Vector2(0f, 0f), new Vector2(0.25f, 1f), new Vector4(12f, 92f, 0f, -96f), Phase01UIFactory.PanelColor);
        Phase01UIFactory.CreateText(teamPanel.transform, "Team title", new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(250f, 32f), "TEAM / PLAYERS", 21, TextAnchor.MiddleCenter);
        teamText = Phase01UIFactory.CreateStretchText(teamPanel.transform, "Team players", Vector2.zero, Vector2.one, new Vector4(18f, 70f, 18f, 58f), "", 17, TextAnchor.UpperLeft, Phase01UIFactory.MutedText);

        countdownText = Phase01UIFactory.CreateText(canvas.transform, "Countdown", new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(500f, 42f), "AWAITING MATCHMAKER", 29, TextAnchor.MiddleCenter);
        statusText = Phase01UIFactory.CreateText(canvas.transform, "Preparation status", new Vector2(0.5f, 1f), new Vector2(0f, -169f), new Vector2(650f, 52f), "", 18, TextAnchor.MiddleCenter, new Color(1f, 0.78f, 0.35f));

        Image controls = Phase01UIFactory.CreatePanel(canvas.transform, "Waiting controls", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector4(12f, 12f, 12f, 82f), Phase01UIFactory.PanelColor);
        Transform controlTransform = controls.transform;
        readyButton = Phase01UIFactory.CreateButton(controlTransform, "Ready", new Vector2(0f, 0f), new Vector2(90f, 47f), new Vector2(150f, 48f), "READY", delegate { ToggleReady(); }, Phase01UIFactory.Purple, 18);
        Phase01UIFactory.CreateButton(controlTransform, "Jump", new Vector2(0f, 0f), new Vector2(260f, 47f), new Vector2(150f, 48f), "JUMP", delegate { controller.RequestLocalJump(); }, Phase01UIFactory.PurpleDark, 18);
        runButton = Phase01UIFactory.CreateButton(controlTransform, "Run", new Vector2(0f, 0f), new Vector2(430f, 47f), new Vector2(150f, 48f), "RUN: OFF", delegate { ToggleRun(); }, Phase01UIFactory.PurpleDark, 17);
        Phase01UIFactory.CreateButton(controlTransform, "Inspect", new Vector2(0f, 0f), new Vector2(600f, 47f), new Vector2(150f, 48f), "INSPECT", delegate { controller.RotateLocalCharacter(30f); }, Phase01UIFactory.PurpleDark, 17);
        Phase01UIFactory.CreateButton(controlTransform, "Leave", new Vector2(1f, 0f), new Vector2(-90f, 47f), new Vector2(150f, 48f), "LEAVE", delegate { Phase01SceneRouter.OpenMainLobby(); }, Phase01UIFactory.PurpleDark, 18);
    }

    private void Update()
    {
        if (session == null) return;
        if (session.Multiplayer != null)
        {
            connectionText.text = session.WaitingPreview ? "CONNECTION: LOCAL PREVIEW — OFFLINE" : session.Multiplayer.Status;
            playerCountText.text = "ONLINE: " + session.Multiplayer.OnlinePlayerCount + "  |  LOCAL: 1";
        }
        bool canPrepare = session.WaitingPreview || (session.Multiplayer != null && session.Multiplayer.IsConnected);
        if (canPrepare && preparationSeconds > 0f)
        {
            preparationSeconds = Mathf.Max(0f, preparationSeconds - Time.deltaTime);
            int seconds = Mathf.CeilToInt(preparationSeconds);
            countdownText.text = (session.WaitingPreview ? "LOCAL PREPARATION  " : "MATCH PREPARATION  ") + string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
            if (preparationSeconds <= 0f) statusText.text = session.WaitingPreview ? "LOCAL PREVIEW COMPLETE — FUSION STILL REQUIRED FOR ONLINE" : "PREPARATION COMPLETE — EXTERNAL MATCH FLOW REQUIRED";
        }
        else if (!canPrepare)
        {
            countdownText.text = "AWAITING MATCHMAKER";
        }
    }

    private void ToggleReady()
    {
        localReady = !localReady;
        if (controller.LocalPlayer != null) controller.LocalPlayer.LocalReady = localReady;
        SetButtonLabel(readyButton, localReady ? "CANCEL READY" : "READY");
        statusText.text = localReady ? "LOCAL READY — PROVIDER READY SYNC PENDING" : "LOCAL READY CANCELLED";
    }

    private void ToggleRun()
    {
        runEnabled = !runEnabled;
        controller.SetLocalRun(runEnabled);
        SetButtonLabel(runButton, runEnabled ? "RUN: ON" : "RUN: OFF");
    }

    private void RefreshAll()
    {
        if (session.Multiplayer != null)
        {
            connectionText.text = session.WaitingPreview ? "CONNECTION: LOCAL PREVIEW — OFFLINE" : session.Multiplayer.Status;
            playerCountText.text = "ONLINE: " + session.Multiplayer.OnlinePlayerCount + "  |  LOCAL: 1";
            statusText.text = session.WaitingPreview ? "LOCAL PREVIEW — NOT CONNECTED" : "FUSION SDK + APP ID REQUIRED FOR MATCHMAKING";
        }
        RefreshPlayers();
    }

    private void RefreshPlayers()
    {
        if (teamText == null || session == null) return;
        StringBuilder builder = new StringBuilder();
        builder.AppendLine("LOCAL: " + session.PlayerName + (localReady ? " [READY]" : " [NOT READY]"));
        builder.AppendLine("MODE: " + session.ModeName + "  |  TEAM SIZE: " + session.TeamSize);
        if (session.Multiplayer == null || session.Multiplayer.OnlinePlayerCount == 0)
        {
            builder.Append("REMOTE: NONE CONNECTED");
        }
        else
        {
            Phase01RemotePlayerInfo[] players = session.Multiplayer.GetRemotePlayers();
            for (int i = 0; i < players.Length; i++)
            {
                builder.AppendLine("REMOTE: " + players[i].Username + (players[i].IsReady ? " [READY]" : " [WAITING]"));
            }
        }
        teamText.text = builder.ToString();
        if (session.Multiplayer != null) playerCountText.text = "ONLINE: " + session.Multiplayer.OnlinePlayerCount + "  |  LOCAL: 1";
    }

    private static void SetButtonLabel(Button button, string value)
    {
        if (button == null) return;
        Text label = button.GetComponentInChildren<Text>();
        if (label != null) label.text = value;
    }

    private void OnDestroy()
    {
        if (session != null && session.Multiplayer != null) session.Multiplayer.PlayersChanged -= RefreshPlayers;
    }
}

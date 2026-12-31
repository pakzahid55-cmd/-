using System.Collections.Generic;
using UnityEngine;

/// <summary>Scene owner for the playable 3D waiting area and provider-driven remote avatars.</summary>
public sealed class Phase01WaitingAreaController : MonoBehaviour
{
    public Phase01Session Session { get; private set; }
    public Phase01WaitingPlayerController LocalPlayer { get; private set; }
    public Phase01PlayerSpawnManager SpawnManager { get; private set; }
    public Phase01LobbyCameraController CameraRig { get; private set; }
    public Phase01WaitingAreaManager UIManager { get; private set; }
    public GameObject EnvironmentRoot { get; private set; }

    private readonly Dictionary<string, GameObject> remoteAvatars = new Dictionary<string, GameObject>();
    private Phase01ObjectPool avatarPool;
    private Camera waitingCamera;
    private float localSyncTimer;

    private void Awake()
    {
        Session = Phase01Session.Ensure();
        Phase01PerformanceSettings.Apply();
        CreateCamera();
        EnvironmentRoot = Phase01EnvironmentBuilder.Build(transform, true);
        SpawnManager = gameObject.AddComponent<Phase01PlayerSpawnManager>();
        avatarPool = gameObject.AddComponent<Phase01ObjectPool>();
        CreateLocalPlayer();
        CreateCameraRig();
        SubscribeToMultiplayer();

        UIManager = gameObject.AddComponent<Phase01WaitingAreaManager>();
        UIManager.Initialize(this);
    }

    private void CreateCamera()
    {
        waitingCamera = Camera.main;
        if (waitingCamera == null)
        {
            GameObject cameraObject = new GameObject("Phase 01 Waiting Area Camera");
            waitingCamera = cameraObject.AddComponent<Camera>();
            waitingCamera.tag = "MainCamera";
        }
        waitingCamera.fieldOfView = 55f;
        waitingCamera.allowHDR = true;
        waitingCamera.clearFlags = CameraClearFlags.Skybox;
    }

    private void CreateLocalPlayer()
    {
        GameObject playerObject = new GameObject("Local waiting player");
        playerObject.transform.SetParent(transform, false);
        LocalPlayer = playerObject.AddComponent<Phase01WaitingPlayerController>();
        LocalPlayer.Initialize(SpawnManager.GetSpawnPosition(0), Session.SelectedCharacter);
    }

    private void CreateCameraRig()
    {
        CameraRig = waitingCamera.gameObject.AddComponent<Phase01LobbyCameraController>();
        CameraRig.Distance = 6.2f;
        CameraRig.Pitch = 18f;
        CameraRig.Initialize(LocalPlayer.transform, waitingCamera);
        LocalPlayer.CameraRig = CameraRig;
    }

    private void SubscribeToMultiplayer()
    {
        if (Session.Multiplayer == null) return;
        Session.Multiplayer.RemotePlayerJoined += OnRemotePlayerJoined;
        Session.Multiplayer.RemotePlayerLeft += OnRemotePlayerLeft;
        Session.Multiplayer.PlayersChanged += OnPlayersChanged;
        Phase01RemotePlayerInfo[] existingPlayers = Session.Multiplayer.GetRemotePlayers();
        for (int i = 0; i < existingPlayers.Length; i++) OnRemotePlayerJoined(existingPlayers[i]);
    }

    private void OnRemotePlayerJoined(Phase01RemotePlayerInfo info)
    {
        if (info == null || remoteAvatars.ContainsKey(info.PlayerId)) return;
        CharacterDefinition[] roster = CharacterRoster.All();
        int characterIndex = Mathf.Clamp(info.CharacterIndex, 0, roster.Length - 1);
        CharacterDefinition definition = roster[characterIndex];
        GameObject avatar = avatarPool.Get("remote_" + characterIndex, transform, delegate { return CharacterFactory.Create(definition, Vector3.zero); });
        if (avatar == null) return;
        avatar.name = "Remote player " + info.Username;
        avatar.transform.position = info.Position;
        Phase01CharacterPresentation presentation = avatar.GetComponent<Phase01CharacterPresentation>();
        if (presentation == null)
        {
            presentation = avatar.AddComponent<Phase01CharacterPresentation>();
            presentation.Initialize();
        }
        if (presentation.Visual != null) presentation.Visual.PreserveRootPosition = true;
        avatar.transform.position = info.Position;
        remoteAvatars[info.PlayerId] = avatar;
    }

    private void OnRemotePlayerLeft(string playerId)
    {
        GameObject avatar;
        if (!remoteAvatars.TryGetValue(playerId, out avatar)) return;
        remoteAvatars.Remove(playerId);
        if (avatar != null && avatarPool != null) avatarPool.Release(avatar);
    }

    private void OnPlayersChanged()
    {
        if (Session.Multiplayer == null) return;
        Phase01RemotePlayerInfo[] players = Session.Multiplayer.GetRemotePlayers();
        List<string> activeIds = new List<string>();
        for (int i = 0; i < players.Length; i++)
        {
            activeIds.Add(players[i].PlayerId);
            GameObject avatar;
            if (remoteAvatars.TryGetValue(players[i].PlayerId, out avatar) && avatar != null)
            {
                avatar.transform.position = players[i].Position;
            }
        }

        List<string> existingIds = new List<string>(remoteAvatars.Keys);
        for (int i = 0; i < existingIds.Count; i++)
        {
            if (!activeIds.Contains(existingIds[i])) OnRemotePlayerLeft(existingIds[i]);
        }
    }

    public void RotateLocalCharacter(float degrees)
    {
        if (LocalPlayer != null) LocalPlayer.RotateModel(degrees);
    }

    public void RequestLocalJump()
    {
        if (LocalPlayer != null) LocalPlayer.RequestJump();
    }

    public void SetLocalRun(bool value)
    {
        if (LocalPlayer != null) LocalPlayer.SetRun(value);
    }

    private void Update()
    {
        foreach (KeyValuePair<string, GameObject> pair in remoteAvatars)
        {
            if (pair.Value == null) continue;
            Phase01CharacterPresentation presentation = pair.Value.GetComponent<Phase01CharacterPresentation>();
            if (presentation != null) presentation.Tick(Time.deltaTime, 0f, false);
        }

        localSyncTimer += Time.deltaTime;
        if (localSyncTimer >= 0.1f && Session.Multiplayer != null && LocalPlayer != null)
        {
            localSyncTimer = 0f;
            Session.Multiplayer.PublishLocalPlayerInfo("local", Session.PlayerName, Session.SelectedCharacterIndex, LocalPlayer.transform.position, LocalPlayer.LocalReady);
        }
    }

    private void OnDestroy()
    {
        if (Session != null && Session.Multiplayer != null)
        {
            Session.Multiplayer.RemotePlayerJoined -= OnRemotePlayerJoined;
            Session.Multiplayer.RemotePlayerLeft -= OnRemotePlayerLeft;
            Session.Multiplayer.PlayersChanged -= OnPlayersChanged;
        }
    }
}

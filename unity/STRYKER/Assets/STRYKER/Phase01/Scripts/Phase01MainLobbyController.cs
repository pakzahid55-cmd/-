using UnityEngine;

/// <summary>Scene owner for the original 3D main lobby and character presentation.</summary>
public sealed class Phase01MainLobbyController : MonoBehaviour
{
    public Phase01Session Session { get; private set; }
    public Phase01CharacterPreviewController CharacterPreview { get; private set; }
    public Phase01LobbyCharacterController LobbyCharacter { get; private set; }
    public Phase01LobbyCameraController CameraRig { get; private set; }
    public Phase01LobbyUIManager UIManager { get; private set; }
    public Phase01GameModeSelectionManager ModeManager { get; private set; }
    public GameObject EnvironmentRoot { get; private set; }

    private Camera lobbyCamera;
    private Transform inspectionTarget;

    private void Awake()
    {
        Session = Phase01Session.Ensure();
        Phase01PerformanceSettings.Apply();
        CreateCamera();
        EnvironmentRoot = Phase01EnvironmentBuilder.Build(transform, false);
        CreateCharacterPreview();
        CreateCameraRig();

        ModeManager = gameObject.AddComponent<Phase01GameModeSelectionManager>();
        ModeManager.Initialize(Session);
        UIManager = gameObject.AddComponent<Phase01LobbyUIManager>();
        UIManager.Initialize(this);
    }

    private void CreateCamera()
    {
        lobbyCamera = Camera.main;
        if (lobbyCamera == null)
        {
            GameObject cameraObject = new GameObject("Phase 01 Main Lobby Camera");
            lobbyCamera = cameraObject.AddComponent<Camera>();
            lobbyCamera.tag = "MainCamera";
        }
        lobbyCamera.fieldOfView = 50f;
        lobbyCamera.allowHDR = true;
        lobbyCamera.clearFlags = CameraClearFlags.Skybox;
    }

    private void CreateCharacterPreview()
    {
        GameObject previewRoot = new GameObject("Selected character display");
        previewRoot.transform.SetParent(transform, false);
        previewRoot.transform.position = new Vector3(0f, 0.22f, 0f);
        CharacterPreview = previewRoot.AddComponent<Phase01CharacterPreviewController>();
        CharacterPreview.Initialize(Session.SelectedCharacter);
        LobbyCharacter = previewRoot.AddComponent<Phase01LobbyCharacterController>();
        LobbyCharacter.Initialize(CharacterPreview);

        GameObject target = new GameObject("Character inspection target");
        target.transform.SetParent(transform, false);
        target.transform.position = new Vector3(0f, 1.12f, 0f);
        inspectionTarget = target.transform;
    }

    private void CreateCameraRig()
    {
        CameraRig = lobbyCamera.gameObject.AddComponent<Phase01LobbyCameraController>();
        CameraRig.Initialize(inspectionTarget, lobbyCamera);
    }

    public void SelectCharacter(int index)
    {
        Session.SelectCharacter(index);
        if (LobbyCharacter != null) LobbyCharacter.SetCharacter(Session.SelectedCharacter);
        else if (CharacterPreview != null) CharacterPreview.SetCharacter(Session.SelectedCharacter);
        if (UIManager != null) UIManager.RefreshCharacter();
    }

    public void RotateCharacter(float degrees)
    {
        if (LobbyCharacter != null) LobbyCharacter.Rotate(degrees);
        else if (CharacterPreview != null) CharacterPreview.Rotate(degrees);
    }

    public void ResetCharacterRotation()
    {
        if (LobbyCharacter != null) LobbyCharacter.ResetRotation();
        else if (CharacterPreview != null) CharacterPreview.SetRotation(0f);
    }

    public void OpenModeSelection()
    {
        if (UIManager != null) UIManager.ShowModeSelection();
    }

    public void ConfirmMatchmaking()
    {
        if (ModeManager == null) return;
        if (!ModeManager.ConfirmMatchmaking() && UIManager != null) UIManager.ShowModeStatus(ModeManager.Status);
    }

    public void OpenLocalWaitingPreview()
    {
        if (ModeManager != null) ModeManager.OpenLocalPreview();
    }

    public void ShowSettings()
    {
        if (UIManager != null) UIManager.ShowSettings();
    }
}

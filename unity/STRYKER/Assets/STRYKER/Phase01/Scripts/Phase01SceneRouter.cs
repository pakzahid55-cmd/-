using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Central navigation for the two Phase 01 scenes.</summary>
public static class Phase01SceneRouter
{
    public const string MainLobbyScene = "MainLobby";
    public const string WaitingAreaScene = "WaitingArea";

    private const string MainLobbyPath = "Assets/STRYKER/Phase01/Scenes/MainLobby.unity";
    private const string WaitingAreaPath = "Assets/STRYKER/Phase01/Scenes/WaitingArea.unity";

    public static void OpenMainLobby()
    {
        Load(MainLobbyScene, MainLobbyPath);
    }

    public static void OpenWaitingArea(bool localPreview)
    {
        Phase01Session session = Phase01Session.Ensure();
        session.WaitingPreview = localPreview;
        Load(WaitingAreaScene, WaitingAreaPath);
    }

    private static void Load(string sceneName, string scenePath)
    {
        if (Phase01Session.Instance == null) Phase01Session.Ensure();
        if (SceneUtility.GetBuildIndexByScenePath(scenePath) < 0)
        {
            Debug.LogError("Phase 01 scene is missing from Build Settings: " + scenePath);
            return;
        }
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}

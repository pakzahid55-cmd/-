using UnityEngine;

/// <summary>Owns mode selection and the honest matchmaking boundary.</summary>
public sealed class Phase01GameModeSelectionManager : MonoBehaviour
{
    public Phase01Session Session { get; private set; }
    public string Status { get; private set; } = "SELECT A MODE";
    public string MapName = "STRYKER PLAZA";

    public void Initialize(Phase01Session session)
    {
        Session = session;
        Status = "SELECT A MODE";
    }

    public void SelectMode(Phase01GameMode mode)
    {
        if (Session == null) return;
        Session.SelectMode(mode);
        Status = Session.ModeName + " SELECTED — " + Session.TeamSize + " PLAYER TEAM";
    }

    public bool ConfirmMatchmaking()
    {
        if (Session == null) return false;
        if (Session.Multiplayer == null || !Session.Multiplayer.IsConnected)
        {
            Status = "MATCHMAKING UNAVAILABLE — FUSION SDK + APP ID REQUIRED";
            Debug.LogWarning(Status);
            return false;
        }

        Status = "MATCHMAKING REQUEST SENT";
        Phase01SceneRouter.OpenWaitingArea(false);
        return true;
    }

    /// <summary>Explicit local preview; it is never represented as online matchmaking.</summary>
    public void OpenLocalPreview()
    {
        Status = "LOCAL WAITING AREA PREVIEW — NOT CONNECTED";
        Phase01SceneRouter.OpenWaitingArea(true);
    }
}

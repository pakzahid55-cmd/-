using UnityEngine;
#if STRYKER_PHOTON_FUSION
using System;
using Fusion;
#endif

/// <summary>
/// Connection shell for the online milestone. Local gameplay remains usable when
/// the Photon SDK is not installed. Enabling STRYKER_PHOTON_FUSION after importing
/// Fusion 2 activates the host/join path; avatar spawning and authoritative match
/// simulation are separate milestones.
/// </summary>
public enum NetworkConnectionStatus
{
    Offline,
    Connecting,
    Active,
    Error
}

public sealed class NetworkSession : MonoBehaviour
{
    public const int MaxPlayers = 50;

    public string SessionName = "STRYKER-BATTLE-ROYALE";
    public NetworkConnectionStatus Status { get; private set; } = NetworkConnectionStatus.Offline;
    public string StatusMessage { get; private set; } = "LOCAL MODE";
    public bool IsSessionActive => Status == NetworkConnectionStatus.Active;

#if STRYKER_PHOTON_FUSION
    private NetworkRunner runner;
#endif

    public void StartHost()
    {
        StartSession(true);
    }

    public void JoinSession()
    {
        StartSession(false);
    }

    private void StartSession(bool host)
    {
        if (Status == NetworkConnectionStatus.Connecting) return;

        Status = NetworkConnectionStatus.Connecting;
        StatusMessage = host ? "CREATING 50-PLAYER SESSION..." : "JOINING SESSION...";

#if STRYKER_PHOTON_FUSION
        StartFusionSession(host);
#else
        Status = NetworkConnectionStatus.Error;
        StatusMessage = "PHOTON SDK REQUIRED — LOCAL MODE UNAFFECTED";
        Debug.LogWarning(StatusMessage);
#endif
    }

#if STRYKER_PHOTON_FUSION
    private async void StartFusionSession(bool host)
    {
        try
        {
            if (runner != null)
            {
                runner.Shutdown();
                Destroy(runner.gameObject);
                runner = null;
            }

            GameObject runnerObject = new GameObject("Photon Fusion Runner");
            runnerObject.transform.SetParent(transform, false);
            runner = runnerObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            StartGameArgs args = new StartGameArgs
            {
                GameMode = host ? GameMode.Host : GameMode.Client,
                SessionName = SessionName,
                PlayerCount = MaxPlayers,
                SceneManager = runnerObject.AddComponent<NetworkSceneManagerDefault>()
            };

            var result = await runner.StartGame(args);
            if (result.Ok)
            {
                Status = NetworkConnectionStatus.Active;
                StatusMessage = (host ? "HOST SESSION ACTIVE" : "JOINED SESSION") + " — AVATAR SYNC PENDING";
            }
            else
            {
                Status = NetworkConnectionStatus.Error;
                StatusMessage = "CONNECTION FAILED: " + result.ShutdownReason;
            }
        }
        catch (Exception exception)
        {
            Status = NetworkConnectionStatus.Error;
            StatusMessage = exception.Message;
            Debug.LogError(exception);
        }
    }
#endif

    public void Leave()
    {
#if STRYKER_PHOTON_FUSION
        if (runner != null)
        {
            NetworkRunner oldRunner = runner;
            runner = null;
            oldRunner.Shutdown();
            Destroy(oldRunner.gameObject);
        }
#endif
        Status = NetworkConnectionStatus.Offline;
        StatusMessage = "LOCAL MODE";
    }

    private void OnDestroy()
    {
        Leave();
    }
}

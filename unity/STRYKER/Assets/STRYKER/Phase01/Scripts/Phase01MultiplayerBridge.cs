using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Integration boundary for a future Fusion provider. No remote player is created
/// by this class on its own; remote entries must come from a real provider.
/// </summary>
public sealed class Phase01RemotePlayerInfo
{
    public string PlayerId;
    public string Username;
    public int CharacterIndex;
    public Vector3 Position;
    public bool IsReady;
}

public sealed class Phase01MultiplayerBridge : MonoBehaviour
{
    private readonly List<Phase01RemotePlayerInfo> remotePlayers = new List<Phase01RemotePlayerInfo>();

    public NetworkSession Session { get; private set; }
    public bool IsConnected => Session != null && Session.IsSessionActive;
    public int OnlinePlayerCount => remotePlayers.Count;
    public string Status => Session == null ? "INTEGRATION POINT — FUSION SDK REQUIRED" : Session.StatusMessage;

    public event Action PlayersChanged;
    public event Action<Phase01RemotePlayerInfo> RemotePlayerJoined;
    public event Action<string> RemotePlayerLeft;
    public event Action<Phase01RemotePlayerInfo> LocalPlayerInfoChanged;

    public void Initialize(NetworkSession session)
    {
        Session = session;
    }

    public void RequestHost()
    {
        if (Session != null) Session.StartHost();
    }

    public void RequestJoin()
    {
        if (Session != null) Session.JoinSession();
    }

    /// <summary>Publishes local state to a subscribed provider; no provider is simulated here.</summary>
    public void PublishLocalPlayerInfo(string playerId, string username, int characterIndex, Vector3 position, bool isReady)
    {
        if (LocalPlayerInfoChanged == null) return;
        LocalPlayerInfoChanged(new Phase01RemotePlayerInfo
        {
            PlayerId = playerId,
            Username = username,
            CharacterIndex = characterIndex,
            Position = position,
            IsReady = isReady
        });
    }

    /// <summary>Called only by a real multiplayer provider after a player joins.</summary>
    public void RegisterRemotePlayer(Phase01RemotePlayerInfo info)
    {
        if (info == null || string.IsNullOrEmpty(info.PlayerId)) return;
        Phase01RemotePlayerInfo existing = FindRemotePlayer(info.PlayerId);
        if (existing != null)
        {
            existing.Username = info.Username;
            existing.CharacterIndex = info.CharacterIndex;
            existing.Position = info.Position;
            existing.IsReady = info.IsReady;
            NotifyPlayersChanged();
            return;
        }

        remotePlayers.Add(info);
        if (RemotePlayerJoined != null) RemotePlayerJoined(info);
        NotifyPlayersChanged();
    }

    /// <summary>Called only by a real multiplayer provider after a player leaves.</summary>
    public void UnregisterRemotePlayer(string playerId)
    {
        Phase01RemotePlayerInfo info = FindRemotePlayer(playerId);
        if (info == null) return;
        remotePlayers.Remove(info);
        if (RemotePlayerLeft != null) RemotePlayerLeft(playerId);
        NotifyPlayersChanged();
    }

    public void UpdateRemotePlayer(Phase01RemotePlayerInfo info)
    {
        RegisterRemotePlayer(info);
    }

    public Phase01RemotePlayerInfo FindRemotePlayer(string playerId)
    {
        for (int i = 0; i < remotePlayers.Count; i++)
        {
            if (remotePlayers[i].PlayerId == playerId) return remotePlayers[i];
        }
        return null;
    }

    public Phase01RemotePlayerInfo[] GetRemotePlayers()
    {
        return remotePlayers.ToArray();
    }

    public void ClearRemotePlayers()
    {
        remotePlayers.Clear();
        NotifyPlayersChanged();
    }

    private void NotifyPlayersChanged()
    {
        if (PlayersChanged != null) PlayersChanged();
    }
}

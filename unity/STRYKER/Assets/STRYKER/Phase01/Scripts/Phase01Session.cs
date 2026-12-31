using UnityEngine;

public enum Phase01GameMode
{
    Solo,
    Duo,
    Squad
}

/// <summary>
/// Persistent Phase 01 state. The existing combat controller is intentionally untouched.
/// </summary>
public sealed class Phase01Session : MonoBehaviour
{
    public static Phase01Session Instance { get; private set; }

    public CharacterDefinition[] Roster { get; private set; }
    public int SelectedCharacterIndex { get; private set; }
    public Phase01GameMode SelectedMode { get; private set; } = Phase01GameMode.Solo;
    public bool WaitingPreview { get; set; }

    public string PlayerName = "PLAYER_ONE";
    public int PlayerLevel = 1;
    public int Experience = 0;
    public int Shilling = 1250;
    public int Pound = 75;

    public NetworkSession Network { get; private set; }
    public Phase01MultiplayerBridge Multiplayer { get; private set; }

    public CharacterDefinition SelectedCharacter
    {
        get
        {
            if (Roster == null || Roster.Length == 0) Roster = CharacterRoster.All();
            return Roster[Mathf.Clamp(SelectedCharacterIndex, 0, Roster.Length - 1)];
        }
    }

    public int TeamSize
    {
        get
        {
            switch (SelectedMode)
            {
                case Phase01GameMode.Duo: return 2;
                case Phase01GameMode.Squad: return 4;
                default: return 1;
            }
        }
    }

    public string ModeName
    {
        get
        {
            switch (SelectedMode)
            {
                case Phase01GameMode.Duo: return "DUO";
                case Phase01GameMode.Squad: return "SQUAD";
                default: return "SOLO";
            }
        }
    }

    public static Phase01Session Ensure()
    {
        if (Instance != null) return Instance;

        GameObject host = new GameObject("STRYKER Phase 01 Session");
        host.AddComponent<Phase01Session>();
        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Roster = CharacterRoster.All();
        SelectedCharacterIndex = Mathf.Clamp(SelectedCharacterIndex, 0, Roster.Length - 1);

        if (Network == null) Network = gameObject.AddComponent<NetworkSession>();
        if (Multiplayer == null) Multiplayer = gameObject.AddComponent<Phase01MultiplayerBridge>();
        Multiplayer.Initialize(Network);
    }

    public void SelectCharacter(int index)
    {
        if (Roster == null || Roster.Length == 0) Roster = CharacterRoster.All();
        SelectedCharacterIndex = Mathf.Clamp(index, 0, Roster.Length - 1);
    }

    public void SelectMode(Phase01GameMode mode)
    {
        SelectedMode = mode;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}

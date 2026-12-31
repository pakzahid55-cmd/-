using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Runtime owner for the STRYKER playable phase. The full online/server-authoritative
/// architecture from the master script is intentionally a later milestone.
/// </summary>
public sealed class GameController : MonoBehaviour
{
    public enum GameState
    {
        Lobby,
        Playing,
        Paused,
        Result
    }

    public GameState State { get; private set; } = GameState.Lobby;
    public CharacterDefinition[] Roster;
    public int SelectedCharacter { get; private set; }
    public PlayerController Player { get; private set; }
    public readonly List<BotController> Bots = new List<BotController>();
    public WorldBuilder World { get; private set; }
    public InputState Input = new InputState();
    public NetworkSession Network { get; private set; }
    public bool OnlinePanelVisible { get; private set; }

    public float MatchTime { get; private set; }
    public float ZoneTime { get; private set; }
    public float ZoneRadius { get; private set; }
    public bool ResultWon { get; private set; }
    public string LastEvent = "WELCOME TO STRYKER";

    public int AliveCount
    {
        get
        {
            int count = Player != null && Player.Health > 0f ? 1 : 0;
            foreach (BotController bot in Bots)
            {
                if (bot != null && bot.Alive) count++;
            }
            return count;
        }
    }

    private GameObject lobbyRoot;
    private GameObject matchRoot;
    private Camera gameCamera;
    private SafeZoneVisual safeZone;
    private Texture2D lobbyBackground;
    private readonly Dictionary<int, Texture2D> PortraitCache = new Dictionary<int, Texture2D>();

    private int moveTouchId = -1;
    private int aimTouchId = -1;
    private Vector2 moveOrigin;
    private Vector2 aimOrigin;

    private void Start()
    {
        Roster = CharacterRoster.All();
        Network = gameObject.AddComponent<NetworkSession>();
        CreateCamera();
        CreateLighting();
        BuildLobby();
    }

    private void CreateCamera()
    {
        gameCamera = Camera.main;
        if (gameCamera == null)
        {
            GameObject cameraObject = new GameObject("STRYKER Camera");
            gameCamera = cameraObject.AddComponent<Camera>();
            gameCamera.tag = "MainCamera";
        }
        gameCamera.fieldOfView = 60f;
    }

    private void CreateLighting()
    {
        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Sun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.45f;
            sun.color = new Color(1f, 0.93f, 0.84f);
            sun.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
        RenderSettings.ambientLight = new Color(0.28f, 0.25f, 0.34f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.12f, 0.12f, 0.17f);
        RenderSettings.fogDensity = 0.008f;
    }

    private void BuildLobby()
    {
        State = GameState.Lobby;
        ClearMatch();
        if (lobbyRoot != null) Destroy(lobbyRoot);
        lobbyRoot = new GameObject("Lobby");

        if (gameCamera != null)
        {
            gameCamera.transform.position = new Vector3(0f, 2.1f, 5.2f);
            gameCamera.transform.LookAt(new Vector3(0f, 1.1f, 0f));
        }
    }

    public void SelectCharacter(int index)
    {
        if (Roster == null || index < 0 || index >= Roster.Length) return;
        SelectedCharacter = index;
    }

    public void StartMatch()
    {
        OnlinePanelVisible = false;
        if (Roster == null || Roster.Length == 0) Roster = CharacterRoster.All();
        if (lobbyRoot != null)
        {
            Destroy(lobbyRoot);
            lobbyRoot = null;
        }
        ClearMatch();

        matchRoot = new GameObject("Match world");
        World = matchRoot.AddComponent<WorldBuilder>();
        World.Build(matchRoot.transform);

        GameObject playerObject = new GameObject("Player");
        playerObject.transform.SetParent(matchRoot.transform, false);
        Player = playerObject.AddComponent<PlayerController>();
        Player.Initialize(this, Roster[SelectedCharacter], new Vector3(0f, 0f, 8f));

        for (int i = 0; i < 11; i++)
        {
            GameObject botObject = new GameObject("Bot " + i);
            botObject.transform.SetParent(matchRoot.transform, false);
            BotController bot = botObject.AddComponent<BotController>();
            bot.Initialize(this, Roster[i % Roster.Length], FindSpawnPosition());
            Bots.Add(bot);
        }

        GameObject zoneObject = new GameObject("Safe zone");
        zoneObject.transform.SetParent(matchRoot.transform, false);
        safeZone = zoneObject.AddComponent<SafeZoneVisual>();
        safeZone.Initialize();

        MatchTime = 0f;
        ZoneRadius = 45f;
        ZoneTime = 30f;
        ResultWon = false;
        LastEvent = "MATCH START";
        State = GameState.Playing;
        ConfigureMatchVisuals();
        UpdateCamera();
    }

    public void ReturnToLobby()
    {
        BuildLobby();
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) State = GameState.Paused;
        else if (State == GameState.Paused) State = GameState.Playing;
    }

    public void ToggleOnlinePanel()
    {
        OnlinePanelVisible = !OnlinePanelVisible;
    }

    public void CloseOnlinePanel()
    {
        OnlinePanelVisible = false;
    }

    public void StartOnlineHost()
    {
        if (Network != null) Network.StartHost();
    }

    public void StartOnlineJoin()
    {
        if (Network != null) Network.JoinSession();
    }

    public void RequestReload()
    {
        Input.ReloadRequested = true;
    }

    public void RequestHeal()
    {
        Input.HealRequested = true;
    }

    public void RequestFire()
    {
        if (Player != null) Player.TryFire();
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        ReadInput();
        if (State != GameState.Playing) return;

        MatchTime += Time.deltaTime;
        if (Player != null) Player.Tick(Time.deltaTime);
        foreach (BotController bot in Bots)
        {
            if (bot != null) bot.Tick(Time.deltaTime);
        }
        UpdateZone(Time.deltaTime);
        UpdateCamera();
        CheckEnd();
    }

    private void ReadInput()
    {
        Input.Move = Vector2.zero;
        Input.Fire = false;
        Input.Sprint = false;
        if (gameCamera == null || Player == null) return;

        float horizontal = 0f;
        float vertical = 0f;
        if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
        if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
        if (UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow)) vertical += 1f;
        if (UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
        Input.Move = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        Input.Sprint = UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift);
        Input.Fire = UnityEngine.Input.GetMouseButton(0);
        if (UnityEngine.Input.GetKeyDown(KeyCode.R)) Input.ReloadRequested = true;
        if (UnityEngine.Input.GetKeyDown(KeyCode.H)) Input.HealRequested = true;
        if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
            return;
        }

        Ray ray = gameCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        float enter;
        if (ground.Raycast(ray, out enter)) Input.AimWorld = ray.GetPoint(enter);
        else Input.AimWorld = Player.transform.position + Player.transform.forward * 10f;

        ReadTouchInput();
    }

    private void ReadTouchInput()
    {
        for (int i = 0; i < UnityEngine.Input.touchCount; i++)
        {
            Touch touch = UnityEngine.Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                if (touch.position.x < Screen.width * 0.45f && moveTouchId < 0)
                {
                    moveTouchId = touch.fingerId;
                    moveOrigin = touch.position;
                }
                else if (aimTouchId < 0)
                {
                    aimTouchId = touch.fingerId;
                    aimOrigin = touch.position;
                }
            }

            if (touch.fingerId == moveTouchId)
            {
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    moveTouchId = -1;
                }
                else
                {
                    Vector2 delta = (touch.position - moveOrigin) / 60f;
                    Input.Move = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y), 1f);
                    if (Input.Move.magnitude > 0.85f) Input.Sprint = true;
                }
            }

            if (touch.fingerId == aimTouchId)
            {
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    aimTouchId = -1;
                }
                else
                {
                    Vector2 delta = (touch.position - aimOrigin) / 60f;
                    if (delta.sqrMagnitude > 0.02f && Player != null)
                    {
                        Vector3 direction = new Vector3(delta.x, 0f, -delta.y).normalized;
                        Input.AimWorld = Player.transform.position + direction * 10f;
                    }
                    Input.Fire = true;
                }
            }
        }
    }

    private void UpdateZone(float deltaTime)
    {
        if (State != GameState.Playing) return;
        ZoneTime -= deltaTime;
        if (ZoneTime <= 0f)
        {
            ZoneRadius = Mathf.Max(8f, ZoneRadius - 5f);
            ZoneTime = 20f;
            LastEvent = "ZONE SHRINKING";
        }
        if (safeZone != null) safeZone.SetZone(Vector3.zero, ZoneRadius);

        if (Player != null)
        {
            Vector2 offset = new Vector2(Player.transform.position.x, Player.transform.position.z);
            if (offset.magnitude > ZoneRadius) Player.TakeDamage(4f * deltaTime);
        }
        foreach (BotController bot in Bots)
        {
            if (bot == null || !bot.Alive) continue;
            Vector2 offset = new Vector2(bot.transform.position.x, bot.transform.position.z);
            if (offset.magnitude > ZoneRadius) bot.TakeDamage(4f * deltaTime, null);
        }
    }

    private void ConfigureMatchVisuals()
    {
        if (gameCamera != null)
        {
            gameCamera.clearFlags = CameraClearFlags.SolidColor;
            gameCamera.backgroundColor = new Color(0.20f, 0.48f, 0.78f);
            gameCamera.allowHDR = true;
        }
        RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.32f, 0.52f, 0.72f);
        RenderSettings.fogDensity = 0.004f;
    }

    private void UpdateCamera()
    {
        if (gameCamera == null || Player == null) return;
        Vector3 target = Player.transform.position;
        gameCamera.transform.position = target + new Vector3(0f, 7f, -9f);
        gameCamera.transform.LookAt(target + new Vector3(0f, 1f, 2f));
    }

    private void CheckEnd()
    {
        if (State != GameState.Playing) return;
        if (Player == null || Player.Health <= 0f)
        {
            EndMatch(false);
            return;
        }
        foreach (BotController bot in Bots)
        {
            if (bot != null && bot.Alive) return;
        }
        EndMatch(true);
    }

    private void EndMatch(bool won)
    {
        if (State == GameState.Result) return;
        State = GameState.Result;
        ResultWon = won;
        LastEvent = won ? "VICTORY ROYALE" : "ELIMINATED";
    }

    public void OnPlayerDied()
    {
        EndMatch(false);
    }

    public void OnBotDied(BotController bot, PlayerController source)
    {
        if (source != null) source.Kills++;
        if (bot != null && bot.Definition != null) LastEvent = "ELIMINATED " + bot.Definition.displayName;
    }

    public void SpawnTracer(Vector3 start, Vector3 end, Color color)
    {
        GameObject tracer = new GameObject("Tracer");
        LineRenderer line = tracer.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.startWidth = 0.035f;
        line.endWidth = 0.035f;
        line.sharedMaterial = CharacterFactory.GetMaterial(color);
        Destroy(tracer, 0.08f);
    }

    private Vector3 FindSpawnPosition()
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector3 position = new Vector3(Random.Range(-42f, 42f), 0f, Random.Range(-42f, 42f));
            if (World != null && World.IsBlocked(position, 0.7f)) continue;
            if (Player != null && Vector3.Distance(position, Player.transform.position) < 8f) continue;
            return position;
        }
        return new Vector3(20f, 0f, 20f);
    }

    public Texture2D GetLobbyBackground()
    {
        if (lobbyBackground == null) lobbyBackground = Resources.Load<Texture2D>("Lobby/lobby_background");
        return lobbyBackground;
    }

    public Texture2D GetPortrait(int index)
    {
        if (Roster == null || index < 0 || index >= Roster.Length) return null;
        if (PortraitCache.TryGetValue(index, out Texture2D cached)) return cached;
        Texture2D portrait = Resources.Load<Texture2D>("Portraits/" + Roster[index].id);
        PortraitCache[index] = portrait;
        return portrait;
    }

    private void ClearMatch()
    {
        if (matchRoot != null) Destroy(matchRoot);
        matchRoot = null;
        Player = null;
        Bots.Clear();
        World = null;
        safeZone = null;
        Input.Move = Vector2.zero;
        Input.Fire = false;
        Input.ReloadRequested = false;
        Input.HealRequested = false;
        moveTouchId = -1;
        aimTouchId = -1;
    }

    private void OnGUI()
    {
        GameHUD.Draw(this);
    }
}

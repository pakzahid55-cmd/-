using UnityEngine;

/// <summary>Simple local bot AI for the playable phase; server validation comes later.</summary>
public sealed class BotController : MonoBehaviour
{
    public GameController Game { get; private set; }
    public CharacterDefinition Definition { get; private set; }
    public bool Alive = true;
    public float Health = 100f;

    private float fireCooldown;
    private float wanderTimer;
    private CharacterVisual characterVisual;
    private Vector3 wanderDirection = Vector3.forward;

    public void Initialize(GameController game, CharacterDefinition definition, Vector3 spawn)
    {
        Game = game;
        Definition = definition;
        transform.position = spawn;
        GameObject visual = CharacterFactory.Create(definition, Vector3.zero);
        characterVisual = visual.GetComponent<CharacterVisual>();
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = Vector3.zero;

        Vector2 random = Random.insideUnitCircle.normalized;
        wanderDirection = new Vector3(random.x, 0f, random.y);
        wanderTimer = 1f + Random.value * 2f;
    }

    public void Tick(float deltaTime)
    {
        if (!Alive || Game == null || Game.State != GameController.GameState.Playing || Game.Player == null) return;
        fireCooldown -= deltaTime;

        Vector3 toPlayer = Game.Player.transform.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        Vector3 direction;
        if (distance < 24f && distance > 0.1f)
        {
            direction = toPlayer.normalized;
        }
        else
        {
            wanderTimer -= deltaTime;
            if (wanderTimer <= 0f)
            {
                Vector2 random = Random.insideUnitCircle.normalized;
                wanderDirection = new Vector3(random.x, 0f, random.y);
                wanderTimer = 1.5f + Random.value * 2.5f;
            }
            direction = wanderDirection;
        }

        float speed = distance < 24f ? 2.2f : 1.4f;
        Vector3 next = transform.position + direction * speed * deltaTime;
        next.x = Mathf.Clamp(next.x, -55f, 55f);
        next.z = Mathf.Clamp(next.z, -55f, 55f);
        if (Game.World == null || !Game.World.IsBlocked(next, 0.35f)) transform.position = next;
        if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(direction);
        if (characterVisual != null) characterVisual.Tick(deltaTime, 1f, distance < 24f);

        if (distance < 20f && fireCooldown <= 0f)
        {
            fireCooldown = 1.1f + Random.value * 1.2f;
            Vector3 start = transform.position + Vector3.up * 1.15f;
            Vector3 end = Game.Player.transform.position + Vector3.up * 1.1f;
            Game.SpawnTracer(start, end, new Color(1f, 0.25f, 0.35f));
            if (Random.value < 0.42f) Game.Player.TakeDamage(5f + Random.value * 5f);
        }
    }

    public void TakeDamage(float amount, PlayerController source)
    {
        if (!Alive) return;
        Health -= amount;
        if (Health <= 0f)
        {
            Alive = false;
            gameObject.SetActive(false);
            if (Game != null) Game.OnBotDied(this, source);
        }
    }
}

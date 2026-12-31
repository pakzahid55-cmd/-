using UnityEngine;

/// <summary>Local player controller for the first playable phase.</summary>
public sealed class PlayerController : MonoBehaviour
{
    public GameController Game { get; private set; }
    public CharacterDefinition Definition { get; private set; }
    public GameObject Visual { get; private set; }

    public float Health = 100f;
    public int Ammo = 30;
    public int Reserve = 90;
    public int Medkits = 2;
    public int Kills;
    public Vector3 AimDirection = Vector3.forward;

    private float fireCooldown;
    private float reloadTimer;
    private CharacterVisual characterVisual;

    public void Initialize(GameController game, CharacterDefinition definition, Vector3 spawn)
    {
        Game = game;
        Definition = definition;
        transform.position = spawn;

        Visual = CharacterFactory.Create(definition, Vector3.zero);
        characterVisual = Visual.GetComponent<CharacterVisual>();
        Visual.transform.SetParent(transform, false);
        Visual.transform.localPosition = Vector3.zero;
    }

    public void Tick(float deltaTime)
    {
        if (Game == null || Game.State != GameController.GameState.Playing) return;

        fireCooldown = Mathf.Max(0f, fireCooldown - deltaTime);
        if (reloadTimer > 0f)
        {
            reloadTimer -= deltaTime;
            if (reloadTimer <= 0f)
            {
                int needed = 30 - Ammo;
                int loaded = Mathf.Min(needed, Reserve);
                Ammo += loaded;
                Reserve -= loaded;
                reloadTimer = 0f;
            }
        }

        Vector2 move = Game.Input.Move;
        Vector3 direction = new Vector3(move.x, 0f, move.y);
        if (direction.sqrMagnitude > 1f) direction.Normalize();
        float speed = Game.Input.Sprint ? 7.2f : 4.8f;
        Vector3 next = transform.position + direction * speed * deltaTime;
        next.x = Mathf.Clamp(next.x, -55f, 55f);
        next.z = Mathf.Clamp(next.z, -55f, 55f);
        if (Game.World == null || !Game.World.IsBlocked(next, 0.35f)) transform.position = next;

        Vector3 aim = Game.Input.AimWorld - transform.position;
        aim.y = 0f;
        if (aim.sqrMagnitude > 0.01f)
        {
            AimDirection = aim.normalized;
            transform.rotation = Quaternion.LookRotation(AimDirection);
        }

        if (characterVisual != null) characterVisual.Tick(deltaTime, move.magnitude, Game.Input.Sprint);
        if (Game.Input.Fire) TryFire();
        if (Game.Input.ReloadRequested)
        {
            Reload();
            Game.Input.ReloadRequested = false;
        }
        if (Game.Input.HealRequested)
        {
            Heal();
            Game.Input.HealRequested = false;
        }
    }

    public void TryFire()
    {
        if (Game == null || Game.State != GameController.GameState.Playing) return;
        if (fireCooldown > 0f || reloadTimer > 0f) return;
        if (Ammo <= 0)
        {
            Reload();
            return;
        }

        Ammo--;
        fireCooldown = 0.16f;
        Vector3 origin = transform.position + Vector3.up * 1.15f;
        Vector3 direction = AimDirection.sqrMagnitude > 0.01f ? AimDirection.normalized : transform.forward;
        BotController target = null;
        float targetDistance = 35f;

        foreach (BotController bot in Game.Bots)
        {
            if (bot == null || !bot.Alive) continue;
            Vector3 toBot = bot.transform.position - transform.position;
            toBot.y = 0f;
            float distance = toBot.magnitude;
            if (distance > 35f || distance < 0.1f) continue;
            float alignment = Vector3.Dot(direction, toBot.normalized);
            if ((alignment > 0.88f || distance < 3f) && distance < targetDistance)
            {
                target = bot;
                targetDistance = distance;
            }
        }

        Vector3 end = origin + direction * 35f;
        if (target != null)
        {
            end = target.transform.position + Vector3.up * 1.1f;
            target.TakeDamage(24f, this);
        }
        Game.SpawnTracer(origin, end, new Color(0.95f, 0.78f, 0.35f));
    }

    public void Reload()
    {
        if (reloadTimer > 0f || Ammo >= 30 || Reserve <= 0) return;
        reloadTimer = 1.15f;
    }

    public void Heal()
    {
        if (Medkits <= 0 || Health >= 100f) return;
        Medkits--;
        Health = Mathf.Min(100f, Health + 35f);
    }

    public void TakeDamage(float amount)
    {
        if (Game == null || Game.State != GameController.GameState.Playing) return;
        Health = Mathf.Max(0f, Health - amount);
        if (Health <= 0f) Game.OnPlayerDied();
    }
}

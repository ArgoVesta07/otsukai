using UnityEngine;

// A loose dog (incident "LooseDog"). Put it on the dog's root (Collider2D with Is Trigger + child Visual) and switch
// it on with an IncidentTarget (Show While Active). Each time it appears it picks one of the Spawn Points, wanders
// around it and runs at the player when they come close. Touching the player pushes them back (not through walls)
// and freezes them for a moment. Nothing is taken from the bag.
// shortcut: the dog moves by transform, so it can walk through walls; add a Rigidbody2D if that shows in play.
public class LooseDog : MonoBehaviour
{
    [Tooltip("Where the dog may appear (one is picked at random each time). Empty = where it stands.")]
    [SerializeField] Transform[] spawnPoints;

    [Header("Moving (tiles, tiles per second)")]
    [SerializeField] float wanderRadius = 3f;
    [SerializeField] float wanderSpeed = 1.5f;
    [SerializeField] float chaseRadius = 4f;
    [SerializeField] float chaseSpeed = 3.5f;
    [Tooltip("Seconds between new wander points.")]
    [SerializeField] float wanderPause = 1.5f;
    [Tooltip("Tiles ahead it checks for a ringing level crossing: it stops before stepping onto one.")]
    [SerializeField] float crossingLookAhead = 0.7f;

    [Header("Touching the player")]
    [SerializeField] float pushDistance = 1.5f;
    [SerializeField] float stunSeconds = 0.75f;
    [Tooltip("Seconds the dog leaves the player alone after a jump.")]
    [SerializeField] float cooldown = 2f;
    [GameText] [SerializeField] string touchText = "Woof!";

    Vector2 home;
    Vector2 wanderTarget;
    float nextWanderAt;
    float calmUntil;
    float stunEndsAt;
    PlayerMovement stunned;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];

    void OnEnable()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform p = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (p != null) transform.position = p.position;
        }
        home = transform.position;
        wanderTarget = home;
        calmUntil = 0f;
    }

    void OnDisable()
    {
        if (stunned != null) stunned.ClearSpeedFactor(this);
        stunned = null;
    }

    void Update()
    {
        if (stunned != null && Time.time >= stunEndsAt)
        {
            stunned.ClearSpeedFactor(this);
            stunned = null;
        }

        Vector2 pos = transform.position;
        PlayerMovement player = PlayerMovement.Current;
        bool chase = player != null && Time.time >= calmUntil &&
                     Vector2.Distance(pos, player.transform.position) <= chaseRadius;

        if (chase)
        {
            Vector2 to = (Vector2)player.transform.position - pos;
            if (to.sqrMagnitude > 0.0001f && LevelCrossing.WaitBefore(pos, pos + to.normalized * crossingLookAhead)) return;   // not across a ringing crossing
            transform.position = Vector2.MoveTowards(pos, player.transform.position, chaseSpeed * Time.deltaTime);
            return;
        }

        if (Time.time >= nextWanderAt && Vector2.Distance(pos, wanderTarget) < 0.05f)
        {
            wanderTarget = home + Random.insideUnitCircle * wanderRadius;
            nextWanderAt = Time.time + wanderPause;
        }
        Vector2 w = wanderTarget - pos;
        if (w.sqrMagnitude > 0.0001f && LevelCrossing.WaitBefore(pos, pos + w.normalized * crossingLookAhead)) return;
        transform.position = Vector2.MoveTowards(pos, wanderTarget, wanderSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null || Time.time < calmUntil) return;

        calmUntil = Time.time + cooldown;
        Push(player);

        stunned = player;
        stunEndsAt = Time.time + stunSeconds;
        player.SetSpeedFactor(this, 0f);

        if (!string.IsNullOrEmpty(touchText)) Toast.Show(Loc.T(touchText));
    }

    // Moves the player away from the dog, stopping short of any wall
    void Push(PlayerMovement player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        Vector2 dir = rb.position - (Vector2)transform.position;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.down;

        float distance = pushDistance;
        int count = rb.Cast(dir, hits, pushDistance);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.isTrigger || hits[i].collider == GetComponent<Collider2D>()) continue;
            distance = Mathf.Min(distance, Mathf.Max(0f, hits[i].distance - 0.05f));
        }
        rb.position += dir * distance;
    }
}

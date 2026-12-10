using UnityEngine;

// An incident obstacle that shows up on the street ahead of the player (on the route to the tracked errand, else
// where the player walks), again every few seconds while its incident runs. One component, three kinds:
// - Along:  moves along the street toward the player and past (bicycle: fast, knocks back; school group, mikoshi:
//           slow and solid; lost tourist: Chase Player, holds the player with a question).
// - Parked: backs up toward the player for Reverse Tiles, stands for Stay Seconds, then drives off (truck), solid.
// - Zone:   stands on the street for Stay Seconds; the player is slowed inside the body's trigger (uchimizu).
// Everything appears and goes away outside the camera view, so nothing pops in or out on screen.
// Made by Otsukai > Town > Place Street Obstacles.
public class StreetObstacle : MonoBehaviour
{
    public enum Kind { Along, Parked, Zone }

    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "Bicycle";
    public Kind kind = Kind.Along;

    [Tooltip("Child shown while it is out (sprites, colliders, kinematic Rigidbody2D). Hidden otherwise.")]
    public Rigidbody2D body;
    [Tooltip("Sprites drawn facing right: flipped when it moves left.")]
    public SpriteRenderer[] faceRenderers;
    [Tooltip("Along / Zone: turn the body 90 degrees on a north-south street. Parked always lines up with the street.")]
    public bool turnOnVerticalStreet;

    [Header("When")]
    [Tooltip("Appears this many tiles ahead of the player.")]
    public float aheadTiles = 10f;
    [Tooltip("Seconds between two appearances while the incident runs.")]
    public float everySeconds = 15f;

    [Header("Along")]
    public float speed = 2f;
    [Tooltip("Tiles it moves before it goes away.")]
    public float travelTiles = 22f;
    [Tooltip("Walks straight at the player instead of along the street, until it touches them (lost tourist).")]
    public bool chasePlayer;

    [Header("Parked / Zone")]
    public float staySeconds = 10f;
    [Tooltip("Parked: tiles it backs up before it stops (the cab points away from the player).")]
    public float reverseTiles = 5f;
    public float reverseSpeed = 1.2f;
    [Tooltip("Parked: speed when it drives off after Stay Seconds.")]
    public float driveOffSpeed = 3f;
    [Tooltip("Zone: player speed factor while inside the body's trigger.")]
    [Range(0f, 1f)] public float slowFactor = 0.5f;

    [Header("Touching the player")]
    public float touchRadius = 0.9f;
    [Tooltip("Pushes the player this many tiles away on touch (0 = no push).")]
    public float knockbackTiles = 0f;
    [Tooltip("The player cannot move for this long after a touch (0 = no touch effect unless knocked back).")]
    public float holdSeconds = 0f;

    [Header("Texts (speech bubble)")]
    [GameText] public string[] appearLines;
    [GameText] public string[] touchLines;

    float wait, stayLeft, holdEndsAt, nextTouchAt, travelled;
    Vector2 dir, lastPlayerPos, moveDir;
    bool isOut, touched, bubblePending;
    PlayerMovement held;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];

    void OnDisable() => Hide();

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || body == null) return;
        Vector2 p = player.transform.position;
        if ((p - lastPlayerPos).sqrMagnitude > 0.0001f) moveDir = (p - lastPlayerPos).normalized;
        lastPlayerPos = p;

        if (!IncidentManager.IsActive(incidentId)) { if (isOut) Hide(); return; }

        if (held != null && Time.time >= holdEndsAt) { held.ClearSpeedFactor(this); held = null; }

        if (!isOut)
        {
            wait -= Time.deltaTime;
            if (wait <= 0f && TryAppear(p)) wait = everySeconds;
            return;
        }

        if (bubblePending && WanderNetwork.OnScreen(body.position, 0f))
        {
            bubblePending = false;
            SpeechBubble.Show(body.transform, appearLines);
        }

        if (kind == Kind.Zone)
        {
            stayLeft -= Time.deltaTime;
            if (stayLeft <= 0f && !WanderNetwork.OnScreen(body.position, 2f)) { Hide(); return; }
        }

        if (kind == Kind.Zone)
        {
            bool inside = false;
            foreach (Collider2D c in body.GetComponentsInChildren<Collider2D>())
                if (c.isTrigger && c.OverlapPoint(p)) inside = true;
            if (inside) player.SetSpeedFactor(this, slowFactor);
            else if (held != player) player.ClearSpeedFactor(this);
        }

        if ((knockbackTiles > 0f || holdSeconds > 0f) && Time.time >= nextTouchAt &&
            Vector2.Distance(p, body.position) <= touchRadius)
            Touch(player);
    }

    void FixedUpdate()
    {
        if (!isOut || Time.time < holdEndsAt) return;
        if (kind == Kind.Parked) { MoveTruck(); return; }
        if (kind != Kind.Along) return;
        PlayerMovement player = PlayerMovement.Current;
        if (chasePlayer && !touched && player != null)
        {
            Vector2 to = (Vector2)player.transform.position - body.position;
            if (to.sqrMagnitude > 0.01f) { dir = to.normalized; Face(); }
        }
        float step = speed * Time.fixedDeltaTime;
        body.MovePosition(body.position + dir * step);
        travelled += step;
        // gone once it has travelled far enough and is out of view (or far too long)
        if (travelled >= travelTiles && (!WanderNetwork.OnScreen(body.position, 2f) || travelled >= travelTiles + 40f)) Hide();
    }

    // Parked: reverse in, wait, drive off the way the cab points and vanish out of view
    void MoveTruck()
    {
        float dt = Time.fixedDeltaTime;
        if (travelled < reverseTiles)
        {
            body.MovePosition(body.position + dir * reverseSpeed * dt);
            travelled += reverseSpeed * dt;
        }
        else if (stayLeft > 0f) stayLeft -= dt;
        else
        {
            body.MovePosition(body.position - dir * driveOffSpeed * dt);
            if (!WanderNetwork.OnScreen(body.position, 3f)) Hide();
        }
    }

    bool TryAppear(Vector2 playerPos)
    {
        if (!WanderNetwork.PointAheadOfPlayer(aheadTiles, moveDir, out Vector2 at, out Vector2 walk, true)) return false;
        if (Vector2.Distance(at, playerPos) < 3f) return false;

        bool vertical = Mathf.Abs(walk.y) > Mathf.Abs(walk.x);
        Vector2 street = vertical ? Vector2.up : Vector2.right;
        // Along: come toward the player along the street
        dir = Vector2.Dot(street, playerPos - at) >= 0f ? street : -street;

        float angle = kind == Kind.Parked ? Vector2.SignedAngle(Vector2.up, -dir)   // cab ahead, backing up
                                          : turnOnVerticalStreet && vertical ? 90f : 0f;
        body.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        body.position = at;
        body.transform.position = at;
        body.gameObject.SetActive(true);
        Face();

        isOut = true;
        touched = false;
        travelled = 0f;
        stayLeft = staySeconds;
        bubblePending = appearLines != null && appearLines.Length > 0;   // said once it comes into view
        return true;
    }

    void Touch(PlayerMovement player)
    {
        touched = true;
        nextTouchAt = Time.time + holdSeconds + 2f;
        if (knockbackTiles > 0f) Push(player);
        if (holdSeconds > 0f)
        {
            held = player;
            holdEndsAt = Time.time + holdSeconds;
            player.SetSpeedFactor(this, 0f);
        }
        if (touchLines != null && touchLines.Length > 0)
            SpeechBubble.Show(body.transform, touchLines, holdSeconds > 0f ? holdSeconds / touchLines.Length : 2f);
        if (chasePlayer) dir = -dir;   // after the question it walks back the way it came
    }

    // Moves the player away from the obstacle, stopping short of any wall
    void Push(PlayerMovement player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) return;
        Vector2 away = rb.position - body.position;
        away = away.sqrMagnitude > 0.0001f ? away.normalized : Vector2.down;
        float distance = knockbackTiles;
        int count = rb.Cast(away, hits, knockbackTiles);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.isTrigger || hits[i].rigidbody == body) continue;
            distance = Mathf.Min(distance, Mathf.Max(0f, hits[i].distance - 0.05f));
        }
        rb.position += away * distance;
    }

    void Face()
    {
        if (faceRenderers == null) return;
        foreach (SpriteRenderer r in faceRenderers) if (r != null) r.flipX = dir.x < -0.01f;
    }

    void Hide()
    {
        isOut = false;
        if (body != null) body.gameObject.SetActive(false);
        PlayerMovement player = PlayerMovement.Current;
        if (player != null) player.ClearSpeedFactor(this);
        held = null;
        holdEndsAt = 0f;
    }
}

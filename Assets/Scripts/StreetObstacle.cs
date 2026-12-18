using System.Collections.Generic;
using UnityEngine;

// An incident obstacle that shows up on the street ahead of the player (on the route to the tracked errand, else
// where the player walks), again every few seconds while its incident runs. One component, three kinds:
// - Along:  follows the streets (wander network) toward the player and on past (bicycle: fast, knocks back; school
//           group, baseball team, tour group, mikoshi; lost tourist: Chase Player, holds the player with a question).
// - Parked: backs up along the street toward the player for Reverse Tiles, stands for Stay Seconds, then drives off
//           the way it came (truck), solid.
// - Zone:   stands on the street for Stay Seconds; the player is slowed inside the body's trigger (uchimizu).
// Everything appears and goes away outside the camera view, two obstacles never appear close together, and a moving
// one waits behind another for a moment instead of walking through it. Crowds don't wait: each member steps aside
// around whatever is in the way and comes back to its place after (a Leader, e.g. the tour guide, walks in front).
// Made by Otsukai > Town > Place Street Obstacles.
public class StreetObstacle : MonoBehaviour
{
    public enum Kind { Along, Parked, Zone }

    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "Bicycle";
    public Kind kind = Kind.Along;

    [Tooltip("Child shown while it is out (sprites, colliders, kinematic Rigidbody2D). Hidden otherwise.")]
    public Rigidbody2D body;
    Collider2D[] zoneColliders;
    [Tooltip("Sprites drawn facing right: flipped when it moves left.")]
    public SpriteRenderer[] faceRenderers;
    [Tooltip("Along / Zone: turn the body 90 degrees on a north-south street. Parked always lines up with the street.")]
    public bool turnOnVerticalStreet;

    [Header("When")]
    [Tooltip("Appears this many tiles ahead of the player.")]
    public float aheadTiles = 10f;
    [Tooltip("Seconds between two appearances while the incident runs.")]
    public float everySeconds = 15f;
    [Tooltip("Appears only on tonight's festival street (mikoshi); other obstacles keep out of it.")]
    public bool onFestivalStreet;

    [Header("Along")]
    public float speed = 2f;
    [Tooltip("Tiles ahead it checks for a ringing level crossing: it stops before stepping onto one.")]
    public float crossingLookAhead = 1.6f;
    [Tooltip("Same, while it walks straight at the player (chase).")]
    public float chaseCrossingLookAhead = 1.2f;
    [Tooltip("Tiles it moves before it goes away (once out of view).")]
    public float travelTiles = 22f;
    [Tooltip("Walks straight at the player instead of along the street, until it touches them (lost tourist).")]
    public bool chasePlayer;
    [Tooltip("Stops every this many seconds (0 = never), e.g. a tour group taking pictures.")]
    public float pauseEvery = 0f;
    public float pauseSeconds = 3f;

    [Header("Crowd")]
    [Tooltip("Each sprite is moved up to this many tiles from its place every time it appears (0 = neat rows).")]
    public float scatterTiles = 0f;
    [Tooltip("Sprites bob up and down this many tiles while walking (0 = no bob).")]
    public float bobHeight = 0f;
    [Tooltip("Optional: walks this far in front of the crowd, the way it goes (tour guide with a flag).")]
    public SpriteRenderer leader;
    public float leaderAhead = 1.6f;
    [Tooltip("Tiles per second a member moves when stepping aside or back to its place.")]
    public float dodgeSpeed = 3f;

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
    [Tooltip("The player answers in a bubble after each touch line with the same index (a short talk). " +
             "{0} = the direction word from the player toward Walk Off Toward Id.")]
    [GameText] public string[] playerReplyLines;
    [Tooltip("Direction words for {0}: north, south, east, west (in this order).")]
    [GameText] public string[] directionWords = { "north", "south", "east", "west" };
    [Tooltip("Chase Player: after the talk it walks along the streets toward this NavTarget id (lost tourist: Castle).")]
    public string walkOffTowardId = "Castle";
    [Tooltip("Shortest time a line of the talk stays up; the hold is made long enough for the whole talk.")]
    public float talkSecondsPerLine = 1.6f;

    [Tooltip("Parked (truck): stop backing up when a level crossing is this many tiles behind it.")]
    public float crossingKeepTiles = 4f;

    static readonly List<StreetObstacle> outNow = new List<StreetObstacle>();
    const float spawnSpacing = 6f, blockedGiveUpSeconds = 3f;

    float wait, stayLeft, holdEndsAt, nextTouchAt, travelled, pauseLeft, pausedUntil, blockedFor;
    Vector2 dir, lastPlayerPos, moveDir;
    bool isOut, touched, bubblePending, drivingOff, moving;
    PlayerMovement held;
    readonly RaycastHit2D[] hits = new RaycastHit2D[8];

    // street following: heading from point "from" to point "node", then the queue, then on at random
    readonly System.Random rnd = new System.Random();
    readonly List<int> queue = new List<int>(), visited = new List<int>();
    int from = -1, node = -1, prev = -1;

    // crowd look
    SpriteRenderer[] visuals;
    Vector3[] basePos, placedPos, curPos;
    float[] bobPhase;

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
            if (wait <= 0f) wait = TryAppear(p) ? everySeconds : WanderNetwork.RetrySeconds;   // no spot: try again soon, not every frame
            return;
        }

        if (bubblePending && WanderNetwork.OnScreen(body.position, 0f))
        {
            bubblePending = false;
            SpeechBubble.Show(body.transform, appearLines, 3f, null, true);
        }
        UpdateCrowd();

        if (kind == Kind.Zone)
        {
            stayLeft -= Time.deltaTime;
            if (stayLeft <= 0f && !WanderNetwork.OnScreen(body.position, 2f)) { Hide(); return; }
            bool inside = false;
            if (zoneColliders == null) zoneColliders = body.GetComponentsInChildren<Collider2D>();   // body never changes
            foreach (Collider2D c in zoneColliders)
                if (c.isTrigger && c.OverlapPoint(p)) inside = true;
            if (inside) player.SetSpeedFactor(this, slowFactor);
            else if (held != player) player.ClearSpeedFactor(this);
        }

        if ((knockbackTiles > 0f || holdSeconds > 0f) && Time.time >= nextTouchAt && !(chasePlayer && touched) &&
            Vector2.Distance(p, body.position) <= touchRadius)
            Touch(player);
    }

    void FixedUpdate()
    {
        moving = false;
        if (!isOut || Time.time < holdEndsAt) return;
        if (kind == Kind.Parked) { MoveTruck(); return; }
        if (kind != Kind.Along) return;

        if (pauseEvery > 0f && !LevelCrossing.OnAnyTrack(body.position))   // no photo stop on the rails
        {
            if (Time.time < pausedUntil) return;
            pauseLeft -= Time.fixedDeltaTime;
            if (pauseLeft <= 0f) { pauseLeft = pauseEvery; pausedUntil = Time.time + pauseSeconds; return; }
        }

        float step = speed * Time.fixedDeltaTime;
        PlayerMovement player = PlayerMovement.Current;
        if (chasePlayer && !touched && player != null)
        {
            Vector2 to = (Vector2)player.transform.position - body.position;
            if (to.sqrMagnitude > 0.01f) { dir = to.normalized; Face(); }
            if (LevelCrossing.WaitBefore(body.position, body.position + dir * chaseCrossingLookAhead)) return;   // not across a ringing crossing
            body.MovePosition(body.position + dir * step);
        }
        else if (!FollowStreets(step)) return;
        moving = true;
        travelled += step;
        // gone once it has travelled far enough and is out of view (or far too long)
        if (travelled >= travelTiles && (!WanderNetwork.OnScreen(body.position, 2f) || travelled >= travelTiles + 40f)) Hide();
    }

    // Parked: reverse in along the street, wait, drive off the way it came and vanish out of view
    void MoveTruck()
    {
        float dt = Time.fixedDeltaTime;
        // a truck never backs toward a level crossing: it parks where it is
        if (!drivingOff && travelled < reverseTiles)
            for (float d = 0.5f; d <= crossingKeepTiles; d += 0.5f)
                if (LevelCrossing.OnAnyTrack(body.position + dir * d)) { travelled = reverseTiles; break; }
        if (!drivingOff && travelled < reverseTiles)
        {
            if (FollowStreets(reverseSpeed * dt)) travelled += reverseSpeed * dt;
            TurnTo(-dir);   // backing up: the cab points away from where it goes
        }
        else if (!drivingOff && stayLeft > 0f) stayLeft -= dt;
        else
        {
            if (!drivingOff) { drivingOff = true; GoBack(); }
            FollowStreets(driveOffSpeed * dt);
            TurnTo(dir);
            if (!WanderNetwork.OnScreen(body.position, 3f)) Hide();
        }
    }

    void TurnTo(Vector2 facing)
    {
        if (facing.sqrMagnitude < 0.0001f) return;
        float target = Vector2.SignedAngle(Vector2.up, facing);
        body.MoveRotation(Mathf.MoveTowardsAngle(body.rotation, target, 360f * Time.fixedDeltaTime));
    }

    // One step along the street graph; false when it waited behind another obstacle
    bool FollowStreets(float step)
    {
        WanderNetwork net = WanderNetwork.Instance;
        if (LevelCrossing.WaitBefore(body.position, body.position + dir * crossingLookAhead)) return false;   // bell ringing ahead
        if (net == null || node < 0)
        {
            body.MovePosition(body.position + dir * step);
            return true;
        }
        Vector2 target = net.points[node];
        Vector2 to = target - body.position;
        if (to.sqrMagnitude > 0.0001f) dir = to.normalized;
        if (BlockedAhead()) return false;
        Face();
        if (kind == Kind.Along && turnOnVerticalStreet)
            body.MoveRotation(Mathf.Abs(dir.y) > Mathf.Abs(dir.x) ? 90f : 0f);
        Vector2 next = Vector2.MoveTowards(body.position, target, step);
        body.MovePosition(next);
        if ((next - target).sqrMagnitude < 0.0001f) Arrive(net);
        return true;
    }

    void Arrive(WanderNetwork net)
    {
        prev = from;
        from = node;
        visited.Add(from);
        if (queue.Count > 0) { node = queue[0]; queue.RemoveAt(0); }
        else node = WanderGraph.PickNext(net.Neighbours(from), prev, null, 0f, rnd);
    }

    // Starts the walk at the network point nearest "at", toward the point nearest "toward", then on at random
    void StartStreets(Vector2 at, Vector2 toward)
    {
        queue.Clear();
        visited.Clear();
        node = from = prev = -1;
        WanderNetwork net = WanderNetwork.Instance;
        if (net == null || net.Count == 0) return;
        from = net.Nearest(at);
        visited.Add(from);
        int goal = net.Nearest(toward);
        List<int> path = WanderGraph.PathTo(from, n => n == goal, i => net.Neighbours(i), net.Count);
        if (path != null) queue.AddRange(path);
        if (queue.Count > 0) { node = queue[0]; queue.RemoveAt(0); }
        else node = WanderGraph.PickNext(net.Neighbours(from), -1, null, 0f, rnd);
    }

    // Truck: drive back over the points it came along, then on at random
    void GoBack()
    {
        if (node < 0 || visited.Count == 0) return;
        queue.Clear();
        for (int i = visited.Count - 1; i >= 0; i--) queue.Add(visited[i]);
        prev = -1;
        from = node;
        node = queue[0];
        queue.RemoveAt(0);
        visited.Clear();
    }

    /// <summary>Barriers coming down: an obstacle still on the track (a group, a bike) is put on the nearer side,
    /// the way the player is.</summary>
    public static void ClearTrack(Bounds track, float margin)
    {
        foreach (StreetObstacle o in outNow)
        {
            if (o.body == null || o.kind == Kind.Zone) continue;
            Vector2 p = o.body.position;
            if (!track.Contains(new Vector3(p.x, p.y, track.center.z))) continue;
            float half = 0f;
            foreach (Collider2D c in o.body.GetComponentsInChildren<Collider2D>()) half = Mathf.Max(half, c.bounds.extents.y);
            p.y = p.y >= track.center.y ? track.max.y + margin + half : track.min.y - margin - half;
            o.body.position = p;
        }
    }

    // Another moving or parked obstacle right in front: wait, but not forever (two facing each other pass through)
    bool BlockedAhead()
    {
        if (IsCrowd) return false;   // crowd members step aside instead (UpdateCrowd)
        bool blocked = false;
        Vector2 front = body.position + dir * 1.6f;
        foreach (StreetObstacle o in outNow)
        {
            if (o == this || o.kind == Kind.Zone || o.body == null) continue;
            foreach (Collider2D c in o.body.GetComponentsInChildren<Collider2D>())
                if (c.OverlapPoint(front)) blocked = true;
        }
        blockedFor = blocked ? blockedFor + Time.fixedDeltaTime : 0f;
        return blocked && blockedFor < blockedGiveUpSeconds;
    }

    bool TryAppear(Vector2 playerPos)
    {
        if (!WanderNetwork.PointAheadOfPlayer(aheadTiles, moveDir, out Vector2 at, out Vector2 walk, true, onFestivalStreet)) return false;
        if (Vector2.Distance(at, playerPos) < 3f) return false;
        foreach (StreetObstacle o in outNow)
            if (o != this && o.body != null && Vector2.Distance(o.body.position, at) < spawnSpacing) return false;

        bool vertical = Mathf.Abs(walk.y) > Mathf.Abs(walk.x);
        Vector2 street = vertical ? Vector2.up : Vector2.right;
        dir = Vector2.Dot(street, playerPos - at) >= 0f ? street : -street;
        StartStreets(at, playerPos);
        WanderNetwork net = WanderNetwork.Instance;
        if (node >= 0 && (net.points[node] - at).sqrMagnitude > 0.0001f) dir = (net.points[node] - at).normalized;

        float angle = kind == Kind.Parked ? Vector2.SignedAngle(Vector2.up, -dir)   // cab ahead, backing up
                                          : turnOnVerticalStreet && vertical ? 90f : 0f;
        body.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        body.rotation = angle;
        body.position = at;
        body.transform.position = at;
        body.gameObject.SetActive(true);
        Face();
        Scatter();

        isOut = true;
        if (!outNow.Contains(this)) outNow.Add(this);
        touched = drivingOff = false;
        travelled = blockedFor = 0f;
        pauseLeft = pauseEvery;
        pausedUntil = 0f;
        stayLeft = staySeconds;
        bubblePending = appearLines != null && appearLines.Length > 0;   // said once it comes into view
        return true;
    }

    // Crowd: every sprite gets a new random place near its spot; drawing order follows the feet (lower = in front)
    void Scatter()
    {
        if (visuals == null)
        {
            visuals = body.GetComponentsInChildren<SpriteRenderer>(true);
            basePos = new Vector3[visuals.Length];
            placedPos = new Vector3[visuals.Length];
            curPos = new Vector3[visuals.Length];
            bobPhase = new float[visuals.Length];
            for (int i = 0; i < visuals.Length; i++) basePos[i] = visuals[i].transform.localPosition;
        }
        for (int i = 0; i < visuals.Length; i++)
        {
            Vector3 pos = basePos[i];
            if (scatterTiles > 0f && visuals[i] != leader)
                pos += new Vector3(Random.Range(-scatterTiles, scatterTiles), Random.Range(-scatterTiles, scatterTiles) * 0.6f, 0f);
            placedPos[i] = curPos[i] = pos;
            visuals[i].transform.localPosition = pos;
            bobPhase[i] = Random.value * Mathf.PI * 2f;
        }
    }

    bool IsCrowd => scatterTiles > 0f || leader != null;

    // Leader in front, members step aside around other obstacles and come back, bob, and draw by their feet
    void UpdateCrowd()
    {
        if (visuals == null || (!IsCrowd && bobHeight <= 0f)) return;
        for (int i = 0; i < visuals.Length; i++)
        {
            Vector3 home = visuals[i] == leader ? (Vector3)(dir * leaderAhead) + new Vector3(0f, basePos[i].y, 0f) : placedPos[i];
            Vector3 target = IsCrowd ? home + (Vector3)Dodge(body.transform.TransformPoint(home)) : home;
            curPos[i] = Vector3.MoveTowards(curPos[i], target, dodgeSpeed * Time.deltaTime);
            float lift = moving && bobHeight > 0f ? Mathf.Abs(Mathf.Sin(Time.time * speed * 4f + bobPhase[i])) * bobHeight : 0f;
            visuals[i].transform.localPosition = curPos[i] + new Vector3(0f, lift, 0f);
            if (IsCrowd)
            {
                float feet = curPos[i].y - (visuals[i].sprite != null ? visuals[i].sprite.bounds.size.y / 2f : 0f);
                visuals[i].sortingOrder = Mathf.RoundToInt(-feet * 10f);
            }
        }
    }

    // How far a member standing at world point p (its sprite centre) must step sideways to clear any other obstacle at
    // its feet or just ahead of them: to the nearer side of the blocker's box, plus a little room
    Vector2 Dodge(Vector2 p)
    {
        Vector2 feet = p + Vector2.down * 0.9f, ahead = feet + dir * 0.8f;
        bool sideIsX = Mathf.Abs(dir.y) > Mathf.Abs(dir.x);
        foreach (StreetObstacle o in outNow)
        {
            if (o == this || o.kind == Kind.Zone || o.body == null) continue;
            foreach (Collider2D c in o.body.GetComponentsInChildren<Collider2D>())
            {
                if (!c.OverlapPoint(feet) && !c.OverlapPoint(ahead)) continue;
                Bounds b = c.bounds;
                if (sideIsX) return new Vector2((feet.x >= b.center.x ? b.max.x + 0.4f : b.min.x - 0.4f) - feet.x, 0f);
                return new Vector2(0f, (feet.y >= b.center.y ? b.max.y + 0.4f : b.min.y - 0.4f) - feet.y);
            }
        }
        return Vector2.zero;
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
        int replies = playerReplyLines != null ? Mathf.Min(playerReplyLines.Length, touchLines?.Length ?? 0) : 0;
        if (replies > 0)
        {
            float per = Mathf.Max(talkSecondsPerLine, holdSeconds / (touchLines.Length + replies));
            if (holdSeconds > 0f) holdEndsAt = Time.time + per * (touchLines.Length + replies);   // stand still for the whole talk
            Talk(0, per, player.transform);
        }
        else if (touchLines != null && touchLines.Length > 0)
            SpeechBubble.Show(body.transform, touchLines, holdSeconds > 0f ? holdSeconds / touchLines.Length : 2f);
        if (chasePlayer)   // after the talk it walks off along the streets, the way the player pointed
        {
            NavTarget goal = string.IsNullOrEmpty(walkOffTowardId) ? null : NavTarget.Find(walkOffTowardId);
            StartStreets(body.position, goal != null ? (Vector2)goal.transform.position : body.position - dir * 20f);
        }
    }

    // Obstacle line i, then the player's reply i (if any), then line i + 1 ...
    void Talk(int i, float per, Transform playerTransform)
    {
        if (i >= touchLines.Length || body == null) return;
        SpeechBubble.Show(body.transform, new[] { touchLines[i] }, per, () =>
        {
            if (playerReplyLines != null && i < playerReplyLines.Length && playerTransform != null)
                SpeechBubble.Show(playerTransform, new[] { Loc.F(playerReplyLines[i], Loc.T(DirectionWord(playerTransform.position))) },
                                  per, () => Talk(i + 1, per, playerTransform));
            else Talk(i + 1, per, playerTransform);
        });
    }

    // Main compass direction from p toward Walk Off Toward Id ("" when there is no such target)
    string DirectionWord(Vector2 p)
    {
        NavTarget goal = string.IsNullOrEmpty(walkOffTowardId) ? null : NavTarget.Find(walkOffTowardId);
        if (goal == null || directionWords == null || directionWords.Length < 4) return "";
        Vector2 to = (Vector2)goal.transform.position - p;
        if (Mathf.Abs(to.y) >= Mathf.Abs(to.x)) return to.y >= 0f ? directionWords[0] : directionWords[1];
        return to.x >= 0f ? directionWords[2] : directionWords[3];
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
        outNow.Remove(this);
        if (body != null) body.gameObject.SetActive(false);
        PlayerMovement player = PlayerMovement.Current;
        if (player != null) player.ClearSpeedFactor(this);
        held = null;
        holdEndsAt = 0f;
    }
}

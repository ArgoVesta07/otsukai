using UnityEngine;

// Incident "PipeCarrier": while it is active, two road workers carry a long pipe across the street just ahead of the
// player (on the route to the tracked errand, else where the player is walking), then go away. The pipe is solid while
// it crosses, so the player has to wait or go around. Made by Otsukai > Town > Place Pipe Carrier.
public class PipeCarrier : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "PipeCarrier";

    [Tooltip("Child with the two workers, the pipe and a solid collider. Hidden between crossings.")]
    public Rigidbody2D carrier;
    public Transform frontWorker;
    public Transform backWorker;
    public Transform pipe;
    public BoxCollider2D pipeCollider;

    [Header("Crossing")]
    public float pipeLength = 3f;
    public float speed = 1.6f;
    [Tooltip("How far from the street centre they start and stop (tiles).")]
    public float sideDistance = 4f;
    [Tooltip("Where they cross: this many tiles ahead of the player, along the route (random in the range).")]
    public Vector2 aheadTiles = new Vector2(5f, 9f);
    [Tooltip("Seconds between two crossings.")]
    public float everySeconds = 10f;
    [Tooltip("Pipe height above the feet (on the shoulders).")]
    public float shoulderHeight = 1.3f;

    float wait;
    Vector2 from, to, lastPlayerPos, moveDir;
    bool crossing;

    void OnDisable() => Hide();

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || carrier == null) return;

        Vector2 p = player.transform.position;
        if ((p - lastPlayerPos).sqrMagnitude > 0.0001f) moveDir = (p - lastPlayerPos).normalized;
        lastPlayerPos = p;

        if (!IncidentManager.IsActive(incidentId)) { if (crossing) Hide(); return; }
        if (crossing) return;
        wait -= Time.deltaTime;
        if (wait <= 0f && TryStart(p)) wait = everySeconds;
    }

    void FixedUpdate()
    {
        if (!crossing) return;
        Vector2 next = Vector2.MoveTowards(carrier.position, to, speed * Time.fixedDeltaTime);
        carrier.MovePosition(next);
        if ((next - to).sqrMagnitude < 0.0001f) Hide();
    }

    bool TryStart(Vector2 playerPos)
    {
        if (RoomArea.At(playerPos) != null) return false;

        var route = WanderNetwork.RouteAheadOfPlayer();
        float ahead = Random.Range(aheadTiles.x, aheadTiles.y);
        Vector2 at, walk;
        if (route != null) at = WanderGraph.PointAlong(route, ahead, out walk);
        else if (moveDir != Vector2.zero) { walk = moveDir; at = playerPos + moveDir * ahead; }
        else return false;

        WanderNetwork net = WanderNetwork.Instance;
        if (net != null && net.Count > 0) at = net.points[net.Nearest(at)];   // the centre of the street
        if (Vector2.Distance(at, playerPos) < 3f) return false;               // never right on top of the player

        // Cross the street: perpendicular to the walking direction, snapped to the grid
        Vector2 across = Mathf.Abs(walk.x) >= Mathf.Abs(walk.y) ? Vector2.up : Vector2.right;
        if (Random.value < 0.5f) across = -across;
        from = at - across * sideDistance;
        to = at + across * sideDistance;
        Arrange(across);

        carrier.position = from;
        carrier.transform.position = from;
        carrier.gameObject.SetActive(true);
        crossing = true;
        return true;
    }

    // Workers at both ends of the pipe, the pipe along the walking direction on their shoulders
    void Arrange(Vector2 across)
    {
        Vector2 half = across * (pipeLength / 2f);
        if (frontWorker != null) frontWorker.localPosition = half;
        if (backWorker != null) backWorker.localPosition = -half;
        if (pipe != null)
        {
            pipe.localPosition = new Vector3(0f, shoulderHeight, 0f);
            pipe.localRotation = Quaternion.Euler(0f, 0f, across.x != 0f ? 0f : 90f);
        }
        if (pipeCollider != null)
        {
            pipeCollider.offset = new Vector2(0f, 0.4f);
            pipeCollider.size = across.x != 0f ? new Vector2(pipeLength + 1f, 0.8f) : new Vector2(0.8f, pipeLength + 1f);
        }
    }

    void Hide()
    {
        crossing = false;
        if (carrier != null) carrier.gameObject.SetActive(false);
    }
}

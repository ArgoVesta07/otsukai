using UnityEngine;

// Walks after the player while a running errand has this as its companion (ErrandData > Companion Id):
// the little sister going to school, a parent to the hospital, the dog on a walk.
// Put it on the NPC (or any sprite). It walks the player's own path (FollowTrail), so it goes around walls the
// player went around. When the player is moved by a door, it comes along to the same spot (hidden by the fade).
// When the errand ends it stays where it is. Two companions at once (sister + dog) walk in a line: the second one
// follows the first instead of the player, so they don't stand on the same spot.
public class Follower : MonoBehaviour
{
    // Companions following right now, in the order they started: each one walks behind the one before it.
    static readonly System.Collections.Generic.List<Follower> line = new System.Collections.Generic.List<Follower>();

    [Tooltip("Companion id errands use (e.g. \"Sibling\", \"Pet\"). Empty = the Target Id of the NPC on this object, " +
             "so family members work with Companion Id = \"Giver\".")]
    public string followerId;

    public float speed = 5f;

    [Tooltip("Stays this far behind the player, or behind the companion in front of it (tiles).")]
    public float keepDistance = 1.2f;

    [Tooltip("Tiles ahead it checks for a ringing level crossing: it stops before stepping onto one.")]
    public float crossingLookAhead = 0.7f;

    [Tooltip("Farther than this = jump next to the player (e.g. the trail was lost).")]
    public float catchUpDistance = 15f;

    [Tooltip("The player moving more than this in one frame counts as a door / teleport: the follower comes along.")]
    public float teleportDistance = 3f;

    [Tooltip("Distance between remembered points of the player's path (tiles).")]
    public float trailSpacing = 0.25f;

    [Tooltip("Most points remembered; older ones are forgotten.")]
    public int trailMaxPoints = 200;

    Transform player;
    NPC npc;
    FollowTrail trail;
    Vector2 lastPlayerPos;
    bool wasFollowing;

    string Id => !string.IsNullOrEmpty(followerId) ? followerId : npc != null ? npc.targetId : null;

    // True while a running errand has this as its companion
    public bool IsFollowing
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            return quest != null && quest.IsCompanion(Id);
        }
    }

    void Awake()
    {
        npc = GetComponent<NPC>();
        trail = new FollowTrail(trailSpacing, trailMaxPoints);
    }

    void Update()
    {
        bool following = IsFollowing;
        if (!following)
        {
            if (wasFollowing) trail.Clear();
            wasFollowing = false;
            line.Remove(this);
            return;
        }
        if (!line.Contains(this)) line.Add(this);

        if (player == null)
        {
            GameObject p = PlayerMovement.FindPlayer();
            if (p == null) return;
            player = p.transform;
        }

        Vector2 playerPos = player.position;
        Vector2 pos = transform.position;
        int place = line.IndexOf(this);
        Vector2 leaderPos = place > 0 ? (Vector2)line[place - 1].transform.position : playerPos;

        // Just started following: the trail begins here. A door moved the player: come along to the same spot.
        bool teleported = wasFollowing && (playerPos - lastPlayerPos).sqrMagnitude > teleportDistance * teleportDistance;
        if (!wasFollowing || teleported) trail.Clear();
        if (teleported || (leaderPos - pos).sqrMagnitude > catchUpDistance * catchUpDistance)
        {
            pos = teleported ? playerPos : leaderPos;   // through a door: next to the player, whoever leads
            MoveTo(pos);
            trail.Clear();
        }
        wasFollowing = true;
        lastPlayerPos = playerPos;
        if (teleported) return;   // the companion in front may not have come through the door yet this frame

        trail.Record(leaderPos);
        if ((leaderPos - pos).sqrMagnitude <= keepDistance * keepDistance) return;

        // Walk the leader's path; without one (yet), straight at them
        Vector2 target = trail.Next(pos, 0.05f, out Vector2 next) ? next : leaderPos;
        Vector2 way = target - pos;
        if (way.sqrMagnitude > 0.0001f && LevelCrossing.WaitBefore(pos, pos + way.normalized * crossingLookAhead)) return;   // wait for the train
        MoveTo(Vector2.MoveTowards(pos, target, speed * Time.deltaTime));
    }

    void OnDisable() => line.Remove(this);

    void MoveTo(Vector2 p)
    {
        transform.position = new Vector3(p.x, p.y, transform.position.z);
    }
}

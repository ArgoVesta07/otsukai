using UnityEngine;

// A level crossing (踏切) where a street runs over the railway. Made by Otsukai > Town > Place Level Crossings.
// TrainSchedule tells it when to warn (lights flash), close (barriers turn solid) and open.
// The object's BoxCollider2D (trigger) covers the track tiles of the crossing: a player standing there when the
// barriers come down is moved to the nearer side, so nobody gets stuck between the barriers.
// Followers walk the player's path, so they wait behind the player on their own.
[RequireComponent(typeof(BoxCollider2D))]
public class LevelCrossing : MonoBehaviour
{
    [Tooltip("Barrier objects: shown and solid while closed. Their colliders must not be triggers.")]
    public GameObject[] barriers;

    [Tooltip("Warning lights: blink while warning and closed.")]
    public SpriteRenderer[] lights;

    public float blinkSeconds = 0.4f;

    [Tooltip("Optional bell, played (looping) while warning and closed.")]
    public AudioSource bell;

    [Tooltip("How far past the track edge a player on the track is put when the barriers close (tiles).")]
    public float pushMargin = 0.7f;

    BoxCollider2D area;
    TrainSchedule.CrossingState state;

    // True while the barriers are down (bikes and other walkers check this)
    public bool IsClosed => state == TrainSchedule.CrossingState.Closed;

    void Awake()
    {
        area = GetComponent<BoxCollider2D>();
        area.isTrigger = true;
    }

    void OnEnable()
    {
        TrainSchedule.Register(this);
        SetState(TrainSchedule.State);
    }

    void OnDisable()
    {
        TrainSchedule.Unregister(this);
        SetState(TrainSchedule.CrossingState.Open);
    }

    public void SetState(TrainSchedule.CrossingState newState)
    {
        state = newState;
        bool closed = newState == TrainSchedule.CrossingState.Closed;
        if (closed) MovePlayerOffTrack();

        if (barriers != null)
            foreach (GameObject b in barriers)
                if (b != null) b.SetActive(closed);

        bool ringing = newState != TrainSchedule.CrossingState.Open;
        if (bell != null)
        {
            if (ringing && !bell.isPlaying) bell.Play();
            else if (!ringing) bell.Stop();
        }
        if (!ringing) SetLights(false, false);
    }

    void Update()
    {
        if (state == TrainSchedule.CrossingState.Open) return;
        bool even = Mathf.FloorToInt(Time.time / blinkSeconds) % 2 == 0;
        SetLights(even, !even);
    }

    // Lights alternate left / right like a real crossing (even index = left)
    void SetLights(bool left, bool right)
    {
        if (lights == null) return;
        for (int i = 0; i < lights.Length; i++)
            if (lights[i] != null) lights[i].enabled = i % 2 == 0 ? left : right;
    }

    void MovePlayerOffTrack()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || area == null) return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Vector2 pos = rb != null ? rb.position : (Vector2)player.transform.position;
        Bounds b = area.bounds;
        if (!b.Contains(new Vector3(pos.x, pos.y, b.center.z))) return;

        pos.y = pos.y >= b.center.y ? b.max.y + pushMargin : b.min.y - pushMargin;
        if (rb != null) rb.position = pos;
        else player.transform.position = pos;
    }
}

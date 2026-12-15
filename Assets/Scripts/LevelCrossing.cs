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

    [Tooltip("Optional bell, played (looping) while warning and closed. Empty = a made-up \"kan kan\" bell is added.")]
    public AudioSource bell;
    [Tooltip("Bell loudness right next to the crossing; it fades out with distance to the player.")]
    [Range(0f, 1f)] public float bellVolume = 0.4f;
    [Tooltip("Tiles from the player where the bell can no longer be heard.")]
    public float bellHearTiles = 14f;
    [Tooltip("Pitch of the made-up bell (Hz).")]
    public float bellHz = 880f;

    static AudioClip madeBell;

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
        if (bell == null)
        {
            bell = gameObject.AddComponent<AudioSource>();
            bell.clip = MadeBell(bellHz);
            bell.loop = true;
            bell.playOnAwake = false;
            bell.spatialBlend = 0f;   // 2D; the volume follows the distance to the player in Update
            bell.volume = 0f;         // not full volume for the first frame of a ring
        }
    }

    // "Kan ... kan ...": two decaying dings per 0.8 s loop, made once in code (no audio file yet)
    static AudioClip MadeBell(float hz)
    {
        if (madeBell != null) return madeBell;
        const int rate = 44100;
        float[] data = new float[Mathf.RoundToInt(rate * 0.8f)];
        for (int i = 0; i < data.Length; i++)
        {
            float t = (i % (data.Length / 2)) / (float)rate;   // a ding at 0 s and at 0.4 s
            data[i] = Mathf.Exp(-t * 9f) * (Mathf.Sin(2f * Mathf.PI * hz * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * hz * 2.76f * t)) * 0.5f;
        }
        madeBell = AudioClip.Create("CrossingBell", data.Length, 1, rate, false);
        madeBell.SetData(data, 0);
        return madeBell;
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
        PlayerMovement player = PlayerMovement.Current;
        if (bell != null && player != null)
            bell.volume = bellVolume * Mathf.Clamp01(1f - Vector2.Distance(player.transform.position, transform.position) / bellHearTiles);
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

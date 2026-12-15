using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// One per scene (Otsukai > Town > Place Level Crossings makes it). Every Train Every Minutes of game time
// (WorldClock) a train comes: all LevelCrossings warn (lights), then close (barriers solid) while the train
// slides along the railway, then open again. Runs in every clock mode (Free, Classic, Challenge); no clock = no trains.
public class TrainSchedule : MonoBehaviour
{
    public enum CrossingState { Open, Warning, Closed }

    // Crossings in the scene, registered by LevelCrossing.OnEnable / OnDisable
    static readonly List<LevelCrossing> crossings = new List<LevelCrossing>();
    public static void Register(LevelCrossing c) { if (!crossings.Contains(c)) crossings.Add(c); }
    public static void Unregister(LevelCrossing c) => crossings.Remove(c);

    [Tooltip("A train comes every this many in-game minutes (on the clock: 6:00, 7:00 ... at 60).")]
    public float trainEveryMinutes = 60f;

    [Tooltip("Bell + flashing lights before the barriers come down (real seconds).")]
    public float warningSeconds = 3f;

    [Tooltip("Barriers down; the train passes in this time (real seconds).")]
    public float closedSeconds = 8f;

    [Tooltip("While this incident runs, trains are late and slow: the barriers stay down Delay Factor times as long.")]
    public string delayIncidentId = "TrainDelay";
    public float delayFactor = 3f;

    [Header("Train")]
    [Tooltip("The train sprite object; hidden while no train is passing. Optional.")]
    public Transform train;
    [Tooltip("Where the train starts and ends (world x), at the train's own y.")]
    public float trainStartX = -60f;
    public float trainEndX = 60f;

    public static CrossingState State { get; private set; }

    int lastSlot = -1;
    Coroutine running;

    void OnEnable()
    {
        SetState(CrossingState.Open);
        if (train != null) train.gameObject.SetActive(false);
    }

    void OnDisable()
    {
        running = null;
        SetState(CrossingState.Open);
        if (train != null) train.gameObject.SetActive(false);
    }

    void Update()
    {
        WorldClock clock = WorldClock.Instance;
        if (!WorldClock.IsActive || clock == null) { lastSlot = -1; return; }

        if (TrainDue(ref lastSlot, clock.Clock, trainEveryMinutes) && running == null)
            running = StartCoroutine(Pass());
    }

    // Pure: true when the clock entered a new train slot since lastSlot. The first call (lastSlot -1) and a clock
    // that went back (new day) only remember the slot, so loading a game or waking up doesn't start a train.
    public static bool TrainDue(ref int lastSlot, float clockMinutes, float everyMinutes)
    {
        if (everyMinutes <= 0f) return false;
        int slot = Mathf.FloorToInt(clockMinutes / everyMinutes);
        bool due = lastSlot >= 0 && slot > lastSlot;
        lastSlot = slot;
        return due;
    }

    IEnumerator Pass()
    {
        SetState(CrossingState.Warning);
        yield return new WaitForSeconds(warningSeconds);

        SetState(CrossingState.Closed);
        if (train != null) train.gameObject.SetActive(true);
        float closed = closedSeconds * (IncidentManager.IsActive(delayIncidentId) ? delayFactor : 1f);
        for (float t = 0f; t < closed; t += Time.deltaTime)
        {
            if (train != null)
            {
                Vector3 p = train.position;
                p.x = Mathf.Lerp(trainStartX, trainEndX, t / closed);
                train.position = p;
            }
            yield return null;
        }
        if (train != null) train.gameObject.SetActive(false);

        SetState(CrossingState.Open);
        running = null;
    }

    static void SetState(CrossingState state)
    {
        State = state;
        for (int i = crossings.Count - 1; i >= 0; i--)
            if (crossings[i] != null) crossings[i].SetState(state);
    }

    // DebugPanel / testing: a train now
    public void DebugTrainNow()
    {
        if (running == null) running = StartCoroutine(Pass());
    }
}

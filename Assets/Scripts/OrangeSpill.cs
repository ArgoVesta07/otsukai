using System.Collections.Generic;
using UnityEngine;

// Incident "OrangeSpill": once per start, a shopper with a bag of oranges walks toward the player on the street
// ahead (route to the tracked errand, else where the player walks). Close to the player the bag tears and the
// oranges roll away (Classic: fewer, Challenge / free: more). Walking into an orange picks it up; walking back to the
// shopper hands them over (thanks, Challenge bonus per orange). Ignoring them costs nothing but time.
// Made by Otsukai > Town > Place Orange Spill.
public class OrangeSpill : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "OrangeSpill";

    [Tooltip("The shopper (hidden until the spill starts).")]
    public Transform shopper;
    [Tooltip("Hidden template copied for every orange (Rigidbody2D, solid + trigger circle, OrangePickup).")]
    public OrangePickup orangeTemplate;

    [Header("Numbers")]
    public int orangesClassic = 3;
    public int orangesChallenge = 5;
    [Tooltip("The shopper appears this many tiles ahead of the player.")]
    public float aheadTiles = 9f;
    public float walkSpeed = 1.5f;
    [Tooltip("The bag tears when the shopper is this close to the player.")]
    public float dropDistance = 2.5f;
    public Vector2 rollSpeed = new Vector2(3f, 5f);
    [Tooltip("Walk this close to the shopper to hand the oranges over.")]
    public float handOverDistance = 1.5f;
    public int challengeBonusPerOrange = 20;

    [Header("Texts")]
    [GameText] public string[] spillLines = { "Oh no! My oranges!" };
    [GameText] public string pickedFormat = "Orange {0}/{1}";
    [GameText] public string[] thanksLines = { "Thank you so much!" };

    enum State { Waiting, Walking, Spilled, Done }
    State state;
    readonly List<OrangePickup> rolling = new List<OrangePickup>();
    int total, carried, returned;
    Vector2 lastPlayerPos, moveDir;

    void OnDisable() => ResetAll();

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || shopper == null) return;
        Vector2 p = player.transform.position;
        if ((p - lastPlayerPos).sqrMagnitude > 0.0001f) moveDir = (p - lastPlayerPos).normalized;
        lastPlayerPos = p;

        if (!IncidentManager.IsActive(incidentId)) { if (state != State.Waiting) ResetAll(); return; }

        switch (state)
        {
            case State.Waiting:
                if (WanderNetwork.PointAheadOfPlayer(aheadTiles, moveDir, out Vector2 at, out _) && Vector2.Distance(at, p) > dropDistance + 2f)
                {
                    shopper.position = at;
                    shopper.gameObject.SetActive(true);
                    state = State.Walking;
                }
                break;
            case State.Walking:
                shopper.position = Vector2.MoveTowards(shopper.position, p, walkSpeed * Time.deltaTime);
                if (Vector2.Distance(shopper.position, p) <= dropDistance) Spill(p);
                break;
            case State.Spilled:
                if (carried > 0 && Vector2.Distance(shopper.position, p) <= handOverDistance) HandOver();
                break;
        }
    }

    void Spill(Vector2 playerPos)
    {
        state = State.Spilled;
        total = ChallengeManager.IsActive || !ClassicManager.IsActive ? orangesChallenge : orangesClassic;
        Vector2 away = ((Vector2)shopper.position - playerPos).normalized;
        for (int i = 0; i < total; i++)
        {
            OrangePickup o = Instantiate(orangeTemplate, shopper.position, Quaternion.identity, transform);
            o.spill = this;
            o.gameObject.SetActive(true);
            Vector2 dir = (Quaternion.Euler(0f, 0f, Random.Range(-100f, 100f)) * (Vector3)(away == Vector2.zero ? Vector2.up : away));
            Rigidbody2D rb = o.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = dir.normalized * Random.Range(rollSpeed.x, rollSpeed.y);
            rolling.Add(o);
        }
        SpeechBubble.Show(shopper, spillLines);
    }

    public void Collect(OrangePickup orange)
    {
        if (!rolling.Remove(orange)) return;
        Destroy(orange.gameObject);
        carried++;
        Toast.Show(Loc.F(pickedFormat, returned + carried, total));
    }

    void HandOver()
    {
        returned += carried;
        if (ChallengeManager.IsActive) ChallengeManager.Instance.AddBonus(carried * challengeBonusPerOrange);
        carried = 0;
        bool all = returned >= total;
        SpeechBubble.Show(shopper, thanksLines, 2.5f, all ? (System.Action)Leave : null);
        if (all) state = State.Done;
    }

    void Leave()
    {
        if (shopper != null) shopper.gameObject.SetActive(false);
    }

    void ResetAll()
    {
        foreach (OrangePickup o in rolling) if (o != null) Destroy(o.gameObject);
        rolling.Clear();
        total = carried = returned = 0;
        state = State.Waiting;
        Leave();
    }
}

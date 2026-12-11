using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Incident "OrangeSpill": once per start, a shopper with a bag of oranges walks toward the player on the street
// ahead (route to the tracked errand, else where the player walks). Close to the player the bag tears and the
// oranges roll away (Classic: fewer, Challenge / free: more). E picks an orange up (one at a time), E at the shopper
// hands the carried ones over (thanks, Challenge bonus per orange). Ignoring them costs nothing but time.
// Made by Otsukai > Town > Place Orange Spill.
public class OrangeSpill : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "OrangeSpill";

    [Tooltip("The shopper (hidden until the spill starts).")]
    public Transform shopper;
    [Tooltip("Hidden template copied for every orange (Rigidbody2D, solid circle, Pickup).")]
    public Pickup orangeTemplate;

    [Header("Numbers")]
    public int orangesClassic = 3;
    public int orangesChallenge = 5;
    [Tooltip("The shopper appears this many tiles ahead of the player.")]
    public float aheadTiles = 9f;
    public float walkSpeed = 1.5f;
    [Tooltip("The bag tears when the shopper is this close to the player.")]
    public float dropDistance = 2.5f;
    [Tooltip("Start speed of each orange (random in the range). Distance rolled is about speed / Roll Damping tiles.")]
    public Vector2 rollSpeed = new Vector2(5f, 9f);
    [Tooltip("Rolling friction: lower = rolls farther.")]
    public float rollDamping = 0.8f;
    [Tooltip("0 = stops at walls, 1 = bounces back at full speed.")]
    [Range(0f, 1f)] public float bounciness = 0.5f;
    [Tooltip("Most oranges roll along the street away from the player; this share rolls the other way.")]
    [Range(0f, 1f)] public float towardPlayerShare = 0.25f;
    [Tooltip("Spread around the street direction (degrees, each side).")]
    public float spreadDegrees = 30f;
    [Tooltip("Seconds between two oranges falling out of the bag.")]
    public float releaseInterval = 0.15f;
    [Tooltip("Spin (degrees per second) per unit of speed, so the leaf turns as it rolls.")]
    public float spinPerSpeed = 120f;
    [Tooltip("E hands the oranges over within this distance of the shopper.")]
    public float handOverDistance = 1.5f;
    public int challengeBonusPerOrange = 20;

    [Header("Texts")]
    [GameText] public string[] spillLines = { "Oh no! My oranges!" };
    [GameText] public string pickedFormat = "Orange {0}/{1}";
    [GameText] public string[] thanksLines = { "Thank you so much!" };
    [GameText] public string giveText = "[E] Give the oranges";

    enum State { Waiting, Walking, Spilled, Leaving, Done }
    State state;
    float nextTry;   // Waiting: next look for a spot ahead of the player
    readonly List<Pickup> rolling = new List<Pickup>();
    bool promptShown;
    int total, carried, returned;
    Vector2 lastPlayerPos, moveDir, walkDir;
    PhysicsMaterial2D bounce;

    void OnDisable() => ResetAll(true);

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        if (player == null || shopper == null) return;
        Vector2 p = player.transform.position;
        if ((p - lastPlayerPos).sqrMagnitude > 0.0001f) moveDir = (p - lastPlayerPos).normalized;
        lastPlayerPos = p;

        if (state == State.Leaving) { WalkAway(p); return; }
        if (!IncidentManager.IsActive(incidentId)) { if (state != State.Waiting) ResetAll(false); return; }

        switch (state)
        {
            case State.Waiting:
                if (Time.time < nextTry) break;
                nextTry = Time.time + WanderNetwork.RetrySeconds;
                if (WanderNetwork.PointAheadOfPlayer(aheadTiles, moveDir, out Vector2 at, out Vector2 walk, true) && Vector2.Distance(at, p) > dropDistance + 2f)
                {
                    walkDir = walk;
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
                bool canGive = carried > 0 && !InteractionState.IsInteracting &&
                               Vector2.Distance(shopper.position, p) <= handOverDistance;
                SetGivePrompt(canGive);
                Keyboard k = Keyboard.current;
                if (canGive && k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this)) HandOver();
                break;
        }
    }

    void Spill(Vector2 playerPos)
    {
        state = State.Spilled;
        total = ChallengeManager.IsActive || !ClassicManager.IsActive ? orangesChallenge : orangesClassic;
        SpeechBubble.Show(shopper, spillLines);
        StartCoroutine(Release(playerPos));
    }

    // The oranges fall out one by one and roll along the street (the way the player came to it), mostly away from
    // the player, bouncing off walls and slowing down
    IEnumerator Release(Vector2 playerPos)
    {
        Vector2 street = Mathf.Abs(walkDir.x) >= Mathf.Abs(walkDir.y) ? Vector2.right : Vector2.up;
        Vector2 away = (Vector2)shopper.position - playerPos;
        if (Vector2.Dot(street, away) < 0f) street = -street;
        if (bounce == null) bounce = new PhysicsMaterial2D("Orange") { bounciness = bounciness, friction = 0f };

        for (int i = 0; i < total && state == State.Spilled; i++)
        {
            Vector2 axis = Random.value < towardPlayerShare ? -street : street;
            Vector2 dir = Quaternion.Euler(0f, 0f, Random.Range(-spreadDegrees, spreadDegrees)) * axis;
            Pickup o = Instantiate(orangeTemplate, (Vector2)shopper.position + dir * 0.4f, Quaternion.identity, transform);
            o.picked = Collect;
            o.gameObject.SetActive(true);
            foreach (Collider2D c in o.GetComponents<Collider2D>()) c.sharedMaterial = bounce;
            Rigidbody2D rb = o.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float speed = Random.Range(rollSpeed.x, rollSpeed.y);
                rb.freezeRotation = false;
                rb.linearDamping = rollDamping;
                rb.angularDamping = rollDamping;
                rb.linearVelocity = dir * speed;
                rb.angularVelocity = -Mathf.Sign(dir.x == 0f ? dir.y : dir.x) * speed * spinPerSpeed;
            }
            rolling.Add(o);
            yield return new WaitForSeconds(releaseInterval);
        }
    }

    void Collect(Pickup orange)
    {
        if (!rolling.Remove(orange)) return;
        Destroy(orange.gameObject);
        carried++;
        Toast.ShowNow(Loc.F(pickedFormat, returned + carried, total));
    }

    void SetGivePrompt(bool show)
    {
        if (show) InteractionPrompt.Show(giveText, this, shopper, 100);
        else if (promptShown) InteractionPrompt.Hide(this);
        promptShown = show;
    }

    void HandOver()
    {
        SetGivePrompt(false);
        returned += carried;
        if (ChallengeManager.IsActive) ChallengeManager.Instance.AddBonus(carried * challengeBonusPerOrange);
        carried = 0;
        bool all = returned >= total;
        SpeechBubble.Show(shopper, thanksLines, 2.5f, all ? (System.Action)Leave : null);
        if (all) state = State.Done;   // Leave (after the thanks) walks her away
    }

    void Leave()
    {
        if (shopper != null && shopper.gameObject.activeSelf) state = State.Leaving;
    }

    // Walks away from the player and is hidden only once out of view; then waits for the next start of the incident
    void WalkAway(Vector2 playerPos)
    {
        Vector2 away = (Vector2)shopper.position - playerPos;
        if (away.sqrMagnitude < 0.01f) away = -walkDir;
        shopper.position = (Vector2)shopper.position + away.normalized * walkSpeed * Time.deltaTime;
        if (WanderNetwork.OnScreen(shopper.position, 1f)) return;
        shopper.gameObject.SetActive(false);
        state = IncidentManager.IsActive(incidentId) ? State.Done : State.Waiting;
    }

    // hard: hide the shopper at once (component disabled); else she walks away out of view
    void ResetAll(bool hard)
    {
        StopAllCoroutines();
        SetGivePrompt(false);
        foreach (Pickup o in rolling) if (o != null) Destroy(o.gameObject);
        rolling.Clear();
        total = carried = returned = 0;
        state = State.Waiting;
        if (hard) { if (shopper != null) shopper.gameObject.SetActive(false); }
        else Leave();
    }
}

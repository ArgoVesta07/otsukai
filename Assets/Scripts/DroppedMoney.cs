using UnityEngine;

// Incident "Dropped money": while it is active and the player carries Money in town, the money falls out of the
// bag once and lands on the path the player just walked (Min Back to Max Back tiles behind). Walking over it gives
// it back. No HUD arrow: the player has to look. Ends (and the money on the road goes away) when the incident ends.
// One in the scene, made by Otsukai > Town > Place Dropped Money.
public class DroppedMoney : MonoBehaviour
{
    public string incidentId = "DroppedMoney";
    public string itemId = "Money";

    [Tooltip("Tiles behind the player where the money lands (random in between).")]
    public int minBack = 20;
    public int maxBack = 40;

    [Tooltip("How close the player must walk to pick it up (tiles).")]
    public float pickupRadius = 0.8f;

    [Tooltip("The money lying on the road (child, hidden until it drops).")]
    public GameObject pickup;

    [GameText] public string droppedMessage = "You dropped the money somewhere on the way...";
    [GameText] public string foundMessage = "Found the money!";

    FollowTrail trail;
    PlayerMovement player;
    bool droppedThisTime;
    int amount;

    void Awake()
    {
        trail = new FollowTrail(1f, maxBack + 5);
        if (pickup != null) pickup.SetActive(false);
    }

    void Update()
    {
        if (player == null) { player = FindAnyObjectByType<PlayerMovement>(); if (player == null) return; }
        Vector2 pos = player.transform.position;

        if (!IncidentManager.IsActive(incidentId))
        {
            droppedThisTime = false;
            if (pickup != null && pickup.activeSelf) pickup.SetActive(false);
        }

        if (pickup != null && pickup.activeSelf)
        {
            if (Vector2.Distance(pos, pickup.transform.position) > pickupRadius) return;
            pickup.SetActive(false);
            InventoryManager inv = QuestManager.Instance != null ? QuestManager.Instance.Inventory : null;
            if (inv != null) inv.AddItem(itemId, amount);
            Toast.Show(Loc.T(foundMessage));
            return;
        }

        if (RoomArea.At(pos) != null) { trail.Clear(); return; }   // only drops on the town's roads
        trail.Record(pos);

        InventoryManager bag = QuestManager.Instance != null ? QuestManager.Instance.Inventory : null;
        if (droppedThisTime || pickup == null || bag == null || !IncidentManager.IsActive(incidentId)) return;
        int have = bag.GetItemCount(itemId);
        if (have <= 0 || !trail.Back(Random.Range(minBack, maxBack + 1), out Vector2 spot)) return;

        droppedThisTime = true;
        amount = have;
        bag.RemoveItem(itemId, have);
        pickup.transform.position = spot;
        pickup.SetActive(true);
        Toast.Show(Loc.T(droppedMessage));
    }
}

using UnityEngine;

// Incident "Crow": while it runs, a crow now and then swoops at the player when the bag holds an item an active errand
// needs right now, takes one, and drops it on the street a few tiles away (Pickup, E to take it back). Flies straight,
// over walls. Made by Otsukai > Town > Place Street Obstacles.
public class CrowThief : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "Crow";

    [Tooltip("The crow (hidden while it is not flying).")]
    public Transform crow;
    public SpriteRenderer crowRenderer;
    [Tooltip("Hidden template for the dropped item (SpriteRenderer + Pickup); its sprite becomes the item icon.")]
    public Pickup dropTemplate;

    public float flySpeed = 6f;
    [Tooltip("Starts this far from the player.")]
    public float startTiles = 9f;
    [Tooltip("Drops the item this far from where it took it.")]
    public float dropTiles = 6f;
    [Tooltip("Seconds between two attacks while the incident runs.")]
    public float everySeconds = 25f;

    [GameText] public string tookFormat = "A crow took your {0}!";
    [GameText] public string gotBackFormat = "Got the {0} back!";

    enum State { Waiting, Diving, Carrying, Leaving }
    State state;
    float wait;
    string itemId;
    Vector2 target;

    void OnDisable()
    {
        state = State.Waiting;
        if (crow != null) crow.gameObject.SetActive(false);
    }

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        QuestManager quest = QuestManager.Instance;
        if (player == null || crow == null || quest == null || quest.Inventory == null) return;
        Vector2 p = player.transform.position;

        if (state == State.Waiting)
        {
            if (!IncidentManager.IsActive(incidentId)) return;
            wait -= Time.deltaTime;
            if (wait > 0f || RoomArea.At(p) != null) return;
            itemId = NeededItemInBag(quest);
            if (itemId == null) return;
            Vector2 from = p + Random.insideUnitCircle.normalized * startTiles;
            crow.position = from;
            crow.gameObject.SetActive(true);
            state = State.Diving;
            wait = everySeconds;
            return;
        }

        target = state == State.Diving ? p : target;
        Vector2 now = Vector2.MoveTowards(crow.position, target, flySpeed * Time.deltaTime);
        if (crowRenderer != null && Mathf.Abs(now.x - crow.position.x) > 0.001f) crowRenderer.flipX = now.x < crow.position.x;
        crow.position = now;
        if ((now - target).sqrMagnitude > 0.01f) return;

        switch (state)
        {
            case State.Diving:
                if (!quest.Inventory.RemoveItem(itemId)) { Leave(p); break; }
                Toast.Show(Loc.F(tookFormat, ItemName(quest, itemId)));
                Vector2 drop = p + Random.insideUnitCircle.normalized * dropTiles;
                WanderNetwork net = WanderNetwork.Instance;
                if (net != null && net.Count > 0) drop = net.points[net.Nearest(drop)];   // on a street, reachable
                target = drop;
                state = State.Carrying;
                break;
            case State.Carrying:
                Drop(quest, itemId, now);
                Leave(now);
                break;
            case State.Leaving:
                crow.gameObject.SetActive(false);
                state = State.Waiting;
                break;
        }
    }

    void Leave(Vector2 from)
    {
        target = from + Random.insideUnitCircle.normalized * startTiles;
        state = State.Leaving;
    }

    void Drop(QuestManager quest, string id, Vector2 at)
    {
        Pickup item = Instantiate(dropTemplate, at, Quaternion.identity, transform);
        ItemData data = quest.Inventory.FindItemData(id);
        SpriteRenderer sr = item.GetComponent<SpriteRenderer>();
        if (sr != null && data != null && data.icon != null) sr.sprite = data.icon;
        item.gameObject.SetActive(true);
        item.picked = p =>
        {
            QuestManager q = QuestManager.Instance;
            if (q != null && q.Inventory != null) q.Inventory.AddItem(id);
            Toast.Show(Loc.F(gotBackFormat, ItemName(q, id)));
            Destroy(p.gameObject);
        };
    }

    // An item in the bag that the current step of an active errand needs, or null
    static string NeededItemInBag(QuestManager quest)
    {
        foreach (ActiveErrand e in quest.Active)
        {
            ErrandStep s = e.CurrentStep;
            if (s == null) continue;
            if (!string.IsNullOrEmpty(s.requiredItem) && quest.Inventory.HasItem(s.requiredItem)) return s.requiredItem;
            foreach (ItemAmount[] list in new[] { s.requiredItems, s.shoppingList })
                if (list != null)
                    foreach (ItemAmount a in list)
                        if (a != null && quest.Inventory.HasItem(a.itemId)) return a.itemId;
        }
        return null;
    }

    static string ItemName(QuestManager quest, string id)
    {
        ItemData data = quest != null && quest.Inventory != null ? quest.Inventory.FindItemData(id) : null;
        return data != null ? Loc.T(data.displayName) : id;
    }
}

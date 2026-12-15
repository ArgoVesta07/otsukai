using System.Collections.Generic;
using UnityEngine;

// While the SupaSale incident runs: shoppers crowd the supermarket door and aisles, and every shelf of the shop
// has a small stock that the other shoppers buy up over time. An empty shelf is sold out (ShopItem asks SoldOut),
// so a slow player misses the sale. Challenge: bonus points per item the player takes during the sale.
// When it starts and nothing is being bought there, home calls (phone): buy a few sale items before they sell out,
// then bring them home. Not bought when the sale ends = the errand fails (a request: no strike).
public class SupaSale : MonoBehaviour
{
    public string incidentId = "SupaSale";
    [Tooltip("Shop whose shelves are on sale (building Target Id).")]
    public string shopId = "Supermarket";

    [Header("Shoppers (hidden outside the sale)")]
    public Transform[] outsideShoppers;
    [Tooltip("World area in front of the shop where the outside shoppers mill around.")]
    public Rect outsideArea;
    public Transform[] insideShoppers;
    [Tooltip("World area between the shelves where the inside shoppers walk.")]
    public Rect insideArea;
    public float walkSpeed = 0.9f;
    [Tooltip("Seconds a shopper stands still before walking on (min, max).")]
    public Vector2 standSeconds = new Vector2(0.5f, 2.5f);

    [Header("Stock")]
    public int stockPerShelf = 3;
    [Tooltip("Seconds between two items bought by the other shoppers (min, max).")]
    public Vector2 shopperBuysEvery = new Vector2(4f, 7f);
    [Tooltip("Ticked = shelves also sell out in Classic (off: only the crowd, no pressure).")]
    public bool sellOutInClassic = false;
    public int challengeBonusPerItem = 15;

    [Header("Phone call from home")]
    [Tooltip("Who calls (family NPC Target Id). Empty = no call.")]
    public string callerId = "Mom";
    [Tooltip("Items on the list, picked at random from the shop's shelves.")]
    public int listSize = 2;
    [Tooltip("{0} = the items, e.g. \"Egg, Milk\"")]
    [GameText] public string[] callLines =
    {
        "The supermarket has a time sale right now!",
        "Could you buy {0} before it sells out?"
    };
    [GameText] public string listJoiner = ", ";
    [GameText] public string buyText = "Buy the sale items at the supermarket";
    [GameText] public string bringText = "Bring them home to {giver}";
    [GameText] public string[] thanksLines = { "You made it! What a bargain. Thank you!" };

    [Header("Texts")]
    [Tooltip("When an item on the player's list sells out. {0} = item name")]
    [GameText] public string soldOutToastFormat = "{0} sold out at the sale!";

    static SupaSale current;
    readonly Dictionary<string, int> stock = new Dictionary<string, int>();
    readonly Dictionary<Transform, Vector2> goals = new Dictionary<Transform, Vector2>();
    readonly Dictionary<Transform, float> waitUntil = new Dictionary<Transform, float>();
    ErrandData callErrand;   // made when the call comes, never saved
    bool running;
    float nextBuy;

    bool Limited => running && (sellOutInClassic || !ClassicManager.IsActive);

    /// <summary>True while the sale has emptied this shop's shelf of this item.</summary>
    public static bool SoldOut(string shop, string itemId) =>
        current != null && current.Limited && shop == current.shopId &&
        current.stock.TryGetValue(itemId, out int left) && left <= 0;

    /// <summary>The player took items from a shelf of this shop (lowers the stock, Challenge bonus).</summary>
    public static void Took(string shop, string itemId, int amount)
    {
        if (current == null || !current.running || shop != current.shopId) return;
        if (current.Limited && current.stock.TryGetValue(itemId, out int left))
            current.stock[itemId] = Mathf.Max(0, left - amount);
        if (ChallengeManager.IsActive) ChallengeManager.Instance.AddBonus(current.challengeBonusPerItem * amount);
    }

    void OnEnable() => current = this;

    void OnDisable()
    {
        if (current == this) current = null;
        running = false;
        ShowAll(false, true);
    }

    void Update()
    {
        bool active = IncidentManager.IsActive(incidentId);
        if (active && !running) Begin();
        else if (!active && running) { running = false; EndCall(); }

        // Shoppers come and go only off-screen, so nobody pops in or out in view
        ShowAll(running, false);
        if (running) { MoveAll(); BuyUp(); }
    }

    void Begin()
    {
        running = true;
        stock.Clear();
        foreach (ShopItem shelf in FindObjectsByType<ShopItem>(FindObjectsInactive.Exclude))
            if (shelf.payAtCounter && shelf.ShopId == shopId) stock[shelf.itemId] = stockPerShelf;
        nextBuy = Time.time + Random.Range(shopperBuysEvery.x, shopperBuysEvery.y);
        Scatter(outsideShoppers, outsideArea);
        Scatter(insideShoppers, insideArea);
        Call();
    }

    // Home calls with a short list of sale items, as a request errand from the caller
    void Call()
    {
        QuestManager quest = QuestManager.Instance;
        if (string.IsNullOrEmpty(callerId) || quest == null || listSize <= 0) return;
        if (quest.GetState("SaleCall") == ErrandState.Active) return;   // the last sale's list is still on its way home
        foreach (ActiveErrand e in quest.Active)
            if (e.CurrentNavId == shopId) return;   // already shopping there

        List<string> items = new List<string>(stock.Keys);
        if (items.Count == 0) return;
        List<ItemAmount> list = new List<ItemAmount>();
        List<string> names = new List<string>();
        for (int i = 0; i < listSize && items.Count > 0; i++)
        {
            int pick = Random.Range(0, items.Count);
            list.Add(new ItemAmount { itemId = items[pick], amount = 1 });
            ItemData data = quest.Inventory != null ? quest.Inventory.FindItemData(items[pick]) : null;
            names.Add(data != null && !string.IsNullOrEmpty(data.displayName) ? Loc.T(data.displayName) : items[pick]);
            items.RemoveAt(pick);
        }

        // shortcut: a runtime errand is not in the library, so a save during the sale forgets it; fine while sales are short
        if (callErrand == null) callErrand = ScriptableObject.CreateInstance<ErrandData>();
        callErrand.name = callErrand.errandId = "SaleCall";
        callErrand.kind = ErrandKind.Request;
        callErrand.timeLimit = 0f;
        callErrand.steps = new[]
        {
            new ErrandStep { shortText = buyText, targetId = "", navTargetId = shopId, shoppingList = list.ToArray() },
            new ErrandStep { shortText = bringText, targetId = QuestManager.GiverTarget, requiredItems = list.ToArray(),
                             doneSpeaker = NpcRegistry.NameOf(callerId), doneLines = thanksLines }
        };
        quest.ForgetErrand(callErrand.errandId);
        string caller = NpcRegistry.NameOf(callerId);
        if (!quest.StartErrand(callErrand, 0f, null, true, callerId, caller)) return;

        string[] lines = new string[callLines.Length];
        for (int i = 0; i < lines.Length; i++) lines[i] = Loc.F(callLines[i], string.Join(Loc.T(listJoiner), names));
        PhoneCall.Show(caller, lines);
    }

    // Sale over: a list not bought yet fails (bought and on the way home is fine)
    void EndCall()
    {
        QuestManager quest = QuestManager.Instance;
        if (callErrand == null || quest == null || quest.GetState(callErrand.errandId) != ErrandState.Active) return;
        if (quest.GetStep(callErrand.errandId) == 0) quest.ForceFail(callErrand);
    }

    void Scatter(Transform[] shoppers, Rect area)
    {
        if (shoppers == null) return;
        foreach (Transform s in shoppers)
        {
            if (s == null || s.gameObject.activeSelf) continue;
            s.position = RandomIn(area);
            goals[s] = RandomIn(area);
        }
    }

    void ShowAll(bool show, bool now)
    {
        Show(outsideShoppers, show, now);
        Show(insideShoppers, show, now);
    }

    static void Show(Transform[] shoppers, bool show, bool now)
    {
        if (shoppers == null) return;
        foreach (Transform s in shoppers)
        {
            if (s == null || s.gameObject.activeSelf == show) continue;
            if (now || !WanderNetwork.OnScreen(s.position, 1f)) s.gameObject.SetActive(show);
        }
    }

    void MoveAll()
    {
        Move(outsideShoppers, outsideArea);
        Move(insideShoppers, insideArea);
    }

    void Move(Transform[] shoppers, Rect area)
    {
        if (shoppers == null) return;
        foreach (Transform s in shoppers)
        {
            if (s == null || !s.gameObject.activeSelf) continue;
            if (waitUntil.TryGetValue(s, out float until) && Time.time < until) continue;
            if (!goals.TryGetValue(s, out Vector2 goal)) goals[s] = goal = RandomIn(area);

            Vector2 next = Vector2.MoveTowards(s.position, goal, walkSpeed * Time.deltaTime);
            Rigidbody2D rb = s.GetComponent<Rigidbody2D>();
            if (rb != null) rb.MovePosition(next); else s.position = next;

            if (Vector2.Distance(next, goal) < 0.05f)
            {
                goals[s] = RandomIn(area);
                waitUntil[s] = Time.time + Random.Range(standSeconds.x, standSeconds.y);
            }
        }
    }

    // The other shoppers buy one item now and then; tell the player when something they need runs out
    void BuyUp()
    {
        if (!Limited || Time.time < nextBuy) return;
        nextBuy = Time.time + Random.Range(shopperBuysEvery.x, shopperBuysEvery.y);

        List<string> left = new List<string>();
        foreach (var pair in stock) if (pair.Value > 0) left.Add(pair.Key);
        if (left.Count == 0) return;

        string item = left[Random.Range(0, left.Count)];
        stock[item]--;
        QuestManager quest = QuestManager.Instance;
        if (stock[item] == 0 && quest != null && quest.ShoppingNeed(item) > 0)
        {
            ItemData data = quest.Inventory != null ? quest.Inventory.FindItemData(item) : null;
            string name = data != null && !string.IsNullOrEmpty(data.displayName) ? Loc.T(data.displayName) : item;
            Toast.Show(Loc.F(soldOutToastFormat, name));
        }
    }

    static Vector2 RandomIn(Rect r) => new Vector2(Random.Range(r.xMin, r.xMax), Random.Range(r.yMin, r.yMax));

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.4f, 0.6f, 0.8f);
        Gizmos.DrawWireCube(outsideArea.center, outsideArea.size);
        Gizmos.DrawWireCube(insideArea.center, insideArea.size);
    }
}

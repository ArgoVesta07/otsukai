using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The shopping memo: a note-paper panel (Tab) listing what the current errand needs.
// Shopping-list items show how many are in the bag; other steps show done / not done.
// The look (paper image, font, size) is made in the scene. Put this on a root canvas (e.g. HudCanvas).
public class ShoppingMemo : MonoBehaviour
{
    static ShoppingMemo instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Key toggleKey = Key.Tab;
    [Tooltip("Ticked = the memo follows the otsukai first, even when another errand is tracked.")]
    [SerializeField] bool preferOtsukai = true;
    [Tooltip("Ticked = also list the other steps (e.g. \"Bring it all to Mom\"). Off = only the shopping list.")]
    [SerializeField] bool showOtherSteps = false;

    [Header("Text")]
    [Tooltip("{0} = who asked")]
    [GameText] [SerializeField] string titleFormat = "Memo from {0}";
    [GameText] [SerializeField] string titleNoGiver = "Memo";
    [GameText] [SerializeField] string emptyText = "Nothing to do right now.";
    [Tooltip("{0} = mark, {1} = item name, {2} = in the bag, {3} = needed")]
    [SerializeField] string itemLineFormat = "{0} {1}  {2}/{3}";
    [Tooltip("{0} = mark, {1} = step text")]
    [SerializeField] string stepLineFormat = "{0} {1}";
    [SerializeField] string doneMark = "■";   // filled square
    [SerializeField] string todoMark = "□";   // empty square
    [SerializeField] string unpaidMark = "▣";   // all in the bag, not paid yet
    [Tooltip("Where an item still to buy is sold, after its line. {0} = shop names")]
    [GameText] [SerializeField] string shopFormat = "@ {0}";
    [GameText] [SerializeField] string unpaidText = "(not paid)";
    [SerializeField] string shopSeparator = " / ";

    [Tooltip("Seconds between memo updates while it is open (the list rarely changes every frame).")]
    [SerializeField] float refreshEvery = 0.2f;
    [Tooltip("Open from the start (the HUD keeps it on the left); Tab still hides and shows it.")]
    [SerializeField] bool startOpen;

    string shown;
    float nextRefresh;

    public static bool IsOpen => instance != null && instance.panel != null && instance.panel.activeSelf;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        if (panel != null) panel.SetActive(startOpen);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k[toggleKey].wasPressedThisFrame && !InteractionState.IsInteracting)
            Toggle();

        if (IsOpen && Time.unscaledTime >= nextRefresh) Refresh();
    }

    // Opens or hides the memo from code (the phone hides it during a call)
    public static void SetOpen(bool open)
    {
        if (instance != null && instance.panel != null && instance.panel.activeSelf != open) instance.Toggle();
    }

    // Can also be hooked to a HUD button
    public void Toggle()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
        shown = null;
        if (panel.activeSelf) Refresh();
    }

    void Refresh()
    {
        nextRefresh = Time.unscaledTime + refreshEvery;
        QuestManager quest = QuestManager.Instance;
        ActiveErrand errand = PickErrand(quest);

        string title;
        string body;

        if (errand == null)
        {
            title = Loc.T(titleNoGiver);
            body = Loc.T(emptyText);
        }
        else
        {
            title = string.IsNullOrEmpty(errand.giverName)
                ? Loc.T(titleNoGiver)
                : Loc.F(titleFormat, Loc.T(errand.giverName));
            body = BuildLines(quest, errand);
        }

        string all = title + "\n" + body;
        if (all == shown) return;   // nothing changed
        shown = all;

        if (titleText != null) titleText.text = title;
        if (bodyText != null) bodyText.text = body;
    }

    ActiveErrand PickErrand(QuestManager quest)
    {
        if (quest == null || quest.Active.Count == 0) return null;

        if (preferOtsukai)
        {
            foreach (ActiveErrand e in quest.Active)
            {
                if (e.IsOtsukai) return e;
            }
        }

        return quest.Tracked;
    }

    string BuildLines(QuestManager quest, ActiveErrand errand)
    {
        StringBuilder lines = new StringBuilder();
        ErrandStep[] steps = errand.data.steps;
        if (steps == null) return "";

        for (int i = 0; i < steps.Length; i++)
        {
            ErrandStep step = steps[i];
            if (step == null) continue;
            bool done = i < errand.stepIndex;

            if (step.IsShopping)
            {
                foreach (ItemAmount item in step.shoppingList)
                {
                    if (item == null || string.IsNullOrEmpty(item.itemId)) continue;

                    int needed = item.Amount;
                    // Only the items that belong to this errand (another errand may hold some of the same)
                    int have = done ? needed : Mathf.Min(needed, quest.HeldFor(errand, item.itemId));
                    int unpaid = done || quest.Inventory == null ? 0 : Mathf.Min(have, quest.Inventory.UnpaidCount(item.itemId));
                    string mark = have < needed ? todoMark : unpaid > 0 ? unpaidMark : doneMark;
                    string line = string.Format(itemLineFormat, mark, ItemName(quest, item.itemId), have, needed);
                    if (have < needed && ShopsOf(item.itemId) is string shops) line += "  " + Loc.F(shopFormat, shops);
                    if (unpaid > 0) line += " " + Loc.T(unpaidText);
                    Append(lines, line);
                }
            }
            else if (showOtherSteps)
            {
                string text = errand.Fill(Loc.T(step.shortText));
                Append(lines, string.Format(stepLineFormat, done ? doneMark : todoMark, text));
            }
        }

        return lines.Length > 0 ? lines.ToString() : Loc.T(emptyText);
    }

    Dictionary<string, List<string>> shopNames;   // item id -> place names of the shops that sell it

    // Shops whose shelves hold this item, by the place name on their town door (null = sold nowhere)
    string ShopsOf(string itemId)
    {
        if (shopNames == null)
        {
            shopNames = new Dictionary<string, List<string>>();
            Door[] doors = FindObjectsByType<Door>(FindObjectsInactive.Include);
            foreach (ShopItem shelf in FindObjectsByType<ShopItem>(FindObjectsInactive.Include))
            {
                if (!shelf.payAtCounter || string.IsNullOrEmpty(shelf.itemId)) continue;
                string shop = shelf.ShopId, place = shop;
                foreach (Door door in doors)
                    if (door.spawnAtTarget == shop + "/In" && !string.IsNullOrEmpty(door.placeName)) { place = door.placeName; break; }
                if (string.IsNullOrEmpty(place)) continue;
                if (!shopNames.TryGetValue(shelf.itemId, out var names)) shopNames[shelf.itemId] = names = new List<string>();
                if (!names.Contains(place)) names.Add(place);
            }
        }
        if (!shopNames.TryGetValue(itemId, out var list)) return null;
        var shown = new List<string>();
        foreach (string place in list) shown.Add(Loc.T(place));
        return string.Join(shopSeparator, shown);
    }

    static void Append(StringBuilder lines, string line)
    {
        if (lines.Length > 0) lines.Append('\n');
        lines.Append(line);
    }

    static string ItemName(QuestManager quest, string itemId)
    {
        ItemData data = quest.Inventory != null ? quest.Inventory.FindItemData(itemId) : null;
        return data != null && !string.IsNullOrEmpty(data.displayName) ? Loc.T(data.displayName) : itemId;
    }
}

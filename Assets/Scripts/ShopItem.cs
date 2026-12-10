using UnityEngine;
using UnityEngine.InputSystem;

// A shelf or counter where the player takes an item for a shopping list (eggs, milk, bread, ...).
// Needs a Collider2D with Is Trigger ticked. Usable while a running errand still needs this item
// (or always, with Only When Needed off, up to Max Carried in the bag).
public class ShopItem : MonoBehaviour
{
    [Tooltip("Item id from the ItemData asset (e.g. \"Egg\").")]
    public string itemId = "Egg";
    public int amountPerTake = 1;

    [Tooltip("{0} = item name")]
    [GameText] public string promptFormat = "[E] Take {0}";

    [Tooltip("Ticked = only usable while a shopping list needs this item.")]
    public bool onlyWhenNeeded = true;

    [Tooltip("Nothing to take once the bag holds this many (0 = no limit). E.g. 1 for the umbrella stand at home.")]
    public int maxCarried = 0;

    [Tooltip("Shown when no list needs the item (e.g. \"Eggs\"). Empty = nothing.")]
    [GameText] public string idleLabel = "";

    [Tooltip("Shop this shelf belongs to (building Target Id, e.g. \"Konbini\"), for sold-out incidents. " +
             "Empty = the room it stands in (from the room's exit door).")]
    public string shopId = "";

    [Tooltip("Ticked = the item stays unpaid until the player pays at this shop's counter (the shop's errand spot " +
             "inside the room). Off, or no counter in the room = free (e.g. the umbrella stand at home).")]
    public bool payAtCounter = true;

    [Tooltip("Shown instead of the [E] prompt while a sold-out incident empties this shelf. {0} = item name")]
    [GameText] public string soldOutFormat = "{0}: sold out";

    bool playerNear;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
            playerNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = false;
            SetPrompt(null, false, 0);
        }
    }

    void OnDisable()
    {
        playerNear = false;
        SetPrompt(null, false, 0);
    }

    bool Needed
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            if (maxCarried > 0 && quest != null && quest.Inventory != null &&
                quest.Inventory.GetItemCount(itemId) >= maxCarried) return false;
            if (!onlyWhenNeeded) return true;
            return quest != null && quest.ShoppingNeed(itemId) > 0;
        }
    }

    void Update()
    {
        if (!playerNear) return;

        bool busy = InteractionState.IsInteracting;
        bool needed = Needed;

        bool soldOut = needed && (IncidentManager.IsSoldOut(ShopId, itemId) || SupaSale.SoldOut(ShopId, itemId));
        QuestManager quest = QuestManager.Instance;
        int promptPriority = needed && quest != null && quest.ShoppingNeed(itemId) > 0 ? 100 : 0;

        if (busy) SetPrompt(null, false, 0);
        else if (soldOut) SetPrompt(Loc.F(soldOutFormat, ItemName()), true, promptPriority);
        else if (needed) SetPrompt(Loc.F(promptFormat, ItemName()), false, promptPriority);
        else SetPrompt(idleLabel, true, 0);

        if (busy || !needed || soldOut) return;

        var k = Keyboard.current;
        if (k == null || !k.eKey.wasPressedThisFrame || !InteractionState.TryUseInteract(this)) return;

        if (quest == null || quest.Inventory == null) return;

        SupaSale.Took(ShopId, itemId, amountPerTake);
        if (payAtCounter && ErrandSpot.CounterOf(ShopId) != null)
            quest.Inventory.AddUnpaid(ShopId, itemId, amountPerTake);
        else
            quest.Inventory.AddItem(itemId, amountPerTake);
    }

    // "Supermarket/Out" on the room's exit door -> "Supermarket"
    public string ShopId
    {
        get
        {
            if (!string.IsNullOrEmpty(shopId)) return shopId;
            RoomArea room = RoomArea.At(transform.position);
            Door exit = room != null && room.Exit != null ? room.Exit.GetComponent<Door>() : null;
            if (exit == null || string.IsNullOrEmpty(exit.spawnAtTarget)) return "";
            int slash = exit.spawnAtTarget.IndexOf('/');
            shopId = slash > 0 ? exit.spawnAtTarget.Substring(0, slash) : exit.spawnAtTarget;
            return shopId;
        }
    }

    string ItemName()
    {
        QuestManager quest = QuestManager.Instance;
        ItemData data = quest != null && quest.Inventory != null ? quest.Inventory.FindItemData(itemId) : null;
        return data != null && !string.IsNullOrEmpty(data.displayName) ? Loc.T(data.displayName) : itemId;
    }

    // The prompt text is already translated, so Loc.T receives it again harmlessly.
    void SetPrompt(string text, bool asLabel, int priority)
    {
        if (string.IsNullOrEmpty(text)) text = null;

        if (text == null)
        {
            InteractionPrompt.Hide(this);
        }
        else if (asLabel)
        {
            InteractionPrompt.ShowLabel(text, this, transform, priority);
        }
        else
        {
            InteractionPrompt.Show(text, this, transform, priority);
        }
    }
}

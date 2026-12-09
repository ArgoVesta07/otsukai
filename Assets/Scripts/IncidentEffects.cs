using UnityEngine;

// On the Player: slows them down while an incident with a Player Speed Factor is active (e.g. rain),
// unless they carry its counter item (e.g. an umbrella). Challenge mode only; in classic, weather is just mood.
[RequireComponent(typeof(PlayerMovement))]
public class IncidentEffects : MonoBehaviour
{
    PlayerMovement player;
    System.Predicate<string> hasItem;

    void Awake()
    {
        player = GetComponent<PlayerMovement>();
        hasItem = HasItem;   // cached so Update doesn't allocate
    }

    void Update()
    {
        // Weather happens outside: no slow-down inside a room
        bool outside = RoomArea.At(transform.position) == null;
        float factor = ChallengeManager.IsActive && outside ? IncidentManager.PlayerSpeedFactor(hasItem) : 1f;
        if (factor < 1f) player.SetSpeedFactor(this, factor);
        else player.ClearSpeedFactor(this);
    }

    void OnDisable()
    {
        if (player != null) player.ClearSpeedFactor(this);
    }

    static bool HasItem(string itemId)
    {
        QuestManager quest = QuestManager.Instance;
        return quest != null && quest.Inventory != null && quest.Inventory.HasItem(itemId);
    }
}

using UnityEngine;
using UnityEngine.Serialization;

// One kind of unexpected event (road closed, shop busy, ...), made as an asset:
// right-click in the Project window > Create > Otsukai > Incident.
// What it does in the world is set up with IncidentTarget objects in the scene that use the same Incident Id.
[CreateAssetMenu(menuName = "Otsukai/Incident", fileName = "NewIncident")]
public class IncidentData : ScriptableObject
{
    [Tooltip("Unique id. IncidentTarget objects with this id react when it starts and ends.")]
    public string incidentId = "NewIncident";

    [Tooltip("Seconds it lasts. 0 = until the round ends.")]
    public float duration = 20f;

    [Tooltip("Ends when the day phase changes (e.g. rain), whatever Duration says.")]
    public bool endsAtPhaseChange = false;

    [Header("Effects")]
    [Tooltip("Player speed while active, as a share of normal (1 = no change). Challenge mode only.")]
    [Range(0.1f, 1f)] public float playerSpeedFactor = 1f;

    [Tooltip("Carrying this item cancels the slowdown (e.g. \"Umbrella\"). Empty = nothing does.")]
    public string counterItemId = "";

    [Tooltip("Errand target ids that can't be used while active (e.g. \"Konbini\": its door won't open and errands " +
             "that go there aren't handed out). Never started while a running errand goes there.")]
    public string[] closedTargetIds;

    [Tooltip("Errand target ids with a queue while active (e.g. \"Konbini\"): the step there only finishes after the " +
             "player has stood at the counter for Queue Seconds. Walking away starts the wait again.")]
    public string[] queueTargetIds;

    [Tooltip("Seconds the player waits in line at a queued counter.")]
    public float queueSeconds = 6f;

    [Tooltip("Shop (building Target Id, e.g. \"Supermarket\") whose shelves run out of the items below while active.")]
    public string soldOutShopId = "";

    [Tooltip("Item ids sold out at that shop (e.g. \"Egg\"). Another shop with the item still sells it.")]
    public string[] soldOutItemIds;

    [Header("When")]
    [Tooltip("Clock hours it may start, e.g. (15, 18) for after school; (18, 22) = night festival. Empty = any time.")]
    public Vector2[] hours;

    [Tooltip("Only while this errand runs, e.g. \"WalkThePet\" for the loose dog. Empty = with or without errands.")]
    public string onlyDuringErrandId = "";

    [Tooltip("Ticked = only on a summer festival night while it runs (e.g. the mikoshi).")]
    public bool onlyDuringFestival;

    [Tooltip("Ticked = only on weekdays (e.g. a school group).")]
    public bool weekdaysOnly;

    [Header("Messages (pop-up, empty = none)")]
    [GameText] public string startMessage = "Something happened!";
    [GameText] public string endMessage = "";

    [Header("Challenge mode (random days)")]
    [Tooltip("Can the challenge mode pick this incident at random?")]
    [FormerlySerializedAs("allowInClassic")] public bool allowInChallenge = true;

    [Tooltip("Higher = picked more often.")]
    public float weight = 1f;

    [Tooltip("Earliest day it may appear in challenge mode.")]
    public int minDay = 1;

    [Header("Classic mode")]
    [Tooltip("A light obstacle with no penalty (e.g. spilled oranges): Classic may start it at a day phase change. " +
             "Filled into the ClassicManager by Otsukai > Town > Fill Incident Pool.")]
    public bool lightInClassic;

    /// <summary>True if it may start at this clock hour (0–24); isRunning(errandId) says if that errand runs.</summary>
    public bool CanStartAt(float hour, System.Func<string, bool> isRunning)
    {
        if (!AmbientHours.IsOut(hours, hour)) return false;
        return string.IsNullOrEmpty(onlyDuringErrandId) || (isRunning != null && isRunning(onlyDuringErrandId));
    }

    /// <summary>CanStartAt with the world clock and the running errands.</summary>
    public bool CanStartNow()
    {
        float hour = WorldClock.Instance != null ? WorldClock.Instance.Clock / 60f : 12f;
        QuestManager quest = QuestManager.Instance;
        if (onlyDuringFestival && !Festival.IsOn) return false;
        if (weekdaysOnly && !WorldClock.IsWorkday) return false;
        return CanStartAt(hour, id => quest != null && quest.GetState(id) == ErrandState.Active);
    }

    /// <summary>True if this incident closes the given errand target id.</summary>
    public bool Closes(string targetId)
    {
        return !string.IsNullOrEmpty(targetId) && closedTargetIds != null &&
               System.Array.IndexOf(closedTargetIds, targetId) >= 0;
    }

    /// <summary>Seconds the player waits in line at this errand target id (0 = no queue there).</summary>
    public float QueueSecondsAt(string targetId)
    {
        return !string.IsNullOrEmpty(targetId) && queueTargetIds != null &&
               System.Array.IndexOf(queueTargetIds, targetId) >= 0 ? Mathf.Max(0f, queueSeconds) : 0f;
    }

    /// <summary>True if this incident empties the shelves of this item at this shop.</summary>
    public bool IsSoldOut(string shopId, string itemId)
    {
        return !string.IsNullOrEmpty(shopId) && shopId == soldOutShopId && !string.IsNullOrEmpty(itemId) &&
               soldOutItemIds != null && System.Array.IndexOf(soldOutItemIds, itemId) >= 0;
    }

    /// <summary>True if any step of the errand goes to a target this incident closes.</summary>
    public bool Blocks(ErrandData errand)
    {
        if (errand == null || errand.steps == null) return false;
        foreach (ErrandStep step in errand.steps)
        {
            if (step != null && (Closes(step.targetId) || Closes(step.navTargetId))) return true;
        }
        return false;
    }
}

using System;
using System.Collections.Generic;

// Keeps track of which incidents are happening right now.
// TimeManager starts and ends them from the round schedule; IncidentTarget objects in the scene
// react through the Changed event; the HUD shows "!" while HasActive is true.
public static class IncidentManager
{
    // id -> data (data is null for test incidents started by id only)
    static readonly Dictionary<string, IncidentData> active = new Dictionary<string, IncidentData>();

    public static event Action Changed;

    public static bool HasActive => active.Count > 0;

    public static bool IsActive(string incidentId)
    {
        return !string.IsNullOrEmpty(incidentId) && active.ContainsKey(incidentId);
    }

    public static IEnumerable<string> ActiveIds => active.Keys;

    /// <summary>Slowest player speed factor of the active incidents; one whose counter item the player carries
    /// (hasItem) is skipped. 1 = no slowdown.</summary>
    public static float PlayerSpeedFactor(Predicate<string> hasItem)
    {
        float factor = 1f;
        foreach (IncidentData data in active.Values)
        {
            if (data == null || data.playerSpeedFactor >= factor) continue;
            if (!string.IsNullOrEmpty(data.counterItemId) && hasItem != null && hasItem(data.counterItemId)) continue;
            factor = data.playerSpeedFactor;
        }
        return factor;
    }

    /// <summary>True while an active incident closes this errand target id (e.g. a shop).</summary>
    public static bool IsClosed(string targetId)
    {
        foreach (IncidentData data in active.Values)
        {
            if (data != null && data.Closes(targetId)) return true;
        }
        return false;
    }

    /// <summary>Longest wait in line at this errand target id among the active incidents (0 = no queue).</summary>
    public static float QueueSeconds(string targetId)
    {
        float seconds = 0f;
        foreach (IncidentData data in active.Values)
        {
            if (data != null) seconds = Math.Max(seconds, data.QueueSecondsAt(targetId));
        }
        return seconds;
    }

    /// <summary>True while an active incident has emptied this shop's shelves of this item.</summary>
    public static bool IsSoldOut(string shopId, string itemId)
    {
        foreach (IncidentData data in active.Values)
        {
            if (data != null && data.IsSoldOut(shopId, itemId)) return true;
        }
        return false;
    }

    /// <summary>True while an active incident closes a place this errand goes to.</summary>
    public static bool Blocks(ErrandData errand)
    {
        foreach (IncidentData data in active.Values)
        {
            if (data != null && data.Blocks(errand)) return true;
        }
        return false;
    }

    // Starts an incident from its asset (shows its start message)
    public static void Begin(IncidentData data, bool showMessage = true)
    {
        if (data == null || IsActive(data.incidentId)) return;

        active[data.incidentId] = data;
        if (showMessage && !string.IsNullOrEmpty(data.startMessage))
            Toast.Show(Loc.T(data.startMessage));

        Changed?.Invoke();
    }

    // Starts an incident by id only (testing / debug)
    public static void Begin(string incidentId)
    {
        if (string.IsNullOrEmpty(incidentId) || IsActive(incidentId)) return;

        active[incidentId] = null;
        Changed?.Invoke();
    }

    public static void End(string incidentId, bool showMessage = true)
    {
        if (!active.TryGetValue(incidentId, out IncidentData data)) return;

        active.Remove(incidentId);
        if (showMessage && data != null && !string.IsNullOrEmpty(data.endMessage))
            Toast.Show(Loc.T(data.endMessage));

        Changed?.Invoke();
    }

    // Ends everything quietly (round over, jump, new game)
    public static void EndAll()
    {
        if (active.Count == 0) return;

        active.Clear();
        Changed?.Invoke();
    }

    public static void Clear()
    {
        EndAll();
    }
}

using UnityEngine;
using System.Collections.Generic;

public static class InteractionState
{
    public static bool IsInteracting;

    static int interactUsedFrame = -1;
    static readonly List<FocusCandidate> candidates = new List<FocusCandidate>();
    static Object focusedOwner;
    static long nextOrder;

    struct FocusCandidate
    {
        public Object owner;
        public int priority;
        public float distanceSquared;
        public long order;
    }

    /// <summary>The interaction owner currently selected for the shared prompt and interact key.</summary>
    public static Object FocusedOwner => focusedOwner;

    /// <summary>Registers or updates an available interaction candidate.</summary>
    public static void Register(Object owner, int priority, float distanceSquared)
    {
        if (owner == null) return;

        for (int i = 0; i < candidates.Count; i++)
        {
            if (candidates[i].owner != owner) continue;
            long order = candidates[i].order;
            candidates[i] = new FocusCandidate
            {
                owner = owner,
                priority = priority,
                distanceSquared = distanceSquared,
                order = order
            };
            RefreshFocus();
            return;
        }

        candidates.Add(new FocusCandidate
        {
            owner = owner,
            priority = priority,
            distanceSquared = distanceSquared,
            order = nextOrder++
        });
        RefreshFocus();
    }

    /// <summary>Removes an interaction candidate when it is no longer available.</summary>
    public static void Unregister(Object owner)
    {
        for (int i = candidates.Count - 1; i >= 0; i--)
        {
            if (candidates[i].owner == null || candidates[i].owner == owner)
                candidates.RemoveAt(i);
        }
        RefreshFocus();
    }

    static void RefreshFocus()
    {
        FocusCandidate best = default;
        bool hasBest = false;

        for (int i = candidates.Count - 1; i >= 0; i--)
        {
            FocusCandidate candidate = candidates[i];
            if (candidate.owner == null)
            {
                candidates.RemoveAt(i);
                continue;
            }

            bool preferred = !hasBest ||
                             candidate.priority > best.priority ||
                             (candidate.priority == best.priority && candidate.distanceSquared < best.distanceSquared) ||
                             (candidate.priority == best.priority && candidate.distanceSquared == best.distanceSquared && candidate.order < best.order);
            if (!preferred) continue;

            best = candidate;
            hasBest = true;
        }

        focusedOwner = hasBest ? best.owner : null;
    }

    // The interact key (E) does one thing per press. Many objects read E on their own (NPCs, doors,
    // shelves, ...); only the focused object may take the press, and only one action may run per frame.
    /// <summary>Consumes the current frame's interact press for the focused owner.</summary>
    public static bool TryUseInteract(Object owner, bool allowWhenUnfocused = false)
    {
        if (owner == null || (!allowWhenUnfocused && owner != focusedOwner)) return false;
        if (interactUsedFrame == Time.frameCount) return false;
        interactUsedFrame = Time.frameCount;
        return true;
    }

    // For StaticReset (Play mode without domain reload)
    /// <summary>Clears interaction focus and per-frame input state.</summary>
    public static void Reset()
    {
        IsInteracting = false;
        interactUsedFrame = -1;
        candidates.Clear();
        focusedOwner = null;
        nextOrder = 0;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// A bed. Free, classic and challenge mode: sleep here at night to start the next day (see WorldClock).
// Story mode: sleep here after the day's last round (shows the day recap, then the next day).
// Needs a Collider2D with Is Trigger ticked.
// Tip: add a NavTarget with the id "Bed" to this object (and to the house door outside) so the arrow finds it.
public class Bed : MonoBehaviour
{
    [GameText] public string promptText = "[E] Sleep";

    [Tooltip("Shown when sleeping isn't possible (story mode during the day). Empty = nothing.")]
    [GameText] public string idleLabel = "Bed";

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

    void Update()
    {
        if (!playerNear) return;

        bool busy = InteractionState.IsInteracting;
        bool story = TimeManager.Instance != null && TimeManager.Instance.AwaitingSleep;
        bool clock = WorldClock.IsActive;
        bool usable = story || clock;
        int priority = WantsSleep ? 100 : 0;

        if (busy) SetPrompt(null, false, 0);
        else if (usable) SetPrompt(promptText, false, priority);
        else SetPrompt(idleLabel, true, priority);

        if (busy || !usable) return;

        var k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this))
        {
            bool slept = story ? TimeManager.Instance.Sleep() : WorldClock.Instance.TrySleep();
            if (slept) SetPrompt(null, false, 0);
        }
    }

    bool WantsSleep =>
        (WorldClock.IsActive && WorldClock.Instance != null && WorldClock.Instance.WantsBed) ||
        (TimeManager.Instance != null && TimeManager.Instance.AwaitingSleep);

    void SetPrompt(string text, bool asLabel, int priority)
    {
        if (string.IsNullOrEmpty(text)) text = null;
        if (text == null)
            InteractionPrompt.Hide(this);
        else if (asLabel)
            InteractionPrompt.ShowLabel(text, this, transform, priority);
        else
            InteractionPrompt.Show(text, this, transform, priority);
    }
}

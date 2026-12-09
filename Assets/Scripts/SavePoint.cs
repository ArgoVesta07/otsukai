using UnityEngine;
using UnityEngine.InputSystem;

// A checkpoint the player can use to save (bed, desk, ...). Only works in story mode.
// Needs a Collider2D with Is Trigger ticked. Results are shown with a Toast pop-up.
public class SavePoint : MonoBehaviour
{
    [GameText] public string promptText = "[E] Save";
    [GameText] public string savedText = "Game saved";
    [GameText] public string blockedText = "Can't save during an errand";
    [GameText] public string failedText = "Save failed";

    [Tooltip("Off = saving is only allowed when no errand is running.")]
    public bool allowDuringErrand = false;

    bool playerNear;

    static bool InStory => TimeManager.Instance != null && TimeManager.Instance.InStory;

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
            SetPrompt(false);
        }
    }

    void Update()
    {
        if (!playerNear) return;

        SetPrompt(InStory && !InteractionState.IsInteracting);

        if (!InStory) return;
        if (InteractionState.IsInteracting) return;

        var k = Keyboard.current;
        if (k == null || !k.eKey.wasPressedThisFrame || !InteractionState.TryUseInteract(this)) return;

        QuestManager quest = QuestManager.Instance;
        bool errandRunning = quest != null && quest.Active.Count > 0;

        if (errandRunning && !allowDuringErrand)
        {
            Toast.Show(Loc.T(blockedText));
            return;
        }

        Toast.Show(Loc.T(SaveSystem.Save() ? savedText : failedText));
    }

    // Updates this save point's prompt candidate without affecting nearby interactables.
    void SetPrompt(bool show)
    {
        if (show) InteractionPrompt.Show(promptText, this, transform);
        else InteractionPrompt.Hide(this);
    }

    void OnDisable()
    {
        playerNear = false;
        SetPrompt(false);
    }
}
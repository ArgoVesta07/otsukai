using UnityEngine;
using UnityEngine.InputSystem;

// Takes the player to another scene. Where they appear: the NavTarget named Spawn At Target in that scene
// (e.g. "Entrance" inside a building, or the building's id like "Supermarket" in town) plus Spawn Offset,
// so moving a building or a room needs no new numbers. Spawn Position is only used when no target is set or found.
public class Door : MonoBehaviour
{
    [Tooltip("Ticked = no scene change: a short fade and the player moves to Spawn At Target in this scene " +
             "(rooms built inside the town scene). The camera takes the bounds of the RoomArea around the target.")]
    public bool stayInScene;

    public string sceneToLoad;

    [Tooltip("NavTarget id in the scene being loaded where the player appears, e.g. \"Entrance\" or \"Supermarket\".")]
    public string spawnAtTarget;

    [Tooltip("Added to the target's position, e.g. (0, -1) = one tile in front of a door in town.")]
    public Vector2 spawnOffset = Vector2.zero;

    [Tooltip("Fallback when Spawn At Target is empty or not found in the loaded scene.")]
    public Vector3 spawnPosition;
    public Vector2 promptOffset = new Vector2(0f, 1.2f); // how far above the object
    [GameText] public string promptText = "[E] Enter";   // NEW

    [Tooltip("Name of the place shown above the prompt, e.g. \"Flower Shop\". Empty = only the prompt.")]
    [GameText] public string placeName;

    [Tooltip("Shown instead of entering while an incident closes this place (doors to \"<id>/In\").")]
    [GameText] public string closedText = "Closed for now.";

    [Tooltip("Shown when the player tries to leave a shop with unpaid items.")]
    [GameText] public string payFirstText = "Please pay at the register first.";

    // A room exit to "<id>/Out" stays shut while the bag holds unpaid items from shop <id>
    bool Unpaid
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            if (!stayInScene || spawnAtTarget == null || !spawnAtTarget.EndsWith("/Out") ||
                quest == null || quest.Inventory == null) return false;
            return quest.Inventory.UnpaidIn(spawnAtTarget.Substring(0, spawnAtTarget.Length - 4)) > 0;
        }
    }

    // A town door to "<id>/In" is closed while an incident closes <id> (e.g. ClosedKonbini)
    bool Closed => stayInScene && spawnAtTarget != null && spawnAtTarget.EndsWith("/In") &&
                   IncidentManager.IsClosed(spawnAtTarget.Substring(0, spawnAtTarget.Length - 3));

    string PromptLine
    {
        get
        {
            string line = Closed ? closedText : promptText;
            return string.IsNullOrEmpty(placeName) ? line : Loc.T(placeName) + "\n" + Loc.T(line);
        }
    }

    private bool playerNear;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = true;
            InteractionPrompt.Show(PromptLine, this, transform, PromptPriority);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNear = false;
            InteractionPrompt.Hide(this);
        }
    }

    void Update()
    {
        if (!playerNear) return;
        if (InteractionState.IsInteracting)
        {
            InteractionPrompt.Hide(this);
            return;
        }

        InteractionPrompt.Show(PromptLine, this, transform, PromptPriority);
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this))
        {
            InteractionPrompt.Hide(this);

            if (Closed)
            {
                Toast.Show(Loc.T(closedText));
                return;
            }

            if (Unpaid)
            {
                Toast.Show(Loc.T(payFirstText));
                return;
            }

            if (SceneTransition.Instance != null)
            {
                if (stayInScene) SceneTransition.Instance.MoveInScene(spawnAtTarget, spawnOffset, spawnPosition);
                else SceneTransition.Instance.GoToScene(sceneToLoad, spawnAtTarget, spawnOffset, spawnPosition);
            }
            else
            {
                Debug.LogWarning("SceneTransitionManager was not found!");
            }
        }
    }

    int PromptPriority
    {
        get
        {
            QuestManager quest = QuestManager.Instance;
            if (quest == null || string.IsNullOrEmpty(spawnAtTarget)) return 0;

            int slash = spawnAtTarget.IndexOf('/');
            string targetId = slash > 0 ? spawnAtTarget.Substring(0, slash) : spawnAtTarget;
            return quest.IsCurrentTarget(targetId) ? 100 : 0;
        }
    }

    void OnDisable()
    {
        playerNear = false;
        InteractionPrompt.Hide(this);
    }
}
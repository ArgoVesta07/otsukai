using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Something on the ground the player picks up with E (a spilled orange, an item the crow dropped). The script that
// spawns it sets Picked; the prompt shows while the player stands within Radius.
public class Pickup : MonoBehaviour
{
    [GameText] public string promptText = "[E] Pick up";
    public float radius = 0.9f;

    [NonSerialized] public Action<Pickup> picked;

    bool shown;

    void OnDisable() => SetShown(false);

    void Update()
    {
        PlayerMovement player = PlayerMovement.Current;
        bool near = player != null && !InteractionState.IsInteracting &&
                    Vector2.Distance(player.transform.position, transform.position) <= radius;
        SetShown(near);
        if (!near) return;

        Keyboard k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this)) picked?.Invoke(this);
    }

    void SetShown(bool show)
    {
        if (show) InteractionPrompt.Show(promptText, this, transform, 50);
        else if (shown) InteractionPrompt.Hide(this);
        shown = show;
    }
}

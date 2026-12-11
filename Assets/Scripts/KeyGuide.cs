using UnityEngine;

// The key guide at the bottom of the HUD (built by Build HUD v2). Fades out while the dialog box is open,
// because the box sits in the same place.
public class KeyGuide : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] float fadeSeconds = 0.15f;

    void Update()
    {
        if (group == null) return;
        float target = DialogBox.IsOpen ? 0f : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeSeconds));
    }
}

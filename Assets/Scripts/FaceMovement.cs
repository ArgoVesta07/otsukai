using UnityEngine;

// Flips the sprites under this object toward the way it moves left / right (side-view animals: the dog, the pet,
// the cat). Added by Place Family (pets), Place Loose Dog and Place Ambient People (animals).
public class FaceMovement : MonoBehaviour
{
    [Tooltip("The sprite as drawn looks right. Off = it looks left (all animal sprites now).")]
    public bool spriteFacesRight;
    [Tooltip("Ignore sideways moves smaller than this (tiles per frame), so it doesn't flicker walking up or down.")]
    public float deadZone = 0.002f;

    SpriteRenderer[] renderers;
    Vector3 last;

    void OnEnable()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        last = transform.position;
    }

    void LateUpdate()
    {
        float dx = transform.position.x - last.x;
        last = transform.position;
        if (Mathf.Abs(dx) < deadZone) return;
        bool flip = (dx > 0f) != spriteFacesRight;   // moving right with a left-looking sprite: flip
        foreach (SpriteRenderer r in renderers) if (r != null) r.flipX = flip;
    }
}

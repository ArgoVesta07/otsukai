using UnityEngine;

/// <summary>Fades a roof sprite (child SpriteRenderer) while the player stands under it, so the lane stays readable.</summary>
public class RoofFade : MonoBehaviour
{
    [Range(0f, 1f)] public float insideAlpha = 0.3f;
    [Range(0f, 1f)] public float outsideAlpha = 1f;
    [Tooltip("Alpha change per second.")] public float fadeSpeed = 3f;
    [Tooltip("How far (tiles) the roof is drawn above the ground it covers; the player is 'under' it on that ground.")]
    public float height = 3.2f;

    SpriteRenderer sr;

    void Awake() => sr = GetComponentInChildren<SpriteRenderer>();

    void Update()
    {
        if (sr == null) return;
        PlayerMovement p = PlayerMovement.Current;
        Bounds b = sr.bounds;
        Vector3 pos = p != null ? p.transform.position : Vector3.zero;
        bool inside = p != null && pos.x >= b.min.x && pos.x <= b.max.x && pos.y >= b.min.y - height && pos.y <= b.max.y - height;
        Color c = sr.color;
        c.a = Mathf.MoveTowards(c.a, inside ? insideAlpha : outsideAlpha, fadeSpeed * Time.deltaTime);
        sr.color = c;
    }
}

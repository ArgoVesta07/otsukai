using UnityEngine;

/// <summary>Fades a roof sprite (child SpriteRenderer) while the player stands under it, so the lane stays readable.</summary>
public class RoofFade : MonoBehaviour
{
    [Range(0f, 1f)] public float insideAlpha = 0.3f;
    [Range(0f, 1f)] public float outsideAlpha = 1f;
    [Tooltip("Alpha change per second.")] public float fadeSpeed = 3f;

    SpriteRenderer sr;

    void Awake() => sr = GetComponentInChildren<SpriteRenderer>();

    void Update()
    {
        if (sr == null) return;
        PlayerMovement p = PlayerMovement.Current;
        Bounds b = sr.bounds;
        bool inside = p != null && b.Contains(new Vector3(p.transform.position.x, p.transform.position.y, b.center.z));
        Color c = sr.color;
        c.a = Mathf.MoveTowards(c.a, inside ? insideAlpha : outsideAlpha, fadeSpeed * Time.deltaTime);
        sr.color = c;
    }
}

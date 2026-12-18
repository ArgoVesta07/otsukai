using UnityEngine;

/// <summary>
/// Roof over a walkway (child SpriteRenderer, drawn lifted above the ground it covers). Fades while the player walks
/// under it, and cuts a round see-through hole (a SpriteMask made at start) where the roof hides the player.
/// </summary>
public class RoofFade : MonoBehaviour
{
    [Range(0f, 1f)] public float insideAlpha = 0.3f;
    [Range(0f, 1f)] public float outsideAlpha = 1f;
    [Tooltip("Alpha change per second.")] public float fadeSpeed = 3f;
    [Tooltip("How far (tiles) the roof is drawn above the ground it covers; the player is 'under' it on that ground.")]
    public float height = 3.2f;
    [Tooltip("Radius (tiles) of the see-through hole round the player; 0 = no hole.")]
    public float holeRadius = 1.75f;
    [Tooltip("Player sprite height (tiles): the hole opens when the player's sprite overlaps the roof.")]
    public float playerHeight = 2f;
    [Tooltip("Pixels per unit of the hole (match the sprites).")] public int pixelsPerUnit = 32;

    SpriteRenderer sr;
    SpriteMask hole;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null || holeRadius <= 0f) return;
        sr.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        GameObject go = new GameObject("SeeThroughHole");
        go.transform.SetParent(transform, false);   // inside the roof's Sorting Group, so it only cuts this roof
        hole = go.AddComponent<SpriteMask>();
        hole.sprite = MakeHole(holeRadius, pixelsPerUnit);
        hole.enabled = false;
    }

    void Update()
    {
        if (sr == null) return;
        PlayerMovement p = PlayerMovement.Current;
        Bounds b = sr.bounds;
        Vector3 pos = p != null ? p.transform.position : Vector3.zero;
        bool overX = p != null && pos.x >= b.min.x && pos.x <= b.max.x;
        bool under = overX && pos.y >= b.min.y - height && pos.y <= b.max.y - height;
        Color c = sr.color;
        c.a = Mathf.MoveTowards(c.a, under ? insideAlpha : outsideAlpha, fadeSpeed * Time.deltaTime);
        sr.color = c;

        if (hole == null) return;
        hole.enabled = overX && pos.y + playerHeight > b.min.y && pos.y < b.max.y;
        if (hole.enabled) hole.transform.position = new Vector3(pos.x, pos.y + playerHeight / 2f, hole.transform.position.z);
    }

    /// <summary>Round mask with a 2 px checker rim (pixel-art soft edge); centre pivot.</summary>
    static Sprite MakeHole(float radiusTiles, int ppu)
    {
        int r = Mathf.CeilToInt(radiusTiles * ppu) + 2, size = r * 2;
        var tex = new Texture2D(size, size, TextureFormat.Alpha8, false) { filterMode = FilterMode.Point };
        var px = new Color32[size * size];
        float rad = radiusTiles * ppu;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                bool on = d < rad - 4f || (d < rad + 2f && ((x / 2 + y / 2) % 2 == 0));
                px[y * size + x] = new Color32(255, 255, 255, (byte)(on ? 255 : 0));
            }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), ppu);
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Round minimap in the HUD: a second camera looks down on the town around the player and draws into a texture
// shown on the RawImage, so the map needs no art of its own and follows every change to the town.
// The pin marks where the HUD arrow points (GameHud.Goal), pushed to the rim when the goal is off the map.
// Hidden inside rooms (RoomArea). Built by Otsukai > UI > Build HUD v2; sizes and colours live on the UI objects.
public class MinimapHud : MonoBehaviour
{
    [SerializeField] GameObject frame;     // the round frame with the map in it; hidden inside rooms
    [SerializeField] RawImage view;
    [SerializeField] RectTransform pin;
    [SerializeField] TMP_Text label;    // optional line under the map
    [Tooltip("{0} = meters to the goal")]
    [GameText] [SerializeField] string labelFormat = "{0} m to go";
    [Tooltip("Meters (tiles) from the player to the rim of the map.")]
    [SerializeField] float radiusMeters = 12f;
    [SerializeField] int textureSize = 512;
    [SerializeField] Color background = new Color(0.53f, 0.73f, 0.43f);
    [Tooltip("Layers the map camera draws (keep the town and the people, leave out UI).")]
    [SerializeField] LayerMask layers = ~(1 << 5);

    Camera cam;
    RenderTexture texture;

    void Awake()
    {
        // Drawn larger than shown and smoothed when shrunk (mipmaps), so the pixel art doesn't flicker on the map
        texture = new RenderTexture(textureSize, textureSize, 16) { useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear };
        cam = new GameObject("MinimapCamera").AddComponent<Camera>();
        cam.transform.SetParent(transform, false);   // goes with the HUD (DontDestroyOnLoad)
        cam.orthographic = true;
        cam.orthographicSize = radiusMeters;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = background;
        cam.cullingMask = layers;
        cam.targetTexture = texture;
        cam.depth = -10;
        if (view != null) view.texture = texture;
    }

    void OnDestroy()
    {
        if (texture != null) texture.Release();
    }

    void LateUpdate()
    {
        PlayerMovement player = PlayerMovement.Current;
        bool show = player != null && RoomArea.At(player.transform.position) == null;
        if (frame != null && frame.activeSelf != show) frame.SetActive(show);
        cam.enabled = show;
        if (!show) return;

        Vector3 p = player.transform.position;
        cam.transform.position = new Vector3(p.x, p.y, p.z - 20f);

        if (pin == null || view == null) return;
        bool hasGoal = GameHud.HasGoal;
        if (pin.gameObject.activeSelf != hasGoal) pin.gameObject.SetActive(hasGoal);
        if (label != null && label.transform.parent.gameObject.activeSelf != hasGoal) label.transform.parent.gameObject.SetActive(hasGoal);
        if (!hasGoal) return;
        if (label != null)
        {
            string text = Loc.F(labelFormat, Mathf.RoundToInt(((Vector2)(GameHud.Goal - p)).magnitude));
            if (label.text != text) label.text = text;
        }

        float rimPixels = view.rectTransform.rect.width * 0.5f;
        pin.anchoredPosition = PinOffset(GameHud.Goal - p, radiusMeters, rimPixels, pin.rect.width * 0.5f);
    }

    // World offset (meters) -> pixels from the map centre, kept inside the rim
    public static Vector2 PinOffset(Vector2 offsetMeters, float radiusMeters, float rimPixels, float pinRadius)
    {
        Vector2 px = offsetMeters / radiusMeters * rimPixels;
        return Vector2.ClampMagnitude(px, Mathf.Max(0f, rimPixels - pinRadius));
    }
}

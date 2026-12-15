using UnityEngine;
using UnityEngine.Rendering.Universal;

// On the Global Light 2D: colours the town by the clock (morning, noon, evening, night blend smoothly)
// and switches to the indoor light while the player is inside a room. Without a running clock it leaves the light alone.
[RequireComponent(typeof(Light2D))]
public class TimeOfDayLight : MonoBehaviour
{
    [Tooltip("Outdoor light colour over the day: left = 0:00, right = 24:00.")]
    public Gradient outdoorColor = DefaultColor();

    [Tooltip("Outdoor brightness over the day, x = hour 0–24.")]
    public AnimationCurve outdoorIntensity = new AnimationCurve(
        new Keyframe(0f, 0.45f), new Keyframe(5.5f, 0.45f), new Keyframe(7f, 0.9f), new Keyframe(12f, 1f),
        new Keyframe(17f, 0.9f), new Keyframe(19f, 0.5f), new Keyframe(24f, 0.45f));

    [Header("Inside rooms")]
    public Color indoorColor = Color.white;
    public float indoorIntensity = 1f;

    [Tooltip("Lamp light inside rooms during the lamp hours.")]
    public Color indoorLampColor = new Color(1f, 0.92f, 0.78f);
    public float indoorLampIntensity = 0.9f;

    [Tooltip("Hours when the rooms use lamp light. (18, 6) wraps past midnight.")]
    public Vector2[] lampHours = { new Vector2(18f, 6f) };

    [Tooltip("Seconds to ease to a new light (entering a room, waking up).")]
    public float blendSeconds = 1f;

    Light2D globalLight;

    void Awake() => globalLight = GetComponent<Light2D>();

    void LateUpdate()
    {
        if (!WorldClock.IsActive || globalLight == null) return;

        float hour = WorldClock.Instance.Clock / 60f % 24f;
        Color color;
        float intensity;

        GameObject player = PlayerMovement.FindPlayer();
        if (player != null && RoomArea.At(player.transform.position) != null)
        {
            bool lamps = AmbientHours.IsOut(lampHours, hour);
            color = lamps ? indoorLampColor : indoorColor;
            intensity = lamps ? indoorLampIntensity : indoorIntensity;
        }
        else
        {
            color = outdoorColor.Evaluate(hour / 24f);
            intensity = outdoorIntensity.Evaluate(hour);
        }

        float t = blendSeconds > 0f ? Mathf.Clamp01(Time.deltaTime / blendSeconds * 3f) : 1f;   // ~95% there after blendSeconds
        globalLight.color = Color.Lerp(globalLight.color, color, t);
        globalLight.intensity = Mathf.Lerp(globalLight.intensity, intensity, t);
    }

    static Gradient DefaultColor()
    {
        Color night = new Color(0.35f, 0.4f, 0.7f);
        Gradient g = new Gradient();
        g.SetKeys(new[]
        {
            new GradientColorKey(night, 0f),
            new GradientColorKey(night, 5.5f / 24f),
            new GradientColorKey(new Color(1f, 0.85f, 0.8f), 6.5f / 24f),    // dawn
            new GradientColorKey(new Color(0.95f, 0.97f, 1f), 9f / 24f),     // morning
            new GradientColorKey(new Color(1f, 0.96f, 0.88f), 15f / 24f),    // afternoon
            new GradientColorKey(new Color(1f, 0.7f, 0.45f), 17.3f / 24f),   // evening
            new GradientColorKey(new Color(0.5f, 0.48f, 0.78f), 18.7f / 24f),// dusk
            new GradientColorKey(night, 1f),
        }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return g;
    }
}

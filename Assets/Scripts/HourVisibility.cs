using UnityEngine;

// Shows its children only at certain hours and/or while a place is open or closed: rolling shutters on closed shops,
// lit shop fronts and street lamps at night, festival decoration. Placed by Otsukai > Town > Place Night Decor.
public class HourVisibility : MonoBehaviour
{
    [Tooltip("Hours the children show, e.g. (18, 22). (17.5, 6) wraps past midnight. Empty = any hour.")]
    public Vector2[] hours;

    [Tooltip("Id of a place with a town door (e.g. \"PostOffice\"). Empty = not tied to a place.")]
    public string placeId;

    [Tooltip("Ticked = show while that place is closed (a shutter). Unticked = while it is open (a lit shop front).")]
    public bool whileClosed;

    bool? shown;
    float nextCheck;

    void Update()
    {
        if (shown.HasValue && Time.time < nextCheck) return;
        nextCheck = Time.time + 0.5f;

        bool show = ShouldShow(WorldClock.IsActive ? WorldClock.Instance.Clock / 60f % 24f : 12f);
        if (shown == show) return;
        shown = show;
        foreach (Transform child in transform) child.gameObject.SetActive(show);
    }

    /// <summary>True when the children should show at this hour.</summary>
    public bool ShouldShow(float hour)
    {
        if (hours != null && hours.Length > 0 && !AmbientHours.IsOut(hours, hour)) return false;
        return string.IsNullOrEmpty(placeId) || Door.IsPlaceOpenAt(placeId, hour) != whileClosed;
    }
}

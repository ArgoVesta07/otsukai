using UnityEngine;

// On the "Ambient People" root: shows each child AmbientPerson only during its hours (game clock): EnterTown when
// they start, LeaveTown when they end (wanderers walk to a door first). Outside a running clock (main menu, story)
// everyone is shown. Checks once a second.
public class AmbientSchedule : MonoBehaviour
{
    [Tooltip("Seconds between checks.")]
    public float interval = 1f;

    float next;

    void Update()
    {
        if (Time.time < next) return;
        next = Time.time + interval;

        bool clock = WorldClock.IsActive;
        float hour = clock ? WorldClock.Instance.Clock / 60f : 0f;
        foreach (Transform child in transform)
        {
            AmbientPerson person = child.GetComponent<AmbientPerson>();
            if (person == null) continue;
            bool show = !clock || (AmbientHours.IsOut(person.hours, hour % 24f) && (!person.weekdaysOnly || WorldClock.IsWorkday) &&
                                     (!person.weekendsOnly || !WorldClock.IsWorkday));
            if (show && !child.gameObject.activeSelf) person.EnterTown();
            else if (!show && child.gameObject.activeSelf && !person.Leaving) person.LeaveTown();
        }
    }
}

using UnityEngine;

// Something in the scene that changes while an incident is active.
// Example: road block -> "Show While Active" = a barrier object with a collider.
// Example: shop busy  -> "Hide While Active" = the shelf's trigger, "Show While Active" = a "Closed" sign.
// Put this on an object that stays active (not on one of the objects it switches).
public class IncidentTarget : MonoBehaviour
{
    [Tooltip("Must match the Incident Id of the IncidentData asset.")]
    public string incidentId = "RoadClosed";

    public GameObject[] showWhileActive;
    public GameObject[] hideWhileActive;

    [Tooltip("Show only one of Show While Active, picked at random each time the incident starts " +
             "(e.g. road works at one of several spots).")]
    public bool pickOneAtRandom;

    bool wasOn;
    int picked = -1;

    void OnEnable()
    {
        IncidentManager.Changed += Apply;
        Apply();   // also correct after entering a scene while the incident is already running
    }

    void OnDisable()
    {
        IncidentManager.Changed -= Apply;
    }

    void Apply()
    {
        bool on = IncidentManager.IsActive(incidentId);
        if (on && !wasOn && showWhileActive != null && showWhileActive.Length > 0)
            picked = Random.Range(0, showWhileActive.Length);   // keep the same spot until the incident ends
        wasOn = on;

        if (showWhileActive != null)
        {
            for (int i = 0; i < showWhileActive.Length; i++)
            {
                GameObject go = showWhileActive[i];
                if (go != null) go.SetActive(on && (!pickOneAtRandom || i == picked));
            }
        }

        if (hideWhileActive != null)
        {
            foreach (GameObject go in hideWhileActive)
                if (go != null) go.SetActive(!on);
        }
    }
}

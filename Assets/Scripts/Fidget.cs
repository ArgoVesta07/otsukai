using UnityEngine;

// Drifts a little around one spot (a lost child shuffling in the crowd). Pauses while a Follower on the same object
// follows the player; afterwards it fidgets where it was left (next to the mother). Back at the start when re-enabled.
public class Fidget : MonoBehaviour
{
    public float radius = 2f;
    public float speed = 0.8f;
    public float pauseSeconds = 2f;

    Vector3 start;
    Vector2 anchor, goal;
    float wait;
    bool wasFollowing;
    Follower follower;

    void Awake()
    {
        start = transform.position;
        follower = GetComponent<Follower>();
    }

    void OnEnable()
    {
        transform.position = start;
        anchor = goal = start;
        wait = pauseSeconds;
        wasFollowing = false;
    }

    void Update()
    {
        if (follower != null && follower.IsFollowing) { wasFollowing = true; return; }
        if (wasFollowing) { wasFollowing = false; anchor = goal = transform.position; }
        if (wait > 0f) { wait -= Time.deltaTime; return; }

        Vector2 p = Vector2.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        transform.position = new Vector3(p.x, p.y, transform.position.z);
        if (p == goal)
        {
            goal = anchor + Random.insideUnitCircle * radius;
            wait = pauseSeconds;
        }
    }
}

using UnityEngine;

// One spilled orange (OrangeSpill incident). Rolls with its Rigidbody2D; the player picks it up by walking into it.
public class OrangePickup : MonoBehaviour
{
    [HideInInspector] public OrangeSpill spill;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (spill != null && other.GetComponent<PlayerMovement>() != null) spill.Collect(this);
    }
}

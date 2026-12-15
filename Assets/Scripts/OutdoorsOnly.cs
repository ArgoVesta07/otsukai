using UnityEngine;
using UnityEngine.UI;

// On a screen overlay that belongs to the town (the rain tint): hidden while the player is inside a room
// (RoomArea), shown again outside. Only switches the Graphic, so whoever turns the object on and off
// (IncidentTarget) keeps doing that.
[RequireComponent(typeof(Graphic))]
public class OutdoorsOnly : MonoBehaviour
{
    Graphic graphic;

    void Awake() => graphic = GetComponent<Graphic>();

    void LateUpdate()
    {
        PlayerMovement player = PlayerMovement.Current;
        graphic.enabled = player == null || RoomArea.At(player.transform.position) == null;
    }
}

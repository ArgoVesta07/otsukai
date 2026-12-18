using System.Collections.Generic;
using UnityEngine;

// Bookkeeping for Otsukai > Town > Place Trees, kept on "Town Trees" so it is saved and committed with the scene.
// Not used at runtime.
[AddComponentMenu("")]
public class TownTreesRecord : MonoBehaviour
{
    [Tooltip("CSV rows (Kind|X|Y) placed so far: a row placed once and then deleted by hand is never placed again.")]
    public List<string> placed = new List<string>();

    [Tooltip("Visuals still at the height the tool gave them, with that height: they follow a resized sprite.")]
    public List<Transform> autoVisuals = new List<Transform>();
    public List<float> autoY = new List<float>();
}

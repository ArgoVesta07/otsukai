using System;
using UnityEngine;

// The people who only make the town feel alive (walkers and standers): no errands, no marker, not saved.
// One asset (Assets/Data/AmbientPeople.asset); Otsukai > Town > Place Ambient People builds them into the scene.
// Design: design/ambient-people-v1.md
[CreateAssetMenu(menuName = "Otsukai/Ambient People", fileName = "AmbientPeople")]
public class AmbientPeopleData : ScriptableObject
{
    [Tooltip("NPC prefab every person is made from (talk = speech bubble with the lines).")]
    public GameObject npcPrefab;

    [Tooltip("Name of the scene object the people are placed under (rebuilt on every run).")]
    public string rootName = "Ambient People";

    public AmbientPersonEntry[] people;
}

[Serializable]
public class AmbientPersonEntry
{
    [Tooltip("Scene object name, e.g. Ambient_OfficeWorker. Not an errand id.")]
    public string id = "Ambient";

    [Tooltip("Name shown with the speech bubble.")]
    [GameText] public string displayName = "Passer-by";

    [Tooltip("Unity x, y (root = feet). One point = stands still (or the start when wandering); two or more = walks back and forth along them.")]
    public Vector2[] points;

    [Tooltip("Walk around town on the wander network (design/npc-wander-v1.md); the first point is only the start.")]
    public bool wander;

    [Tooltip("Favourite area while wandering (world rect: x, y = bottom-left). Zero size = the whole town.")]
    public Rect area;

    [Tooltip("Walking speed in tiles per second (player: 5).")]
    public float speed = 2f;

    [Tooltip("Hour ranges (game clock) when the person is out, e.g. (7, 9) and (14, 17). (22, 6) wraps past midnight. Empty = always.")]
    public Vector2[] hours;

    [Tooltip("Ticked = only on weekdays (school children, office workers); not on Saturday and Sunday.")]
    public bool weekdaysOnly;
    [Tooltip("Ticked = only on Saturday and Sunday (kids playing in the park, picnics, the morning market).")]
    public bool weekendsOnly;

    [Tooltip("Sprite for the Visual; empty = the prefab's sprite.")]
    public Sprite sprite;

    [Tooltip("Colour multiplied onto the sprite, so people with the same sprite look different.")]
    public Color tint = Color.white;

    [Tooltip("Lines said when the player talks to them (one at random).")]
    [GameText] [TextArea(1, 3)] public string[] lines;
}

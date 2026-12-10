using System;
using UnityEngine;

// The player's family at home (Assets/Data/Family.asset): small talk by time of day, sprites, and members that may
// still be missing from the scene (Dad). Otsukai > Town > Place Family applies it to the NPCs with these Ids, and
// makes a missing member from the NPC prefab. Edit here, then run the tool again.
[CreateAssetMenu(menuName = "Otsukai/Family", fileName = "Family")]
public class FamilyData : ScriptableObject
{
    [Tooltip("NPC prefab a missing family member is made from.")]
    public GameObject npcPrefab;

    public FamilyMember[] members;

    [Header("Moving around home")]
    [Tooltip("Roaming members go in and out of this home (its <id>/In and <id>/Out spawn points).")]
    public string homeId = "Home";
    [Tooltip("Other NPC ids that roam the home and go in and out like the family (no small talk or sprite change).")]
    public string[] alsoAtHome = { "Pet", "Sibling" };
    [Tooltip("NPC ids drawn from the side (animals): they turn toward where they walk (FaceMovement).")]
    public string[] animals = { "Pet" };
    [Tooltip("NPC ids that walk the streets near home (wander network inside Neighbour Area).")]
    public string[] neighbours = { "Neighbor" };
    [Tooltip("World rect the neighbours mostly walk in.")]
    public Rect neighbourArea = new Rect(-46f, -33f, 30f, 12f);
    public float neighbourSpeed = 1.6f;
}

[Serializable]
public class FamilyMember
{
    [Tooltip("NPC Target Id (and NavTarget id). Don't change it once in use.")]
    public string id = "Mom";

    [Tooltip("Name shown in the dialogue box and in {giver}. Only set on members the tool creates.")]
    [GameText] public string displayName = "Mom";

    [Tooltip("Make this NPC if the scene has none with this Id, next to Place Next To.")]
    public bool createIfMissing;

    [Tooltip("Id of the NPC the new one stands next to (same room).")]
    public string placeNextTo = "GrandMother";

    [Tooltip("Offset from Place Next To, in tiles.")]
    public Vector2 offset = new Vector2(2f, 0f);

    [Tooltip("Sprite for the Visual. Empty = Assets/Art/TempSprites/Temp_NPC_<Id>.png if it exists.")]
    public Sprite sprite;

    [Tooltip("Walk between random free spots in the room it is in, resting a while at each (AmbientPerson Roam). Stops while an errand needs it.")]
    public bool roam;

    [Tooltip("Small talk by time of day (classic and challenge, when there is nothing to do).")]
    public PhaseLines[] smallTalk;
}

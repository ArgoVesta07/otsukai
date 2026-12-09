using System;
using UnityEngine;

// The people who live in town and give requests ("!"), made as one asset (Assets/Data/Townspeople.asset).
// Otsukai > Town > Place Townspeople puts an NPC for each entry into the open scene, or updates the one that is
// already there (matched by Id). Edit the people here, then run the tool again.
[CreateAssetMenu(menuName = "Otsukai/Townspeople", fileName = "Townspeople")]
public class TownspeopleData : ScriptableObject
{
    [Tooltip("NPC prefab every townsperson is made from.")]
    public GameObject npcPrefab;

    [Tooltip("Name of the scene object the townspeople are placed under.")]
    public string rootName = "Townspeople";

    public Townsperson[] people;
}

[Serializable]
public class Townsperson
{
    [Tooltip("NPC Target Id and NavTarget id, used by errands (Allowed Givers) and saves. Don't change it once in use.")]
    public string id = "Townsperson";

    [Tooltip("Name shown in the dialogue box and in {giver}.")]
    [GameText] public string displayName = "Townsperson";

    [Tooltip("Where the NPC stands (Unity x, y; root = feet).")]
    public Vector2 position;

    [Tooltip("Sprite for the Visual (e.g. Assets/Art/TempSprites/Temp_NPC_<Id>). Empty = Temp_NPC_<Id> if it exists, else the prefab's sprite with Tint.")]
    public Sprite sprite;

    [Tooltip("Colour of the placeholder sprite (Visual) when no Sprite is set, so people can be told apart.")]
    public Color tint = Color.white;

    [Tooltip("Walk around town on the wander network (AmbientPerson Wander), mostly inside Area. Stops while it is the target of an errand step.")]
    public bool wander;

    [Tooltip("Favourite area while wandering (world rect: x, y = bottom-left). Zero size = the whole town.")]
    public Rect area;

    [Tooltip("Walking speed while wandering, tiles per second (player: 5).")]
    public float speed = 1.5f;

    [Tooltip("Small talk when there is nothing to do (speech bubble).")]
    [GameText] [TextArea(2, 4)] public string[] idleLines;
}

using System;
using UnityEngine;

// Which buildings get a room, with which layout. Made as an asset: Create > Otsukai > Interior Plan.
// Otsukai > Town > Build Interiors reads it and builds every room outside the town map.
[CreateAssetMenu(menuName = "Otsukai/Interior Plan", fileName = "InteriorPlan")]
public class InteriorPlan : ScriptableObject
{
    public enum Template { SmallShop, Store, Office, Library, Cafe, Laundry }

    [Serializable]
    public class Room
    {
        [Tooltip("Target Id of the building (from the town layout), e.g. \"Konbini\". Its errand steps happen at the counter inside.")]
        public string buildingId;

        [Tooltip("Shown above the [E] Enter prompt at the door in town.")]
        [GameText] public string placeName;

        public Template template;

        [Tooltip("Floor size in tiles (even width). 0 = the template's size.")]
        public Vector2Int size;

        [Tooltip("Item ids sold from the room's shelves, one per shelf in layout order (e.g. Egg, Milk, Bread). " +
                 "Each gets a ShopItem in front of its shelf.")]
        public string[] shelfItems;

        [Tooltip("Extra furniture for this room only, placed after the template's pieces (sprites from Assets/Art/Interior).")]
        public Furniture[] furniture;

        [Tooltip("The person behind the counter (cashier, receptionist). Empty name = nobody talks.")]
        public Staff staff;

        [Tooltip("Opening hours, e.g. (9, 21). (22, 6) wraps past midnight. Empty = always open. Copied onto the town door.")]
        public Vector2[] openHours;
    }

    [Serializable]
    public class Staff
    {
        [GameText] public string name;
        [Tooltip("Said first when the player uses the counter (an errand step or paying), before it happens.")]
        [GameText] public string[] greeting;
        [Tooltip("Said on E when there is nothing to do at the counter.")]
        [GameText] public string[] idleLines;
    }

    [Serializable]
    public class Furniture
    {
        public Sprite sprite;

        [Tooltip("Size in tiles (sprite pixels / PPU).")]
        public Vector2 size = new Vector2(2f, 2f);

        [Tooltip("Bottom-centre in tiles from the room origin (the middle of the bottom floor row, where the exit is).")]
        public Vector2 position;

        [Tooltip("Solid depth in tiles from the bottom (0 = walk through).")]
        public float solidDepth = 1f;
    }

    [Tooltip("Where the first room goes (far outside the town map), and the space between rooms.")]
    public Vector2 firstRoom = new Vector2(-40f, -60f);
    public Vector2 spacing = new Vector2(28f, 20f);
    public int roomsPerRow = 4;

    public Room[] rooms;

    [Tooltip("Staff for shop counters in rooms that are not in this list (the supermarket kept from its old scene).")]
    public Staff defaultStaff;
}

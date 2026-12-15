using UnityEditor;
using UnityEngine;

// Otsukai > Content > Create Festival Errands: the festival food items and the three festival-night errands, as
// assets in Assets/Data. An asset that already exists is left as it is (edit it in the Inspector), so re-running is
// safe. Then fills the errand and item libraries.
public static class FestivalErrandsCreator
{
    const string ItemFolder = "Assets/Data/Item/";
    const string ErrandFolder = "Assets/Data/Errands/";

    [MenuItem("Otsukai/Content/Create Festival Errands")]
    public static void Create()
    {
        int made = 0;
        made += Item("Takoyaki", "Takoyaki", "Octopus balls from a festival stall.");
        made += Item("Yakisoba", "Yakisoba", "Fried noodles from a festival stall.");
        made += Item("CottonCandy", "Cotton candy", "Fluffy and sweet.");
        made += Item("RingoAme", "Candy apple", "A red apple in shiny candy.");

        made += Errand("FestivalCandyApple", ErrandKind.Otsukai, new[] { "Mom" }, "Sibling",
            new[] { "There's a festival tonight. Can you take your sister? She wants a candy apple." },
            new ErrandStep
            {
                shortText = "Take your sister to the festival",
                detailText = "Your sister wants a candy apple. Buy one at a stall.",
                navTargetId = "Festival",
                shoppingList = new[] { new ItemAmount { itemId = "RingoAme", amount = 1 } },
                doneSpeaker = "Sister",
                doneLines = new[] { "Yay! A candy apple!", "It's so pretty... thank you!" },
            },
            new ErrandStep
            {
                shortText = "Walk your sister home",
                targetId = "Home",
                arriveDistance = 2.5f,
                doneSpeaker = "Sister",
                doneLines = new[] { "That was fun! Let's go again next time." },
            });

        made += Errand("FestivalYakisoba", ErrandKind.Otsukai, new[] { "Mom" }, null,
            new[] { "Could you buy two yakisoba at the festival? That's dinner tonight." },
            new ErrandStep
            {
                shortText = "Buy yakisoba at the festival",
                detailText = "Two portions from a festival stall.",
                navTargetId = "Festival",
                shoppingList = new[] { new ItemAmount { itemId = "Yakisoba", amount = 2 } },
            },
            new ErrandStep
            {
                shortText = "Bring the yakisoba to {giver}",
                targetId = "Giver",
                requiredItems = new[] { new ItemAmount { itemId = "Yakisoba", amount = 2 } },
                doneSpeaker = "{giver}",
                doneLines = new[] { "Thank you! Festival food for dinner tonight." },
            });

        made += Errand("FestivalLostChild", ErrandKind.Request, null, null,
            new[] { "A little kid got lost in the festival crowd! Could you help find them?" },
            new ErrandStep
            {
                shortText = "Find the lost child at the festival",
                detailText = "Look around the stalls and the crowd.",
                targetId = "LostChild",
                navTargetId = "FestivalLostArea",
                doneSpeaker = "Child",
                doneLines = new[] { "Mama... where's mama?", "(You take the child's hand.)" },
            },
            new ErrandStep
            {
                shortText = "Take the child to their mother",
                targetId = "LostChildParent",
                navTargetId = "Festival",
                doneSpeaker = "Mother",
                doneLines = new[] { "Oh, thank goodness! Thank you so much!" },
            });

        AssetDatabase.SaveAssets();
        LibraryFiller.Fill();
        Debug.Log("Festival errands: " + made + " new assets (existing ones were kept). Save the scene (Ctrl+S).");
    }

    static int Item(string id, string name, string description)
    {
        string path = ItemFolder + id + ".asset";
        if (AssetDatabase.LoadAssetAtPath<ItemData>(path) != null) return 0;
        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.itemId = id;
        item.displayName = name;
        item.description = description;
        AssetDatabase.CreateAsset(item, path);
        return 1;
    }

    static int Errand(string id, ErrandKind kind, string[] givers, string companion, string[] offerLines, params ErrandStep[] steps)
    {
        string path = ErrandFolder + id + ".asset";
        if (AssetDatabase.LoadAssetAtPath<ErrandData>(path) != null) return 0;
        ErrandData e = ScriptableObject.CreateInstance<ErrandData>();
        e.errandId = id;
        e.kind = kind;
        e.steps = steps;
        e.allowedGivers = givers;
        e.companionId = companion;
        e.offerLines = offerLines;
        e.festivalOnly = true;
        e.allowAtNight = true;
        e.earliestHour = 18f;
        e.latestHour = 21.5f;
        e.offerInClassic = true;
        e.classicWeight = 3f;
        e.allowInChallenge = true;
        e.weight = 3f;
        e.challengeDeadlineMinutes = 60f;
        e.challengeScore = 150;
        AssetDatabase.CreateAsset(e, path);
        return 1;
    }
}

using System;
using UnityEditor;
using UnityEngine;

// Otsukai > Content > Create Festival Errands: the festival food items and the three festival-night errands.
// Otsukai > Content > Create Temple Errands: ohagi + omamori and the three errands at Raikyu-ji temple (spot "Temple").
// Otsukai > Content > Create Train Delay Incident: TrainDelay (late trains, crossings closed longer; Challenge + Classic).
// Assets go to Assets/Data. An asset that already exists is left as it is (edit it in the Inspector), so re-running
// is safe. Then fills the errand and item libraries.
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
            new[] { "There's a festival tonight. Can you take your sister? She wants a candy apple." }, null,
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

        made += Errand("FestivalYakisoba", ErrandKind.Otsukai, new[] { "Mom" }, null, null,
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

        // given by the mother herself (SpotErrandGiver on the festival centre), never by the Classic / Challenge rolls
        made += Errand("FestivalLostChild", ErrandKind.Request, null, "LostChild",
            new[] { "My little boy... we got separated in the crowd!", "Please, could you help me find him?" },
            e => e.offerInClassic = e.allowInChallenge = false,
            new ErrandStep
            {
                shortText = "Find the lost child at the festival",
                detailText = "Follow the arrow, then listen for crying.",
                targetId = "LostChild",
                navTargetId = "FestivalLostArea",
                nearRadius = 8f,
                nearHint = "You can hear crying somewhere near here...",
                companionStays = true,   // the child follows only once found
                doneSpeaker = "Child",
                doneLines = new[] { "Mama... where's mama?", "(You take the child's hand.)" },
            },
            new ErrandStep
            {
                shortText = "Take the child to their mother",
                targetId = "LostChildParent",
                navTargetId = "FestivalMother",
                doneSpeaker = "Mother",
                doneLines = new[] { "Oh, thank goodness! Thank you so much!" },
            });

        AssetDatabase.SaveAssets();
        LibraryFiller.Fill();
        Debug.Log("Festival errands: " + made + " new assets (existing ones were kept). Save the scene (Ctrl+S).");
    }

    [MenuItem("Otsukai/Content/Create Temple Errands")]
    public static void CreateTemple()
    {
        int made = 0;
        made += Item("Ohagi", "Ohagi", "Sweet rice balls in red bean paste, an offering for the temple.");
        made += Item("Omamori", "Omamori", "A small charm from the temple, for passing exams.");

        made += Errand("TempleOffering", ErrandKind.Otsukai, new[] { "GrandMother" }, null,
            new[] { "Could you take these ohagi to Raikyu-ji for me? My knees aren't what they were." },
            e => Day(e, 8f, 16f, 70f, new[] { new ItemAmount { itemId = "Ohagi", amount = 1 } }),
            new ErrandStep
            {
                shortText = "Take the ohagi to the temple",
                detailText = "Raikyu-ji, up north past the shotengai.",
                targetId = "Temple",
                requiredItem = "Ohagi",
                doneSpeaker = "Monk",
                doneLines = new[] { "Ah, from your grandmother? Please, place them at the altar.",
                                    "(You put your hands together for a moment.)" },
            },
            new ErrandStep
            {
                shortText = "Tell {giver} it's done",
                targetId = "Giver",
                doneSpeaker = "{giver}",
                doneLines = new[] { "Thank you, dear. That puts my heart at ease." },
            });

        made += Errand("TempleOmamori", ErrandKind.Otsukai, new[] { "Mom" }, null,
            new[] { "Your sister has a big test soon. Could you get her a charm at the temple?" },
            e => Day(e, 8f, 17f, 90f, null),
            new ErrandStep
            {
                shortText = "Get a charm at the temple",
                detailText = "Raikyu-ji, up north past the shotengai.",
                targetId = "Temple",
                rewardItem = "Omamori",
                doneSpeaker = "Monk",
                doneLines = new[] { "A charm for exams? Here you are. Good luck to her." },
            },
            new ErrandStep
            {
                shortText = "Give the charm to your sister",
                targetId = "Sibling",
                requiredItem = "Omamori",
                doneSpeaker = "Sister",
                doneLines = new[] { "A charm? For me? Thank you! I'll do my best!" },
            });

        made += Errand("TempleSweeping", ErrandKind.Request, new[] { "Kimura" }, null,
            new[] { "The temple asked for help sweeping the leaves this morning. Could you go in my place?" },
            e => Day(e, 6f, 10f, 70f, null),
            new ErrandStep
            {
                shortText = "Help sweep the temple grounds",
                detailText = "Raikyu-ji, up north past the shotengai.",
                targetId = "Temple",
                doneSpeaker = "Monk",
                doneLines = new[] { "Thank you for coming so early.", "(You sweep the fallen leaves into a pile together.)" },
            },
            new ErrandStep
            {
                shortText = "Tell {giver} it's done",
                targetId = "Giver",
                doneSpeaker = "{giver}",
                doneLines = new[] { "The temple must look lovely now. Thank you." },
            });

        AssetDatabase.SaveAssets();
        LibraryFiller.Fill();
        Debug.Log("Temple errands: " + made + " new assets (existing ones were kept). Save the scene (Ctrl+S).");
    }

    [MenuItem("Otsukai/Content/Create Train Delay Incident")]
    public static void CreateTrainDelay()
    {
        const string path = "Assets/Data/Incidents/TrainDelay.asset";
        if (AssetDatabase.LoadAssetAtPath<IncidentData>(path) != null) { Debug.Log("Train delay: " + path + " already exists."); return; }
        IncidentData d = ScriptableObject.CreateInstance<IncidentData>();
        d.incidentId = "TrainDelay";   // TrainSchedule.delayIncidentId: the crossings stay closed longer
        d.duration = 0f;
        d.endsAtPhaseChange = true;
        d.hours = new[] { new Vector2(6f, 21f) };
        d.startMessage = "Trains are running late. The crossings stay closed longer.";
        d.endMessage = "Trains are back on time.";
        d.minDay = 2;
        d.lightInClassic = true;
        AssetDatabase.CreateAsset(d, path);
        AssetDatabase.SaveAssets();
        Debug.Log("Train delay: " + path + " made. Run Otsukai > Town > Setup Once > Fill Incident Pool, then save the scene.");
    }

    // A day errand (not the festival): hours, Challenge deadline, items handed over at the start
    static void Day(ErrandData e, float from, float to, float deadline, ItemAmount[] startItems)
    {
        e.festivalOnly = false;
        e.allowAtNight = false;
        e.earliestHour = from;
        e.latestHour = to;
        e.challengeDeadlineMinutes = deadline;
        e.challengeScore = 120;
        e.classicWeight = 1f;
        e.weight = 1f;
        e.startItems = startItems;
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

    // Festival defaults (night, festival only); tweak changes them for other errands
    static int Errand(string id, ErrandKind kind, string[] givers, string companion, string[] offerLines,
                      Action<ErrandData> tweak, params ErrandStep[] steps)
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
        tweak?.Invoke(e);
        AssetDatabase.CreateAsset(e, path);
        return 1;
    }
}

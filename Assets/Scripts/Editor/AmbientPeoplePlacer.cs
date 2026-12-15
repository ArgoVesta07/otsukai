using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Ambient People: the decor people of Assets/Data/AmbientPeople.asset (design/ambient-people-v1.md)
// as NPC prefab instances under "Ambient People" (rebuilt on every run, so edit the asset, not the scene). Each one
// talks with a speech bubble, gives no errands and is not in NpcRegistry; AmbientPerson walks the route,
// AmbientSchedule on the root hides people outside their hours. Missing asset = made once with the default 16
// people, then edited in the Inspector; default people added in a later version (by id) are appended to an existing
// asset once, so delete one in the asset only together with its id staying gone from the defaults. Undo works.
public static class AmbientPeoplePlacer
{
    const string AssetPath = "Assets/Data/AmbientPeople.asset";
    const string PrefabPath = "Assets/Prefab/NPC.prefab";
    const string UndoName = "Place ambient people";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Ambient People")]
    static void Place()
    {
        AmbientPeopleData data = AssetDatabase.LoadAssetAtPath<AmbientPeopleData>(AssetPath);
        if (data == null) data = CreateDefault();
        else AddMissingDefaults(data);
        if (data.npcPrefab == null || data.npcPrefab.GetComponent<NPC>() == null)
        {
            Debug.LogWarning("Ambient people: set 'Npc Prefab' on " + AssetPath + " to a prefab with an NPC component.", data);
            return;
        }

        string rootName = string.IsNullOrEmpty(data.rootName) ? "Ambient People" : data.rootName;
        GameObject old = GameObject.Find(rootName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject root = new GameObject(rootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);
        root.AddComponent<AmbientSchedule>();

        int placed = 0;
        foreach (AmbientPersonEntry p in data.people ?? new AmbientPersonEntry[0])
        {
            if (p == null || p.points == null || p.points.Length == 0)
            {
                Debug.LogWarning("Ambient people: an entry has no points, skipped.", data);
                continue;
            }
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(data.npcPrefab, root.scene);
            go.transform.SetParent(root.transform, false);
            go.name = p.id;
            go.transform.position = p.points[0];

            NPC npc = go.GetComponent<NPC>();
            npc.npcName = p.displayName;
            npc.targetId = p.id;
            npc.givesErrands = false;
            npc.awayNavId = "";
            npc.otsukaiMarker = null;
            string[] lines = p.lines ?? new string[0];
            npc.classicIdleLines = (string[])lines.Clone();
            npc.dialogues = new[]
            {
                new DialogueEntry { note = "Ambient (Place Ambient People)", condition = ErrandCondition.Any,
                                    style = DialogueStyle.Bubble, lines = (string[])lines.Clone(), afterDialogue = NpcAction.None }
            };
            foreach (NavTarget nav in go.GetComponentsInChildren<NavTarget>(true)) Object.DestroyImmediate(nav);

            AmbientPerson walker = go.AddComponent<AmbientPerson>();
            walker.points = (Vector2[])p.points.Clone();
            walker.speed = p.speed;
            walker.hours = p.hours != null ? (Vector2[])p.hours.Clone() : new Vector2[0];
            walker.weekdaysOnly = p.weekdaysOnly;
            walker.weekendsOnly = p.weekendsOnly;
            walker.wander = p.wander;
            walker.area = p.area;

            if (p.sprite != null) TempSprites.Apply(go, p.sprite);
            Transform visual = go.transform.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : go.GetComponentInChildren<SpriteRenderer>(true);
            if (sr != null) sr.color = p.tint;
            // side-view animals look one way: turn them toward where they walk
            if (p.sprite != null && (p.sprite.name.Contains("Cat") || p.sprite.name.Contains("Dog"))) go.AddComponent<FaceMovement>();
            placed++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Ambient people: " + placed + " placed under '" + rootName + "' from " + AssetPath + ".");
    }

    /// <summary>Adds / updates the AmbientPerson on an NPC placed by another tool (townspeople, family), or removes
    /// it when that NPC should not move by itself.</summary>
    public static void SetMover(GameObject go, bool on, bool wander, bool roam, Rect area, float speed, string undoName)
    {
        AmbientPerson mover = go.GetComponent<AmbientPerson>();
        if (!on) { if (mover != null) Undo.DestroyObjectImmediate(mover); return; }
        if (mover == null) mover = Undo.AddComponent<AmbientPerson>(go);
        Undo.RecordObject(mover, undoName);
        mover.wander = wander;
        mover.roam = roam;
        mover.area = area;
        mover.speed = speed;
        mover.points = new[] { (Vector2)go.transform.position };
    }

    static AmbientPeopleData CreateDefault()
    {
        AmbientPeopleData data = ScriptableObject.CreateInstance<AmbientPeopleData>();
        data.npcPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        data.people = Defaults();
        AssetDatabase.CreateAsset(data, AssetPath);
        AssetDatabase.SaveAssets();
        Debug.Log("Ambient people: made " + AssetPath + " with the default people. Edit them there, then run the tool again.", data);
        return data;
    }

    static void AddMissingDefaults(AmbientPeopleData data)
    {
        var have = new HashSet<string>();
        foreach (AmbientPersonEntry p in data.people ?? new AmbientPersonEntry[0]) if (p != null) have.Add(p.id);
        var added = new List<AmbientPersonEntry>();
        foreach (AmbientPersonEntry p in Defaults()) if (!have.Contains(p.id)) added.Add(p);
        if (added.Count == 0) return;
        Undo.RecordObject(data, UndoName);
        var all = new List<AmbientPersonEntry>(data.people ?? new AmbientPersonEntry[0]);
        all.AddRange(added);
        data.people = all.ToArray();
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        Debug.Log("Ambient people: added " + added.Count + " new default people to " + AssetPath + ".", data);
    }

    // The people of design/ambient-people-v1.md and the wanderers of design/npc-wander-v1.md.
    static AmbientPersonEntry[] Defaults()
    {
        Sprite S(string file) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/TempSprites/Temp_" + file + ".png");
        AmbientPersonEntry E(string id, string name, string sprite, Color tint, float speed, Vector2[] hours, string[] lines, params Vector2[] points) =>
            new AmbientPersonEntry { id = "Ambient_" + id, displayName = name, sprite = S(sprite), tint = tint, speed = speed,
                                     hours = hours, lines = lines, points = points };
        Vector2[] H(params float[] h) { var r = new List<Vector2>(); for (int i = 0; i + 1 < h.Length; i += 2) r.Add(new Vector2(h[i], h[i + 1])); return r.ToArray(); }
        Vector2 V(float x, float y) => new Vector2(x, y);
        Color C(float r, float g, float b) => new Color(r, g, b);

        AmbientPersonEntry W(string id, string name, string sprite, Color tint, float speed, Rect area, Vector2[] hours, string line) =>
            new AmbientPersonEntry { id = "Ambient_" + id, displayName = name, sprite = S(sprite), tint = tint, speed = speed, wander = true,
                                     area = area, hours = hours, lines = new[] { line }, points = new[] { area.center } };
        Rect station = new Rect(-10, -14, 30, 10), shotengai = new Rect(-40, 0, 66, 6), minami = new Rect(-25, -22, 50, 6),
             kita = new Rect(-45, 8, 60, 12), samurai = new Rect(-45, 22, 90, 8), river = new Rect(-56, -35, 112, 8);
        return new[]
        {
            E("OfficeWorker", "Office worker", "NPC_Tanaka", C(.8f, .85f, 1f), 2.2f, H(7, 19), new[] { "Late again... the train was full." }, V(-2, -10.5f), V(-24, -10.5f)),
            E("Mother", "Mother", "NPC_Suzuki", C(1f, .9f, .85f), 1.8f, H(9, 17), new[] { "Eggs are cheap at the supermarket today." }, V(8, -19.5f), V(-22, -19.5f)),
            E("Schoolkids", "Schoolkid", "NPC_Sibling", C(.9f, 1f, .9f), 2.5f, H(7, 9, 14, 17), new[] { "Race you to the dagashiya!" }, V(5, -29.5f), V(35, -29.5f)),
            E("Jogger", "Jogger", "NPC_Ken", C(1f, .8f, .8f), 3f, H(6, 9, 16, 19), new[] { "Good morning! Nice day for a run." }, V(-50, -32), V(50, -32)),
            E("DogWalker", "Old man", "NPC_Kimura", C(.9f, .9f, 1f), 1.5f, H(7, 11, 15, 18), new[] { "Pochi loves this path." }, V(0, -32), V(-45, -32)),
            E("Shopper", "Shopper", "NPC_Yamada", C(1f, 1f, .85f), 1.8f, H(10, 19), new[] { "The croquettes at the butcher are the best." }, V(-14, 2.5f), V(8, 2.5f)),
            E("Student", "Student", "NPC_Ken", C(.85f, .85f, 1f), 2.2f, H(7, 9, 15, 18), new[] { "Exams next week... I'm not ready." }, V(-26, 10.5f), V(19, 10.5f)),
            E("Tourist", "Tourist", "NPC_Neighbor", C(1f, .95f, .8f), 1.6f, H(9, 16), new[] { "Is this the way to the castle?" }, V(-20, 25.5f), V(30, 25.5f)),
            E("BenchCouple", "Couple", "NPC_Yamada", C(1f, .85f, .95f), 0f, H(10, 20), new[] { "The fountain is nice in the evening." }, V(-27.5f, 15.5f)),
            E("Grandma", "Grandma", "NPC_GrandMother", C(.95f, .9f, 1f), 0f, H(8, 16), new[] { "My legs need a little rest." }, V(-46.5f, -15.5f)),
            E("VendingMan", "Man", "NPC_Dad", C(.85f, 1f, 1f), 0f, H(6, 22), new[] { "Hmm, hot or cold coffee..." }, V(2.5f, -6.5f)),
            E("TaxiDriver", "Taxi driver", "NPC_Tanaka", C(.8f, 1f, .85f), 0f, H(), new[] { "Need a taxi? Just kidding, you're too young." }, V(9, -11.5f)),
            E("Shopkeeper", "Shopkeeper", "NPC_Suzuki", C(.85f, 1f, .85f), 0f, H(8, 18), new[] { "Welcome! We have new tea leaves." }, V(20, 1.5f)),
            E("Farmer", "Farmer", "NPC_Kimura", C(1f, .95f, .75f), 0f, H(6, 17), new[] { "The radishes are almost ready." }, V(-49, 5)),
            E("Hanami", "Hanami group", "NPC_Neighbor", C(1f, .85f, .9f), 0f, H(10, 17), new[] { "Want a rice ball? Ha ha." }, V(-12, -26)),
            E("Cat", "Cat", "Cat", Color.white, 0f, H(), new[] { "Nyaa.", "Purr..." }, V(-31.5f, -23.5f)),
            // wanderers (design/npc-wander-v1.md): station / Naka-dori 5, shotengai 5, Minami-dori 3, Kita-dori 3, samurai 2, river 2
            W("Commuter", "Commuter", "NPC_Tanaka", C(.75f, .8f, .9f), 2.4f, station, H(6, 10, 16, 21), "The 8:12 train is always late."),
            W("Salaryman", "Office worker", "NPC_Dad", C(.85f, .85f, .85f), 2.2f, station, H(7, 20), "One more meeting today..."),
            W("StationGirl", "Student", "NPC_Yamada", C(.9f, .85f, 1f), 2f, station, H(7, 9, 15, 19), "I left my umbrella on the train again."),
            W("Traveller", "Traveller", "NPC_Neighbor", C(1f, .9f, .75f), 1.8f, station, H(9, 17), "Which bus goes to the castle?"),
            W("Grandpa2", "Old man", "NPC_Kimura", C(.85f, .95f, .85f), 1.6f, station, H(8, 16), "The station was wooden when I was young."),
            W("ShopperA", "Shopper", "NPC_Suzuki", C(1f, .8f, .8f), 1.8f, shotengai, H(10, 18), "The bakery smells so good."),
            W("ShopperB", "Shopper", "NPC_Mom", C(.8f, .9f, 1f), 1.9f, shotengai, H(9, 17), "Tomatoes are on sale at the greengrocer."),
            W("Teen", "Teenager", "NPC_Ken", C(1f, 1f, .8f), 2.3f, shotengai, H(15, 20), "Let's get crepes!"),
            W("Granny", "Old woman", "NPC_GrandMother", C(1f, .9f, .9f), 1.5f, shotengai, H(9, 15), "I come here every morning."),
            W("Delivery", "Delivery man", "NPC_Dad", C(.8f, 1f, .8f), 2.4f, shotengai, H(8, 18), "Excuse me, coming through!"),
            W("MinamiMom", "Mother", "NPC_Mom", C(1f, .95f, .8f), 1.9f, minami, H(9, 18), "Did I turn off the iron?"),
            W("MinamiKid", "Kid", "NPC_Sibling", C(.8f, .9f, 1f), 2.4f, minami, H(14, 18), "I got a hundred on my test!"),
            W("MinamiDad", "Father", "NPC_Dad", C(.95f, .85f, .8f), 2f, minami, H(17, 20), "Home at last."),
            W("KitaWorker", "Clerk", "NPC_Tanaka", C(.9f, .9f, 1f), 2.1f, kita, H(8, 18), "City Hall closes at five."),
            W("Reader", "Book lover", "NPC_Yamada", C(.85f, 1f, .95f), 1.7f, kita, H(9, 18), "The library got new books today."),
            W("PlazaKid", "Kid", "NPC_Sibling", C(1f, .85f, .85f), 2.5f, kita, H(14, 18), "Let's play by the fountain!"),
            W("Sightseer", "Tourist", "NPC_Neighbor", C(.9f, 1f, .9f), 1.6f, samurai, H(9, 17), "These old houses are beautiful."),
            W("Monk", "Monk", "NPC_Kimura", C(.7f, .7f, .7f), 1.4f, samurai, H(6, 18), "Good day to you."),
            W("Walker", "Walker", "NPC_Suzuki", C(.85f, .9f, 1f), 1.8f, river, H(6, 10, 15, 19), "The river is calm today."),
            W("Fisher", "Angler", "NPC_Kimura", C(.8f, .95f, 1f), 1.5f, river, H(5, 11), "No bites yet..."),
            // school clubs (layout v5): baseball on the diamond in front of the high schools, track club on Kita-dori
            E("BBPitcher", "Baseball club", "NPC_Ken", C(.95f, .95f, .95f), 0f, H(7, 8, 15, 18), new[] { "Watch my fastball!" }, V(42.5f, 5.5f)),
            E("BBBatter", "Baseball club", "NPC_Ken", C(.9f, .9f, 1f), 0f, H(7, 8, 15, 18), new[] { "Next one's going over the fence!" }, V(43.5f, 2.5f)),
            E("BBCatcher", "Baseball club", "NPC_Ken", C(.85f, .85f, .85f), 0f, H(7, 8, 15, 18), new[] { "Nice pitch!" }, V(41.5f, 2.5f)),
            E("BBFirst", "Baseball club", "NPC_Ken", C(.95f, .95f, .9f), 0f, H(7, 8, 15, 18), new[] { "Throw it here!" }, V(45.5f, 4.5f)),
            E("BBSecond", "Baseball club", "NPC_Ken", C(.9f, .95f, .95f), 0f, H(7, 8, 15, 18), new[] { "Two more laps after this..." }, V(42.5f, 7.5f)),
            E("BBThird", "Baseball club", "NPC_Ken", C(1f, .95f, .95f), 0f, H(7, 8, 15, 18), new[] { "Koshien is our dream!" }, V(39.5f, 4.5f)),
            E("BBLeft", "Baseball club", "NPC_Ken", C(.95f, 1f, .95f), 0f, H(7, 8, 15, 18), new[] { "Fly ball! I've got it!" }, V(33.5f, 6.5f)),
            E("BBRight", "Baseball club", "NPC_Ken", C(.9f, .9f, .95f), 0f, H(7, 8, 15, 18), new[] { "It's hot out here..." }, V(51.5f, 6.5f)),
            E("BBCoach", "Coach", "NPC_Dad", C(.8f, .8f, .9f), 0f, H(7, 8, 15, 18), new[] { "Keep your eye on the ball!" }, V(30.5f, 2.5f)),
            E("TrackA", "Track club", "NPC_Ken", C(1f, .75f, .75f), 3f, H(7, 8, 15, 18), new[] { "Fight! Fight!" }, V(0, 10.5f), V(52, 10.5f)),
            E("TrackB", "Track club", "NPC_Ken", C(.75f, .85f, 1f), 2.8f, H(7, 8, 15, 18), new[] { "One more lap!" }, V(52, 10f), V(0, 10f)),
        };
    }
}

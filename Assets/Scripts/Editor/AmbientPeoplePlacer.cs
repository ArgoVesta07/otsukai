using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Ambient People: the decor people of Assets/Data/AmbientPeople.asset (design/ambient-people-v1.md)
// as NPC prefab instances under "Ambient People" (rebuilt on every run, so edit the asset, not the scene). Each one
// talks with a speech bubble, gives no errands and is not in NpcRegistry; AmbientPerson walks the route,
// AmbientSchedule on the root hides people outside their hours. Missing asset = made once with the default 16
// people, then edited in the Inspector. Undo works.
public static class AmbientPeoplePlacer
{
    const string AssetPath = "Assets/Data/AmbientPeople.asset";
    const string PrefabPath = "Assets/Prefab/NPC.prefab";
    const string UndoName = "Place ambient people";

    [MenuItem("Otsukai/Town/Place Ambient People")]
    static void Place()
    {
        AmbientPeopleData data = AssetDatabase.LoadAssetAtPath<AmbientPeopleData>(AssetPath) ?? CreateDefault();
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

            if (p.sprite != null) TempSprites.Apply(go, p.sprite);
            Transform visual = go.transform.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : go.GetComponentInChildren<SpriteRenderer>(true);
            if (sr != null) sr.color = p.tint;
            placed++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Ambient people: " + placed + " placed under '" + rootName + "' from " + AssetPath + ".");
    }

    // The 16 people of design/ambient-people-v1.md, written once into a new asset.
    static AmbientPeopleData CreateDefault()
    {
        Sprite S(string file) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/TempSprites/Temp_" + file + ".png");
        AmbientPersonEntry E(string id, string name, string sprite, Color tint, float speed, Vector2[] hours, string[] lines, params Vector2[] points) =>
            new AmbientPersonEntry { id = "Ambient_" + id, displayName = name, sprite = S(sprite), tint = tint, speed = speed,
                                     hours = hours, lines = lines, points = points };
        Vector2[] H(params float[] h) { var r = new List<Vector2>(); for (int i = 0; i + 1 < h.Length; i += 2) r.Add(new Vector2(h[i], h[i + 1])); return r.ToArray(); }
        Vector2 V(float x, float y) => new Vector2(x, y);
        Color C(float r, float g, float b) => new Color(r, g, b);

        AmbientPeopleData data = ScriptableObject.CreateInstance<AmbientPeopleData>();
        data.npcPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        data.people = new[]
        {
            E("OfficeWorker", "Office worker", "NPC_Tanaka", C(.8f, .85f, 1f), 2.2f, H(7, 19), new[] { "Late again... the train was full." }, V(-2, -10.5f), V(-24, -10.5f)),
            E("Mother", "Mother", "NPC_Suzuki", C(1f, .9f, .85f), 1.8f, H(9, 17), new[] { "Eggs are cheap at the supermarket today." }, V(8, -19.5f), V(-22, -19.5f)),
            E("Schoolkids", "Schoolkid", "NPC_Sibling", C(.9f, 1f, .9f), 2.5f, H(7, 9, 14, 17), new[] { "Race you to the dagashiya!" }, V(-12, -29.5f), V(5, -29.5f)),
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
            E("Hanami", "Hanami group", "NPC_Neighbor", C(1f, .85f, .9f), 0f, H(10, 17), new[] { "Want a rice ball? Ha ha." }, V(36, -26)),
            E("Cat", "Cat", "Cat", Color.white, 0f, H(), new[] { "Nyaa.", "Purr..." }, V(-31.5f, -23.5f)),
        };
        AssetDatabase.CreateAsset(data, AssetPath);
        AssetDatabase.SaveAssets();
        Debug.Log("Ambient people: made " + AssetPath + " with the default people. Edit them there, then run the tool again.", data);
        return data;
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Townspeople: one NPC per entry of the TownspeopleData asset (Assets/Data/Townspeople.asset),
// placed under the root object named in the asset ("Townspeople"). An NPC already under the root with the same
// Target Id is updated in place, so running it again never duplicates anyone. NPCs elsewhere (Mom, Neighbor) are
// not touched, and NPCs under the root that are no longer in the asset are only reported, not deleted.
// Each NPC gets: name, Target Id + NavTarget id = Id, Role Townsperson, Gives Errands, the idle lines (classic small
// talk and a bubble dialogue for the other modes) and its Sprite on the Visual (asset Sprite, else Temp_NPC_<Id>,
// else the Tint).
public static class TownspeoplePlacer
{
    const string DefaultAsset = "Assets/Data/Townspeople.asset";
    const string UndoName = "Place townspeople";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Townspeople")]
    static void Place()
    {
        TownspeopleData data = LoadData();
        if (data == null)
        {
            Debug.LogWarning("Townspeople: no TownspeopleData asset found (expected " + DefaultAsset + ").");
            return;
        }
        if (data.npcPrefab == null || data.npcPrefab.GetComponent<NPC>() == null)
        {
            Debug.LogWarning("Townspeople: set 'Npc Prefab' on " + AssetDatabase.GetAssetPath(data) +
                             " to a prefab with an NPC component.", data);
            return;
        }
        if (data.people == null || data.people.Length == 0)
        {
            Debug.LogWarning("Townspeople: the asset has no people.", data);
            return;
        }

        string rootName = string.IsNullOrEmpty(data.rootName) ? "Townspeople" : data.rootName;
        GameObject root = GameObject.Find(rootName);
        if (root == null)
        {
            root = new GameObject(rootName);
            Undo.RegisterCreatedObjectUndo(root, UndoName);
        }

        // NPCs already under the root, by Target Id
        Dictionary<string, NPC> existing = new Dictionary<string, NPC>();
        foreach (NPC npc in root.GetComponentsInChildren<NPC>(true))
        {
            if (!string.IsNullOrEmpty(npc.targetId) && !existing.ContainsKey(npc.targetId))
                existing[npc.targetId] = npc;
        }

        HashSet<string> seen = new HashSet<string>();
        int made = 0, updated = 0;

        foreach (Townsperson person in data.people)
        {
            if (person == null || string.IsNullOrEmpty(person.id))
            {
                Debug.LogWarning("Townspeople: an entry has no Id, skipped.", data);
                continue;
            }
            if (!seen.Add(person.id))
            {
                Debug.LogWarning("Townspeople: Id '" + person.id + "' is used twice, only the first one is placed.", data);
                continue;
            }

            if (existing.TryGetValue(person.id, out NPC npc))
            {
                updated++;
            }
            else
            {
                GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(data.npcPrefab, root.scene);
                Undo.RegisterCreatedObjectUndo(go, UndoName);
                Undo.SetTransformParent(go.transform, root.transform, UndoName);
                npc = go.GetComponent<NPC>();
                made++;
            }

            Apply(npc, person);
        }

        foreach (KeyValuePair<string, NPC> pair in existing)
        {
            if (!seen.Contains(pair.Key))
                Debug.LogWarning("Townspeople: '" + pair.Value.name + "' (id " + pair.Key + ") is not in the asset any more. " +
                                 "Delete it by hand if it should go.", pair.Value);
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Townspeople: " + made + " placed, " + updated + " updated under '" + rootName + "'.");
    }

    static void Apply(NPC npc, Townsperson person)
    {
        GameObject go = npc.gameObject;

        Undo.RecordObject(go, UndoName);
        go.name = person.id;

        Undo.RecordObject(go.transform, UndoName);
        go.transform.position = new Vector3(person.position.x, person.position.y, 0f);

        string[] idle = person.idleLines ?? new string[0];

        Undo.RecordObject(npc, UndoName);
        npc.npcName = person.displayName;
        npc.targetId = person.id;
        npc.role = NpcRole.Townsperson;
        npc.givesErrands = true;
        npc.awayNavId = "";
        npc.otsukaiMarker = null;
        npc.classicIdleLines = (string[])idle.Clone();
        npc.dialogues = new[]
        {
            new DialogueEntry
            {
                note = "Small talk (Place Townspeople)",
                condition = ErrandCondition.Any,
                style = DialogueStyle.Bubble,
                lines = (string[])idle.Clone(),
                afterDialogue = NpcAction.None
            }
        };
        PrefabUtility.RecordPrefabInstancePropertyModifications(npc);

        foreach (NavTarget nav in go.GetComponentsInChildren<NavTarget>(true))
        {
            Undo.RecordObject(nav, UndoName);
            nav.targetId = person.id;
            PrefabUtility.RecordPrefabInstancePropertyModifications(nav);
        }

        // Sprite: the asset's, else Temp_NPC_<Id> from Assets/Art/TempSprites, else keep the prefab's and tint it
        Sprite sprite = person.sprite != null ? person.sprite : TempSprites.ForNpc(person.id);
        if (!TempSprites.Apply(go, sprite))
        {
            Transform visual = go.transform.Find("Visual");
            SpriteRenderer sr = visual != null ? visual.GetComponent<SpriteRenderer>() : go.GetComponentInChildren<SpriteRenderer>(true);
            if (sr != null)
            {
                Undo.RecordObject(sr, UndoName);
                sr.color = person.tint;
                PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
            }
            else Debug.LogWarning("Townspeople: '" + person.id + "' has no SpriteRenderer for the tint.", go);
        }

        AmbientPeoplePlacer.SetMover(go, person.wander, true, false, person.area, person.speed, UndoName);
    }

    static TownspeopleData LoadData()
    {
        TownspeopleData data = AssetDatabase.LoadAssetAtPath<TownspeopleData>(DefaultAsset);
        if (data != null) return data;

        foreach (string guid in AssetDatabase.FindAssets("t:TownspeopleData"))
        {
            data = AssetDatabase.LoadAssetAtPath<TownspeopleData>(AssetDatabase.GUIDToAssetPath(guid));
            if (data != null) return data;
        }
        return null;
    }
}

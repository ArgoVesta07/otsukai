using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Family: applies Assets/Data/Family.asset to the family NPCs in the open scene (matched by
// Target Id): small talk by time of day and the sprite. A member with Create If Missing and no NPC in the scene
// (Dad) is made from the NPC prefab next to Place Next To: Role Family, gives errands, star marker, NavTarget id.
// Running it again never duplicates anyone; it updates small talk and sprites. Undo works.
public static class FamilyPlacer
{
    const string DefaultAsset = "Assets/Data/Family.asset";
    const string UndoName = "Place family";

    [MenuItem("Otsukai/Town/Place Family")]
    static void Place()
    {
        FamilyData data = AssetDatabase.LoadAssetAtPath<FamilyData>(DefaultAsset);
        if (data == null || data.members == null)
        {
            Debug.LogWarning("Family: no FamilyData at " + DefaultAsset + ".");
            return;
        }

        NPC[] all = Object.FindObjectsByType<NPC>(FindObjectsInactive.Include);
        int made = 0, updated = 0;

        foreach (FamilyMember m in data.members)
        {
            if (m == null || string.IsNullOrEmpty(m.id)) continue;
            NPC npc = Find(all, m.id);

            if (npc == null)
            {
                if (!m.createIfMissing) { Debug.LogWarning("Family: no NPC with Target Id '" + m.id + "' in the scene.", data); continue; }
                npc = Create(data, m, Find(all, m.placeNextTo));
                if (npc == null) continue;
                made++;
            }
            else updated++;

            Undo.RecordObject(npc, UndoName);
            npc.smallTalk = m.smallTalk;
            PrefabUtility.RecordPrefabInstancePropertyModifications(npc);

            TempSprites.Apply(npc.gameObject, m.sprite != null ? m.sprite : TempSprites.ForNpc(m.id));
            AmbientPeoplePlacer.SetMover(npc.gameObject, m.roam, false, true, default, 1.5f, UndoName);
            EditorSceneManager.MarkSceneDirty(npc.gameObject.scene);
        }

        Debug.Log("Family: " + made + " made, " + updated + " updated.");
    }

    static NPC Find(NPC[] all, string id)
    {
        foreach (NPC n in all) if (n.targetId == id) return n;
        return null;
    }

    static NPC Create(FamilyData data, FamilyMember m, NPC nextTo)
    {
        if (data.npcPrefab == null || data.npcPrefab.GetComponent<NPC>() == null)
        {
            Debug.LogWarning("Family: set 'Npc Prefab' on " + DefaultAsset + " to the NPC prefab.", data);
            return null;
        }
        if (nextTo == null)
        {
            Debug.LogWarning("Family: can't make '" + m.id + "', no NPC '" + m.placeNextTo + "' to stand next to.", data);
            return null;
        }

        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(data.npcPrefab, nextTo.gameObject.scene);
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        if (nextTo.transform.parent != null) Undo.SetTransformParent(go.transform, nextTo.transform.parent, UndoName);
        go.name = m.id;
        go.transform.position = nextTo.transform.position + (Vector3)m.offset;

        NPC npc = go.GetComponent<NPC>();
        npc.npcName = m.displayName;
        npc.targetId = m.id;
        npc.role = NpcRole.Family;
        npc.givesErrands = true;
        npc.awayNavId = nextTo.awayNavId;
        npc.classicIdleLines = new string[0];
        Transform star = FindChild(go.transform, "OtsukaiMarker");
        npc.otsukaiMarker = star != null ? star.gameObject : null;
        PrefabUtility.RecordPrefabInstancePropertyModifications(npc);

        foreach (NavTarget nav in go.GetComponentsInChildren<NavTarget>(true))
        {
            nav.targetId = m.id;
            PrefabUtility.RecordPrefabInstancePropertyModifications(nav);
        }
        Debug.Log("Family: made '" + m.id + "' next to '" + m.placeNextTo + "'. Move them if they overlap furniture.", go);
        return npc;
    }

    static Transform FindChild(Transform t, string name)
    {
        foreach (Transform c in t)
        {
            if (c.name == name) return c;
            Transform r = FindChild(c, name);
            if (r != null) return r;
        }
        return null;
    }
}

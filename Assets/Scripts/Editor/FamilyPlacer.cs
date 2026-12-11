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
            SetHome(npc.gameObject, m.roam ? data.homeId : "");
            // Escort errands (hospital, city hall) use Companion Id "Giver": the family member walks along
            if (npc.GetComponent<Follower>() == null) Undo.AddComponent<Follower>(npc.gameObject);
            FixIds(npc, all);
            EditorSceneManager.MarkSceneDirty(npc.gameObject.scene);
        }

        // pet, sibling: in and out of the home too; neighbours: the streets near home
        int others = 0;
        foreach (NPC n in all)
        {
            if (System.Array.IndexOf(data.animals ?? new string[0], n.targetId) >= 0 && n.GetComponent<FaceMovement>() == null)
                Undo.AddComponent<FaceMovement>(n.gameObject);
            if (System.Array.IndexOf(data.alsoAtHome ?? new string[0], n.targetId) >= 0)
            {
                AmbientPeoplePlacer.SetMover(n.gameObject, true, false, true, default, 1.5f, UndoName);
                SetHome(n.gameObject, data.homeId);
            }
            else if (System.Array.IndexOf(data.neighbours ?? new string[0], n.targetId) >= 0)
                AmbientPeoplePlacer.SetMover(n.gameObject, true, true, false, data.neighbourArea, data.neighbourSpeed, UndoName);
            else continue;
            FixIds(n, all);
            others++;
            EditorSceneManager.MarkSceneDirty(n.gameObject.scene);
        }

        Debug.Log("Family: " + made + " made, " + updated + " updated, " + others + " pets / neighbours moving.");
    }

    // An NPC copied from another keeps that one's NavTarget id / Away Nav Id (the sister pointed at "Neighbor"),
    // so the arrow for the other NPC found this one. NavTarget id = own Target Id; Away Nav Id never another NPC.
    static void FixIds(NPC n, NPC[] all)
    {
        foreach (NavTarget nav in n.GetComponentsInChildren<NavTarget>(true))
        {
            if (nav.targetId == n.targetId) continue;
            Undo.RecordObject(nav, UndoName);
            Debug.Log("Family: NavTarget on '" + n.name + "' was '" + nav.targetId + "', now '" + n.targetId + "'.", nav);
            nav.targetId = n.targetId;
            PrefabUtility.RecordPrefabInstancePropertyModifications(nav);
        }
        if (!string.IsNullOrEmpty(n.awayNavId) && n.awayNavId != n.targetId && Find(all, n.awayNavId) != null)
        {
            Undo.RecordObject(n, UndoName);
            n.awayNavId = "";
            PrefabUtility.RecordPrefabInstancePropertyModifications(n);
        }
    }

    static void SetHome(GameObject go, string homeId)
    {
        AmbientPerson mover = go.GetComponent<AmbientPerson>();
        if (mover == null) return;
        Undo.RecordObject(mover, UndoName);
        mover.homeId = homeId;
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

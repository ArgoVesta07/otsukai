using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Supa Sale: the "Incident_SupaSale" object for the SupaSale incident: SupaSale + hidden
// shoppers (temp sprites, kinematic bodies with a solid box at the feet) in front of the supermarket and inside
// it. Shoppers are rebuilt on every run; the root, its numbers and areas are kept (areas are filled once, from
// the supermarket's town door and room). Undo works. Also fills the incident pools.
public static class SupaSalePlacer
{
    const string Name = "Incident_SupaSale";
    const string UndoName = "Place supa sale";
    const int Outside = 7, Inside = 5;
    static readonly string[] Looks =
    {
        "Housewife", "GrandmaCart", "OldMan", "EcoShopper", "Father", "Student", "Commuter", "Teen",
    };

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Supa Sale")]
    public static void Place()
    {
        GameObject go = GameObject.Find(Name);
        if (go == null)
        {
            go = new GameObject(Name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
        }
        SupaSale sale = go.GetComponent<SupaSale>();
        if (sale == null) sale = Undo.AddComponent<SupaSale>(go);

        Transform old = go.transform.Find("Shoppers");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        GameObject group = new GameObject("Shoppers");
        Undo.RegisterCreatedObjectUndo(group, UndoName);
        Undo.SetTransformParent(group.transform, go.transform, UndoName);

        Undo.RecordObject(sale, UndoName);
        if (sale.outsideArea.size == Vector2.zero || sale.insideArea.size == Vector2.zero) FillAreas(sale);

        sale.outsideShoppers = new Transform[Outside];
        sale.insideShoppers = new Transform[Inside];
        for (int i = 0; i < Outside + Inside; i++)
        {
            bool outside = i < Outside;
            Rect area = outside ? sale.outsideArea : sale.insideArea;
            Transform s = Shopper(group.transform, (outside ? "Outside " : "Inside ") + (outside ? i + 1 : i - Outside + 1),
                Looks[i % Looks.Length], area.center);
            if (outside) sale.outsideShoppers[i] = s; else sale.insideShoppers[i - Outside] = s;
        }

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Supa sale: '" + Name + "' ready (" + Outside + " shoppers outside, " + Inside + " inside).", go);
    }

    internal static Transform Shopper(Transform parent, string name, string look, Vector2 at)
    {
        GameObject s = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(s, UndoName);
        Undo.SetTransformParent(s.transform, parent, UndoName);
        s.transform.position = at;
        s.AddComponent<SortingGroup>();
        Rigidbody2D rb = s.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D box = s.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.6f, 0.4f);
        box.offset = new Vector2(0f, 0.2f);

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/TempSprites/Temp_Ambient_" + look + ".png");
        if (sprite == null) Debug.LogWarning("Supa sale: Temp_Ambient_" + look + ".png missing.");
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(s.transform, false);
        visual.transform.localPosition = new Vector3(0f, sprite != null ? sprite.bounds.size.y / 2f : 1f, 0f);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;
        s.SetActive(false);
        return s.transform;
    }

    // Outside: the street in front of the town door. Inside: the room, kept off its walls.
    static void FillAreas(SupaSale sale)
    {
        foreach (Door door in Object.FindObjectsByType<Door>(FindObjectsInactive.Include))
        {
            if (door.spawnAtTarget != sale.shopId + "/In") continue;
            Vector2 p = door.transform.position;
            sale.outsideArea = new Rect(p.x - 4f, p.y - 4f, 8f, 3f);
            break;
        }
        foreach (RoomArea room in Object.FindObjectsByType<RoomArea>(FindObjectsInactive.Include))
        {
            if (room.PlaceId != sale.shopId) continue;
            Vector2 size = new Vector2(Mathf.Max(2f, room.size.x - 4f), Mathf.Max(2f, room.size.y - 5f));
            sale.insideArea = new Rect(room.Center - size / 2f, size);
            break;
        }
        if (sale.outsideArea.size == Vector2.zero || sale.insideArea.size == Vector2.zero)
            Debug.LogWarning("Supa sale: no town door or room for '" + sale.shopId + "'. Set the areas by hand.");
    }
}

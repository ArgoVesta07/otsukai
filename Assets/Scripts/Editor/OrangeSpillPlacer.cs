using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Orange Spill: the "Incident_OrangeSpill" object for the OrangeSpill incident: OrangeSpill
// + a hidden "Shopper" (temp housewife sprite) + a hidden "Orange Template" (dynamic body, solid + pickup circle,
// OrangePickup, temp orange sprite). Both children are rebuilt on every run, the root and its settings are kept;
// Undo works. Also fills the incident pools (Challenge + Classic light obstacles).
public static class OrangeSpillPlacer
{
    const string Name = "Incident_OrangeSpill";
    const string ShopperSpritePath = "Assets/Art/TempSprites/Temp_Ambient_Housewife.png";
    const string OrangeSpritePath = "Assets/Art/TempSprites/Temp_Orange.png";
    const string UndoName = "Place orange spill";

    [MenuItem("Otsukai/Town/Place Orange Spill")]
    public static void Place()
    {
        GameObject go = GameObject.Find(Name);
        if (go == null)
        {
            go = new GameObject(Name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
        }
        OrangeSpill spill = go.GetComponent<OrangeSpill>();
        if (spill == null) spill = Undo.AddComponent<OrangeSpill>(go);

        foreach (string child in new[] { "Shopper", "Orange Template" })
        {
            Transform old = go.transform.Find(child);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        }

        Sprite shopperSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ShopperSpritePath);
        Sprite orangeSprite = AssetDatabase.LoadAssetAtPath<Sprite>(OrangeSpritePath);
        if (shopperSprite == null || orangeSprite == null)
            Debug.LogWarning("Orange spill: " + ShopperSpritePath + " or " + OrangeSpritePath + " missing.");

        GameObject shopper = new GameObject("Shopper");
        Undo.RegisterCreatedObjectUndo(shopper, UndoName);
        Undo.SetTransformParent(shopper.transform, go.transform, UndoName);
        shopper.AddComponent<SortingGroup>();
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(shopper.transform, false);
        visual.transform.localPosition = new Vector3(0f, shopperSprite != null ? shopperSprite.bounds.size.y / 2f : 1f, 0f);
        visual.AddComponent<SpriteRenderer>().sprite = shopperSprite;
        shopper.SetActive(false);

        GameObject orange = new GameObject("Orange Template");
        Undo.RegisterCreatedObjectUndo(orange, UndoName);
        Undo.SetTransformParent(orange.transform, go.transform, UndoName);
        orange.AddComponent<SpriteRenderer>().sprite = orangeSprite;
        Rigidbody2D rb = orange.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearDamping = 2.5f;   // OrangeSpill sets damping, spin and bounce when an orange is spawned
        rb.freezeRotation = true;
        orange.AddComponent<CircleCollider2D>().radius = 0.18f;
        CircleCollider2D pickup = orange.AddComponent<CircleCollider2D>();
        pickup.radius = 0.45f;
        pickup.isTrigger = true;
        OrangePickup template = orange.AddComponent<OrangePickup>();
        orange.SetActive(false);

        Undo.RecordObject(spill, UndoName);
        spill.shopper = shopper.transform;
        spill.orangeTemplate = template;

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Orange spill: '" + Name + "' ready.", go);
    }
}

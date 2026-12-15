using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Place Dropped Money: the "Incident_DroppedMoney" object (DroppedMoney + a hidden "Money On Road"
// child with the envelope sprite) for the DroppedMoney incident. Made once, updated in place on re-runs.
public static class DroppedMoneyPlacer
{
    const string Name = "Incident_DroppedMoney";
    const string SpritePath = "Assets/Art/TempSprites/Temp_DroppedMoney.png";
    const string UndoName = "Place dropped money";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Dropped Money")]
    public static void Place()
    {
        GameObject go = GameObject.Find(Name);
        if (go == null)
        {
            go = new GameObject(Name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
        }
        DroppedMoney dm = go.GetComponent<DroppedMoney>();
        if (dm == null) dm = Undo.AddComponent<DroppedMoney>(go);

        Transform money = go.transform.Find("Money On Road");
        if (money == null)
        {
            GameObject m = new GameObject("Money On Road");
            Undo.RegisterCreatedObjectUndo(m, UndoName);
            Undo.SetTransformParent(m.transform, go.transform, UndoName);
            money = m.transform;
        }
        SpriteRenderer sr = money.GetComponent<SpriteRenderer>();
        if (sr == null) sr = Undo.AddComponent<SpriteRenderer>(money.gameObject);
        Undo.RecordObject(sr, UndoName);
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (sr.sprite == null) Debug.LogWarning("Dropped money: " + SpritePath + " not found (run node Design/sprites/placeholders.js export).");
        Undo.RecordObject(money.gameObject, UndoName);
        money.gameObject.SetActive(false);

        Undo.RecordObject(dm, UndoName);
        dm.pickup = money.gameObject;
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Dropped money: '" + Name + "' ready.", go);
    }
}

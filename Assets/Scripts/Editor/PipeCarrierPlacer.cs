using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Pipe Carrier: the "Incident_PipeCarrier" object for the PipeCarrier incident: PipeCarrier
// + a hidden "Carrier" child (kinematic body, solid pipe collider, two road workers, the pipe sprite). The Carrier is
// rebuilt on every run, the root and its settings are kept; Undo works. Also fills the Challenge incident pool.
public static class PipeCarrierPlacer
{
    const string Name = "Incident_PipeCarrier";
    const string WorkerSpritePath = "Assets/Art/TempSprites/Temp_RoadWorker.png";
    const string PipeSpritePath = "Assets/Art/TempSprites/Temp_Pipe.png";
    const string UndoName = "Place pipe carrier";

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Pipe Carrier")]
    public static void Place()
    {
        GameObject go = GameObject.Find(Name);
        if (go == null)
        {
            go = new GameObject(Name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
        }
        PipeCarrier pc = go.GetComponent<PipeCarrier>();
        if (pc == null) pc = Undo.AddComponent<PipeCarrier>(go);

        Transform old = go.transform.Find("Carrier");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        Sprite worker = AssetDatabase.LoadAssetAtPath<Sprite>(WorkerSpritePath);
        Sprite pipeSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PipeSpritePath);
        if (worker == null || pipeSprite == null)
            Debug.LogWarning("Pipe carrier: " + WorkerSpritePath + " or " + PipeSpritePath + " missing.");

        GameObject carrier = new GameObject("Carrier");
        Undo.RegisterCreatedObjectUndo(carrier, UndoName);
        Undo.SetTransformParent(carrier.transform, go.transform, UndoName);
        Rigidbody2D rb = carrier.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;   // walks through walls at the street sides, pushes the player
        BoxCollider2D box = carrier.AddComponent<BoxCollider2D>();

        Transform front = Worker(carrier.transform, "Front Worker", worker);
        Transform back = Worker(carrier.transform, "Back Worker", worker);

        GameObject pipe = new GameObject("Pipe");
        pipe.transform.SetParent(carrier.transform, false);
        SpriteRenderer pipeRenderer = pipe.AddComponent<SpriteRenderer>();
        pipeRenderer.sprite = pipeSprite;
        pipeRenderer.sortingOrder = 10;   // on top of the workers' shoulders
        carrier.SetActive(false);

        Undo.RecordObject(pc, UndoName);
        pc.carrier = rb;
        pc.frontWorker = front;
        pc.backWorker = back;
        pc.pipe = pipe.transform;
        pc.pipeCollider = box;

        IncidentPoolTool.Fill();
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Pipe carrier: '" + Name + "' ready.", go);
    }

    static Transform Worker(Transform parent, string name, Sprite sprite)
    {
        GameObject w = new GameObject(name);
        w.transform.SetParent(parent, false);
        w.AddComponent<SortingGroup>();
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(w.transform, false);
        visual.transform.localPosition = new Vector3(0f, sprite != null ? sprite.bounds.size.y / 2f : 1f, 0f);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;
        return w.transform;
    }
}

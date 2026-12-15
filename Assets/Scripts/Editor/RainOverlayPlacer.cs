using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Otsukai > Town > Place Rain Overlay: a grey-blue see-through Image over the whole screen while it rains.
// "RainOverlay" goes into the HUD canvas ("HudCanvas") behind the other HUD elements, hidden; "Incident_Rain"
// (IncidentTarget, Incident Id Rain, also in that canvas) shows it while the Rain incident runs (Challenge, and Classic weather).
// Made once: an existing overlay keeps its colour, so tune the colour on the Image.
public static class RainOverlayPlacer
{
    const string CanvasName = "HudCanvas";
    const string OverlayName = "RainOverlay";
    const string TargetName = "Incident_Rain";
    const string IncidentId = "Rain";
    static readonly Color Tint = new Color(0.45f, 0.55f, 0.7f, 0.22f);
    const string UndoName = "Place rain overlay";

    [MenuItem("Otsukai/Town/Setup Once/Place Rain Overlay")]
    static void Place()
    {
        Canvas canvas = null;
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            if (c.name == CanvasName) { canvas = c; break; }
        if (canvas == null)
        {
            Debug.LogWarning("Rain overlay: no canvas named '" + CanvasName + "' in the open scene.");
            return;
        }

        Transform t = canvas.transform.Find(OverlayName);
        GameObject overlay;
        if (t != null) overlay = t.gameObject;
        else
        {
            overlay = new GameObject(OverlayName, typeof(RectTransform), typeof(Image));
            Undo.RegisterCreatedObjectUndo(overlay, UndoName);
            Undo.SetTransformParent(overlay.transform, canvas.transform, UndoName);
            overlay.transform.SetAsFirstSibling();   // behind the HUD cards and texts
            RectTransform rt = (RectTransform)overlay.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            Image img = overlay.GetComponent<Image>();
            img.color = Tint;
            img.raycastTarget = false;
        }
        if (overlay.GetComponent<OutdoorsOnly>() == null) Undo.AddComponent<OutdoorsOnly>(overlay);   // no rain inside rooms
        Undo.RecordObject(overlay, UndoName);
        overlay.SetActive(false);

        // In the same canvas, so both move together if the HUD is kept between scenes (DontDestroyOnLoad)
        Transform h = canvas.transform.Find(TargetName);
        GameObject holder = h != null ? h.gameObject : null;
        if (holder == null)
        {
            holder = new GameObject(TargetName);
            Undo.RegisterCreatedObjectUndo(holder, UndoName);
            Undo.SetTransformParent(holder.transform, canvas.transform, UndoName);
        }
        IncidentTarget target = holder.GetComponent<IncidentTarget>();
        if (target == null) target = Undo.AddComponent<IncidentTarget>(holder);
        Undo.RecordObject(target, UndoName);
        target.incidentId = IncidentId;
        target.pickOneAtRandom = false;
        target.showWhileActive = new[] { overlay };

        IncidentPoolTool.Fill();   // Rain in the Challenge pool and as Classic weather
        EditorSceneManager.MarkSceneDirty(holder.scene);
        Debug.Log("Rain overlay: '" + OverlayName + "' in '" + CanvasName + "', shown by '" + TargetName + "'.", overlay);
    }
}

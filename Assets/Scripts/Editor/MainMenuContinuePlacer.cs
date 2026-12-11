using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Otsukai > UI > Add Classic Continue To Main Menu (with the MainMenu scene open): copies the Start button as
// "ContinueButton" (On Click -> MainMenu.ContinueClassic) just above it, and the best score text as "ClassicSaveText"
// just under that, then links both and the TimeOfDay asset on MainMenu. MainMenu shows them only while a classic
// save exists. Running it again updates the same objects. Undo works.
public static class MainMenuContinuePlacer
{
    const string UndoName = "Add classic continue";
    const string TimeOfDayAsset = "Assets/Data/TimeOfDay.asset";

    [MenuItem("Otsukai/UI/Add Classic Continue To Main Menu")]
    static void Place()
    {
        MainMenu menu = Object.FindAnyObjectByType<MainMenu>(FindObjectsInactive.Include);
        if (menu == null) { Debug.LogWarning("Main menu: open the MainMenu scene first (no MainMenu component)."); return; }

        Button start = FindButton(nameof(MainMenu.StartGame));
        if (start == null) { Debug.LogWarning("Main menu: no button whose On Click calls MainMenu.StartGame."); return; }

        var so = new SerializedObject(menu);
        RectTransform startRt = (RectTransform)start.transform;
        bool inLayout = startRt.parent.GetComponent<LayoutGroup>() != null;

        // Continue button: a copy of Start, above it
        Transform cont = startRt.parent.Find("ContinueButton");
        if (cont == null)
        {
            cont = Object.Instantiate(start.gameObject, startRt.parent).transform;
            cont.name = "ContinueButton";
            Undo.RegisterCreatedObjectUndo(cont.gameObject, UndoName);
            StripLocalization(cont.gameObject);
            RectTransform rt = (RectTransform)cont;
            if (inLayout) cont.SetSiblingIndex(startRt.GetSiblingIndex());
            else rt.anchoredPosition = startRt.anchoredPosition + new Vector2(0f, startRt.rect.height + 16f);
        }
        Button contButton = cont.GetComponent<Button>();
        Undo.RecordObject(contButton, UndoName);
        for (int i = contButton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(contButton.onClick, i);
        UnityEventTools.AddVoidPersistentListener(contButton.onClick, menu.ContinueClassic);
        so.FindProperty("continueButton").objectReferenceValue = cont.gameObject;
        so.FindProperty("continueLabel").objectReferenceValue = cont.GetComponentInChildren<TMP_Text>(true);

        // Info line: a copy of the best score text, under it
        var best = so.FindProperty("bestScoreText").objectReferenceValue as TMP_Text;
        if (best != null)
        {
            Transform info = best.transform.parent.Find("ClassicSaveText");
            if (info == null)
            {
                info = Object.Instantiate(best.gameObject, best.transform.parent).transform;
                info.name = "ClassicSaveText";
                Undo.RegisterCreatedObjectUndo(info.gameObject, UndoName);
                StripLocalization(info.gameObject);
                RectTransform rt = (RectTransform)info, bestRt = best.rectTransform;
                if (best.transform.parent.GetComponent<LayoutGroup>() != null) info.SetSiblingIndex(bestRt.GetSiblingIndex() + 1);
                else rt.anchoredPosition = bestRt.anchoredPosition - new Vector2(0f, bestRt.rect.height + 4f);
            }
            so.FindProperty("classicInfoText").objectReferenceValue = info.GetComponent<TMP_Text>();
        }
        else Debug.LogWarning("Main menu: Best Score Text is empty on MainMenu, so no classic info line was made.");

        so.FindProperty("timeOfDay").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TimeOfDayData>(TimeOfDayAsset);
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
        Debug.Log("Main menu: Continue button and classic line ready. Move them in the Scene view if they overlap.", cont);
    }

    static Button FindButton(string method)
    {
        foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
                if (b.onClick.GetPersistentMethodName(i) == method) return b;
        return null;
    }

    // The copies get their text from MainMenu: drop localize components that would overwrite it
    static void StripLocalization(GameObject go)
    {
        foreach (MonoBehaviour mb in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            string type = mb.GetType().Name;
            if (type == "LocalizeStringEvent" || type == nameof(LocalizeText)) Object.DestroyImmediate(mb);
        }
    }
}

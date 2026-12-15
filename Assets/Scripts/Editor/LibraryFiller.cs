using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Fill Errand And Item Libraries: QuestManager > Errand Library gets every ErrandData asset and
// InventoryManager > Item Library every ItemData asset in the project (missing slots dropped, nothing added twice),
// so saves and the inventory can find new errands and items. Safe to re-run; one Undo step per manager.
public static class LibraryFiller
{
    [MenuItem("Otsukai/Content/Fill Errand And Item Libraries")]
    public static void Fill()
    {
        Fill<QuestManager, ErrandData>("errandLibrary");
        Fill<InventoryManager, ItemData>("itemLibrary");
    }

    static void Fill<TManager, TAsset>(string field) where TManager : Component where TAsset : Object
    {
        TManager manager = Object.FindAnyObjectByType<TManager>(FindObjectsInactive.Include);
        if (manager == null) { Debug.LogWarning("Libraries: no " + typeof(TManager).Name + " in the open scene."); return; }

        SerializedObject so = new SerializedObject(manager);
        SerializedProperty list = so.FindProperty(field);
        var have = new System.Collections.Generic.HashSet<Object>();
        for (int i = list.arraySize - 1; i >= 0; i--)
        {
            Object o = list.GetArrayElementAtIndex(i).objectReferenceValue;
            if (o == null || !have.Add(o)) list.DeleteArrayElementAtIndex(i);
        }
        int added = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(TAsset).Name))
        {
            TAsset a = AssetDatabase.LoadAssetAtPath<TAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (a == null || have.Contains(a)) continue;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = a;
            added++;
        }
        so.ApplyModifiedProperties();   // records Undo
        EditorSceneManager.MarkSceneDirty(manager.gameObject.scene);
        Debug.Log("Libraries: " + typeof(TManager).Name + " has " + list.arraySize + " " + typeof(TAsset).Name + " (" + added + " added).", manager);
    }
}

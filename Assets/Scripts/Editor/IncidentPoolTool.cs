using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Otsukai > Town > Fill Incident Pool: ChallengeManager > Incident Pool gets every IncidentData asset in the project
// (empty slots, e.g. a deleted asset, are dropped; nothing is added twice), and ClassicManager > Weather is set to
// the incident with id "Rain" if it is empty. Remove an incident from the pool by hand if it should not appear;
// the next run adds it back, so set its Weight to 0 instead. Also run by Place Road Works / Place Loose Dog.
public static class IncidentPoolTool
{
    // Otsukai > Content > Create Train Delay Incident: TrainDelay (late trains, crossings closed longer; Challenge + Classic)
    [MenuItem("Otsukai/Content/Create Train Delay Incident")]
    public static void CreateTrainDelay()
    {
        const string path = "Assets/Data/Incidents/TrainDelay.asset";
        if (AssetDatabase.LoadAssetAtPath<IncidentData>(path) != null) { Debug.Log("Train delay: " + path + " already exists."); return; }
        IncidentData d = ScriptableObject.CreateInstance<IncidentData>();
        d.incidentId = "TrainDelay";   // TrainSchedule.delayIncidentId: the crossings stay closed longer
        d.duration = 0f;
        d.endsAtPhaseChange = true;
        d.hours = new[] { new Vector2(6f, 21f) };
        d.startMessage = "Trains are running late. The crossings stay closed longer.";
        d.endMessage = "Trains are back on time.";
        d.minDay = 2;
        d.lightInClassic = true;
        AssetDatabase.CreateAsset(d, path);
        AssetDatabase.SaveAssets();
        Debug.Log("Train delay: " + path + " made. Run Otsukai > Town > Setup Once > Fill Incident Pool, then save the scene.");
    }

    const string WeatherId = "Rain";

    [MenuItem("Otsukai/Town/Setup Once/Fill Incident Pool")]
    public static void Fill()
    {
        List<IncidentData> all = new List<IncidentData>();
        foreach (string guid in AssetDatabase.FindAssets("t:IncidentData"))
        {
            IncidentData d = AssetDatabase.LoadAssetAtPath<IncidentData>(AssetDatabase.GUIDToAssetPath(guid));
            if (d != null) all.Add(d);
        }

        ChallengeManager cm = Object.FindAnyObjectByType<ChallengeManager>(FindObjectsInactive.Include);
        if (cm == null) Debug.LogWarning("Incident pool: no ChallengeManager in the open scene.");
        else
        {
            SerializedObject so = new SerializedObject(cm);
            SerializedProperty pool = so.FindProperty("incidentPool");
            HashSet<Object> have = new HashSet<Object>();
            for (int i = pool.arraySize - 1; i >= 0; i--)
            {
                Object o = pool.GetArrayElementAtIndex(i).objectReferenceValue;
                if (o == null || !have.Add(o)) pool.DeleteArrayElementAtIndex(i);
            }
            foreach (IncidentData d in all)
            {
                if (have.Contains(d)) continue;
                pool.InsertArrayElementAtIndex(pool.arraySize);
                pool.GetArrayElementAtIndex(pool.arraySize - 1).objectReferenceValue = d;
            }
            so.ApplyModifiedProperties();   // records Undo
            EditorSceneManager.MarkSceneDirty(cm.gameObject.scene);
            Debug.Log("Incident pool: " + pool.arraySize + " incidents on the ChallengeManager.", cm);
        }

        ClassicManager classic = Object.FindAnyObjectByType<ClassicManager>(FindObjectsInactive.Include);
        IncidentData rain = all.Find(d => d.incidentId == WeatherId);
        if (classic != null && rain != null)
        {
            SerializedObject so = new SerializedObject(classic);
            SerializedProperty weather = so.FindProperty("weather");
            if (weather.objectReferenceValue == null)
            {
                weather.objectReferenceValue = rain;
                so.ApplyModifiedProperties();
                EditorSceneManager.MarkSceneDirty(classic.gameObject.scene);
                Debug.Log("Incident pool: ClassicManager > Weather = " + WeatherId + ".", classic);
            }
        }

        // Classic light obstacles: every incident with Light In Classic ticked
        if (classic != null)
        {
            List<IncidentData> light = all.FindAll(d => d.lightInClassic);
            SerializedObject so = new SerializedObject(classic);
            SerializedProperty list = so.FindProperty("lightObstacles");
            list.arraySize = light.Count;
            for (int i = 0; i < light.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = light[i];
            so.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(classic.gameObject.scene);
            Debug.Log("Incident pool: " + light.Count + " light obstacles on the ClassicManager.", classic);
        }
    }
}

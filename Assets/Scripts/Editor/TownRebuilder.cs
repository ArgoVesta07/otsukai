using UnityEditor;
using UnityEngine;

// Otsukai > Town > Rebuild Town: runs the town tools in the right order after town_map.py changed the layout,
// then Otsukai > Check Town. Each tool is safe to re-run; the whole rebuild is one Undo step.
public static class TownRebuilder
{
    // Menu tools without a dialog, in order. Paint Ground and Build Interiors are called directly (no dialog).
    static readonly string[] Before = { "Otsukai/Town/Rebuild Steps/Import Layout CSV" };
    static readonly string[] After =
    {
        "Otsukai/Town/Rebuild Steps/Fit Map Bounds",
        "Otsukai/Town/Rebuild Steps/Place Building Sprites",
        "Otsukai/Town/Rebuild Steps/Place Road Works",
        "Otsukai/Town/Rebuild Steps/Place Loose Dog",
        "Otsukai/Town/Rebuild Steps/Place Dropped Money",
        "Otsukai/Town/Rebuild Steps/Place Pipe Carrier",
        "Otsukai/Town/Rebuild Steps/Place Orange Spill",
        "Otsukai/Town/Rebuild Steps/Place Street Obstacles",
    };
    static readonly string[] Last =
    {
        "Otsukai/Town/Rebuild Steps/Place Townspeople",
        "Otsukai/Town/Rebuild Steps/Place Supa Sale",
        "Otsukai/Town/Rebuild Steps/Place Railway",
        "Otsukai/Town/Rebuild Steps/Place Trees",
        "Otsukai/Town/Rebuild Steps/Place Wander Network",
        "Otsukai/Town/Rebuild Steps/Place Ambient People",
        "Otsukai/Town/Rebuild Steps/Place Night Decor",
        "Otsukai/Town/Rebuild Steps/Place Festival",
        "Otsukai/Town/Rebuild Steps/Apply Temp Sprites",
        "Otsukai/Town/Rebuild Steps/Apply Item Icons",
    };

    [MenuItem("Otsukai/Town/Rebuild Town")]
    static void Rebuild()
    {
        if (!EditorUtility.DisplayDialog("Rebuild town",
                "Runs Import Layout CSV, Paint Ground And Roads, Fit Map Bounds, Place Building Sprites, Place Road Works, " +
                "Place Loose Dog, Place Dropped Money, Place Pipe Carrier, Place Orange Spill, Place Street Obstacles, Build Interiors, Place Townspeople, Place Supa Sale, Place Railway, Place Trees, Place Wander Network, Place Ambient People, Place Night Decor, Place Festival, Apply Temp Sprites and Apply Item Icons, then Check Town. " +
                "Ctrl+Z undoes all of it.", "Rebuild", "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();

        Run(Before);
        TownGroundPainter.PaintDefaults();
        Run(After);
        InteriorBuilder.Build(false);
        Run(Last);

        Undo.CollapseUndoOperations(group);
        Undo.SetCurrentGroupName("Rebuild town");
        Debug.Log("Rebuild town: done. Save the scene (Ctrl+S).");
        TownChecker.Run();
    }

    static void Run(string[] menus)
    {
        foreach (string m in menus)
            if (!EditorApplication.ExecuteMenuItem(m)) Debug.LogWarning("Rebuild town: menu '" + m + "' not found.");
    }
}

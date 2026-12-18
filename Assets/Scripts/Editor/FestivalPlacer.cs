using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Otsukai > Town > Place Festival: the "Festival" object (Festival component; its numbers and texts are kept) with
// one hidden root per site (a whole street) from Design/town-v2/Town_Map_v2_festival.csv (stalls that sell festival food, paper
// lanterns, the "Festival" NavTarget with the lost child's parent, the lost child) and the crowd. Sites and crowd are
// rebuilt on every run; Undo works.
public static class FestivalPlacer
{
    const string Name = "Festival";
    const string CsvPath = "Design/town-v2/Town_Map_v2_festival.csv";
    const string Sprites = "Assets/Art/TempSprites/Temp_";
    const string UndoName = "Place festival";
    const string LostChildErrand = "Assets/Data/Errands/FestivalLostChild.asset";
    const string OfferMarker = "Assets/Prefab/OfferMarker.prefab";
    const int CrowdSize = 55;
    static readonly string[] StallItems = { "Takoyaki", "Yakisoba", "CottonCandy", "RingoAme" };
    static readonly string[] StallLabels = { "Takoyaki", "Yakisoba", "Cotton candy", "Candy apple" };
    static readonly string[] Looks = { "Housewife", "OldMan", "Father", "Teen", "Commuter", "Kid", "Tourist", "Parasol" };   // no school uniforms at night

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Festival")]
    public static void Place()
    {
        if (!File.Exists(CsvPath)) { Debug.LogWarning("Festival: " + CsvPath + " missing. Run town_map.py."); return; }

        GameObject go = GameObject.Find(Name);
        if (go == null) { go = new GameObject(Name); Undo.RegisterCreatedObjectUndo(go, UndoName); }
        Festival festival = go.GetComponent<Festival>();
        if (festival == null) festival = Undo.AddComponent<Festival>(go);
        foreach (string child in new[] { "Sites", "Crowd" })
        {
            Transform old = go.transform.Find(child);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        }
        Transform sitesRoot = Make("Sites", go.transform, Vector2.zero).transform;

        // Rows: Site, Kind, X, Y, W, H, Label
        Dictionary<string, Festival.Site> sites = new Dictionary<string, Festival.Site>();
        Dictionary<Festival.Site, List<Rect>> areas = new Dictionary<Festival.Site, List<Rect>>();
        List<Festival.Site> order = new List<Festival.Site>();
        int stalls = 0;
        string[] lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            string[] v = lines[i].Split(',');
            if (v.Length < 7) continue;
            string id = v[0].Trim(), kind = v[1].Trim();
            Vector2 at = new Vector2(F(v[2]), F(v[3]));
            if (!sites.TryGetValue(id, out Festival.Site site))
            {
                GameObject siteRoot = Make("Site " + id, sitesRoot, Vector2.zero);
                site = new Festival.Site { id = id, root = siteRoot };
                sites[id] = site;
                areas[site] = new List<Rect>();
                order.Add(site);
            }
            Transform parent = site.root.transform;

            switch (kind)
            {
                case "Area":   // the street (with its name), then its branches
                    areas[site].Add(new Rect(at.x, at.y, F(v[4]), F(v[5])));
                    if (!string.IsNullOrWhiteSpace(v[6])) site.placeName = v[6].Trim();
                    break;
                case "Yatai":
                {
                    // Label "Kind:View" (town_map.py): which stall and which side faces the street (F/B/L/R)
                    string[] tag = v[6].Trim().Split(':');
                    string stallKind = tag.Length == 2 ? tag[0] : StallItems[stalls % StallItems.Length];
                    string view = tag.Length == 2 ? tag[1] : "F";
                    stalls++;
                    int n = System.Array.IndexOf(StallItems, stallKind);   // -1: a stall for the look (goldfish, masks)
                    GameObject stall = Make("Yatai " + stallKind, parent, at);
                    stall.AddComponent<SortingGroup>();
                    Art(stall.transform, "Yatai" + stallKind + view);
                    Light(stall.transform, new Color(1f, 0.8f, 0.55f), 0.8f, 3f);
                    BoxCollider2D trig = stall.AddComponent<BoxCollider2D>();
                    trig.isTrigger = true;
                    // the counter side, where the player stands
                    trig.size = view == "L" || view == "R" ? new Vector2(1f, 2f) : new Vector2(2f, 1f);
                    trig.offset = view == "B" ? new Vector2(0f, 1.3f) : view == "L" ? new Vector2(-0.9f, 1f)
                                : view == "R" ? new Vector2(0.9f, 1f) : new Vector2(0f, -0.3f);
                    BoxCollider2D solid = stall.AddComponent<BoxCollider2D>();   // W x H along the street, so a
                    solid.size = new Vector2(F(v[4]) * 0.9f, F(v[5]) * 0.5f);   // north-south street keeps its middle lane
                    solid.offset = new Vector2(0f, solid.size.y / 2f + 0.1f);
                    if (n < 0) { Object.DestroyImmediate(trig); break; }
                    ShopItem shop = stall.AddComponent<ShopItem>();
                    shop.itemId = StallItems[n];
                    shop.shopId = "Festival";
                    shop.payAtCounter = false;              // paid on the spot
                    shop.promptFormat = "[E] Buy {0}";
                    shop.idleLabel = StallLabels[n];
                    break;
                }
                case "Pole":   // entrance poles at both ends of the street
                {
                    GameObject pole = Make("Festival Pole", parent, at);
                    pole.AddComponent<SortingGroup>();
                    Art(pole.transform, "FestivalPole");
                    Light(pole.transform, new Color(1f, 0.45f, 0.35f), 0.7f, 2f);
                    BoxCollider2D foot = pole.AddComponent<BoxCollider2D>();
                    foot.size = new Vector2(0.4f, 0.3f);
                    foot.offset = new Vector2(0f, 0.15f);
                    break;
                }
                case "Chochin":
                {
                    GameObject lantern = Make("Chochin", parent, at);
                    lantern.AddComponent<SortingGroup>();
                    Art(lantern.transform, "Chochin");
                    Light(lantern.transform, new Color(1f, 0.45f, 0.35f), 0.7f, 1.5f);
                    break;
                }
                case "Centre":
                {
                    Make("Centre", parent, at).AddComponent<NavTarget>().targetId = "Festival";
                    break;
                }
                case "Mother":   // the lost child's mother, a little off the crowd
                {
                    GameObject mother = Make("Lost Child Mother", parent, at);
                    mother.AddComponent<NavTarget>().targetId = "FestivalMother";
                    Spot(mother, "LostChildParent", "Housewife", "Worried mother");
                    SpotErrandGiver giver = mother.AddComponent<SpotErrandGiver>();
                    giver.errand = AssetDatabase.LoadAssetAtPath<ErrandData>(LostChildErrand);
                    if (giver.errand == null) Debug.LogWarning("Festival: " + LostChildErrand + " missing (Otsukai > Content > Create Festival Errands).");
                    giver.shoutLines = new[] { "Yu-kun! Where are you?!" };
                    GameObject markerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OfferMarker);
                    if (markerPrefab != null)
                    {
                        GameObject marker = (GameObject)PrefabUtility.InstantiatePrefab(markerPrefab, mother.transform);
                        marker.transform.localPosition = new Vector3(0f, 2.4f, 0f);
                        marker.SetActive(false);
                        giver.marker = marker;
                    }
                    break;
                }
                case "LostArea":   // where the arrow points while the child is being searched for
                    Make("Lost Area", parent, at).AddComponent<NavTarget>().targetId = "FestivalLostArea";
                    break;
                case "LostChild":
                {
                    GameObject child = Make("Lost Child", parent, at);
                    Spot(child, "LostChild", "Kid", "Crying child")
                        .callLines = new[] { "Waaah... Mama!", "Mama... where are you?" };
                    child.AddComponent<Follower>().followerId = "LostChild";   // follows once found (step 2)
                    child.AddComponent<Fidget>();
                    break;
                }
            }
        }
        foreach (Festival.Site s in order) { s.areas = areas[s].ToArray(); s.root.SetActive(false); }

        // Crowd
        GameObject crowdRoot = Make("Crowd", go.transform, Vector2.zero);
        Transform[] crowd = new Transform[CrowdSize];
        for (int i = 0; i < CrowdSize; i++)
            crowd[i] = SupaSalePlacer.Shopper(crowdRoot.transform, "Visitor " + (i + 1), Looks[i % Looks.Length], Vector2.zero);

        Undo.RecordObject(festival, UndoName);
        festival.sites = order.ToArray();
        festival.crowd = crowd;
        EditorSceneManager.MarkSceneDirty(go.scene);
        Debug.Log("Festival: " + order.Count + " sites, " + stalls + " stalls, " + CrowdSize + " visitors.", go);
    }

    static GameObject Make(string name, Transform parent, Vector2 at)
    {
        GameObject go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        go.transform.SetParent(parent, false);
        go.transform.position = at;
        return go;
    }

    // An errand spot with a person (sprite), shown all festival long
    static ErrandSpot Spot(GameObject go, string targetId, string look, string label)
    {
        BoxCollider2D trig = go.AddComponent<BoxCollider2D>();
        trig.isTrigger = true;
        trig.size = new Vector2(1.5f, 1.5f);
        ErrandSpot spot = go.AddComponent<ErrandSpot>();
        spot.targetId = targetId;
        spot.promptText = "[E] Talk";
        GameObject person = Make("Person", go.transform, go.transform.position);
        person.AddComponent<SortingGroup>();
        Art(person.transform, "Ambient_" + look);
        person.name = label;
        return spot;
    }

    static void Art(Transform parent, string key)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + key + ".png");
        if (sprite == null) { Debug.LogWarning("Festival: " + Sprites + key + ".png missing."); return; }
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = new Vector3(0f, sprite.bounds.size.y / 2f, 0f);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;
    }

    static void Light(Transform parent, Color color, float intensity, float radius)
    {
        GameObject go = new GameObject("Light");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightOuterRadius = radius;
        light.pointLightInnerRadius = radius * 0.3f;
    }

    static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
}

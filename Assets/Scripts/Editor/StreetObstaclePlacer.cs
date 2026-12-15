using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Otsukai > Town > Place Street Obstacles: one "Incident_<Id>" object per street obstacle incident (StreetObstacle:
// Bicycle, Truck, SchoolGroup, Mikoshi, Uchimizu, LostTourist, BaseballTeam, TourGroup; CrowThief: Crow). The hidden "Body" / "Crow" /
// "Drop Template" children are rebuilt on every run from the specs below (temp sprites); the root components keep
// what was tuned in the Inspector except the references. Undo works. Also fills the incident pools.
public static class StreetObstaclePlacer
{
    const string Temp = "Assets/Art/TempSprites/Temp_";
    const string UndoName = "Place street obstacles";

    struct Part { public string sprite; public Vector2 at; public int order; public Part(string s, float x, float y, int o = 0) { sprite = s; at = new Vector2(x, y); order = o; } }

    struct Spec
    {
        public string id;
        public StreetObstacle.Kind kind;
        public Part[] parts;
        public Vector2 colliderSize, colliderOffset;
        public bool solid, trigger, face, turn, chase;
        public float speed, travel, stay, every, ahead, knockback, hold, slow, touch, scatter, bob, pauseEvery, pauseSeconds;
        public string[] appear, touched, replies;
        public string leader;   // sprite key of the part that walks in front
    }

    static readonly Spec[] Specs =
    {
        new Spec { id = "Bicycle", kind = StreetObstacle.Kind.Along, parts = new[] { new Part("Bicycle", 0f, 0f) },
                   colliderSize = new Vector2(1.6f, 0.8f), colliderOffset = new Vector2(0f, 0.4f), trigger = true, face = true,
                   speed = 6f, travel = 26f, every = 12f, ahead = 12f, knockback = 1.5f, hold = 0.6f, touch = 1f,
                   appear = new[] { "Ring ring!" }, touched = new[] { "Watch out!" } },
        new Spec { id = "Truck", kind = StreetObstacle.Kind.Parked, parts = new[] { new Part("Truck", 0f, -2f) },
                   colliderSize = new Vector2(1.8f, 3.8f), colliderOffset = Vector2.zero, solid = true, turn = true,
                   stay = 10f, every = 20f, ahead = 10f, appear = new[] { "Beep, beep! Backing up!" } },
        new Spec { id = "SchoolGroup", kind = StreetObstacle.Kind.Along,
                   parts = new[] { new Part("Ambient_Kid", -0.7f, 0.6f), new Part("NPC_Sibling", 0f, 0.7f), new Part("Ambient_Kid", 0.7f, 0.5f),
                                   new Part("NPC_Sibling", -0.4f, 0f), new Part("Ambient_Kid", 0.4f, 0.1f),
                                   new Part("Ambient_Kid", -0.7f, -0.5f), new Part("NPC_Sibling", 0.6f, -0.5f) },
                   colliderSize = new Vector2(2.2f, 1.8f), colliderOffset = new Vector2(0f, 0.1f), solid = true,
                   speed = 1.2f, travel = 20f, every = 18f, ahead = 10f, scatter = 0.35f, bob = 0.06f },
        new Spec { id = "Mikoshi", kind = StreetObstacle.Kind.Along,
                   parts = new[] { new Part("Ambient_Athlete", -1f, 0.6f), new Part("Ambient_Athlete", 1f, 0.6f),
                                   new Part("Mikoshi", 0f, 0.4f, 1),
                                   new Part("Ambient_Athlete", -1f, -0.5f, 2), new Part("Ambient_Athlete", 1f, -0.5f, 2) },
                   colliderSize = new Vector2(3f, 2.4f), colliderOffset = new Vector2(0f, 0.2f), solid = true,
                   speed = 1f, travel = 24f, every = 25f, ahead = 12f, bob = 0.08f, appear = new[] { "Wasshoi! Wasshoi!" } },
        new Spec { id = "Uchimizu", kind = StreetObstacle.Kind.Zone,
                   parts = new[] { new Part("Puddle", 0f, -1f, -50), new Part("Ambient_Shopkeeper", 1.4f, -0.5f) },
                   colliderSize = new Vector2(2f, 2f), colliderOffset = Vector2.zero, trigger = true,
                   stay = 15f, every = 20f, ahead = 8f, slow = 0.5f, appear = new[] { "Sorry, I'm splashing water!" } },
        new Spec { id = "LostTourist", kind = StreetObstacle.Kind.Along, parts = new[] { new Part("Ambient_Tourist", 0f, 0f) },
                   colliderSize = Vector2.zero, chase = true,
                   speed = 3f, travel = 30f, every = 20f, ahead = 10f, hold = 4f, touch = 1f,
                   appear = new[] { "Excuse me!" }, touched = new[] { "Where is the castle?", "Thank you!" },
                   replies = new[] { "The castle? Go {0} from here, then take the stone stairs up the hill. You can't miss it!" } },
        new Spec { id = "BaseballTeam", kind = StreetObstacle.Kind.Along,
                   parts = new[] { new Part("BaseballKid", -0.6f, 0.5f), new Part("BaseballKid", 0.5f, 0.6f),
                                   new Part("BaseballKid", 0f, 0f), new Part("BaseballKid", -0.6f, -0.5f),
                                   new Part("BaseballKid", 0.6f, -0.4f), new Part("BaseballKid", 1.2f, 0.1f) },
                   colliderSize = new Vector2(2.4f, 1.6f), colliderOffset = new Vector2(0f, 0.1f), trigger = true, face = true,
                   speed = 3.2f, travel = 26f, every = 20f, ahead = 12f, knockback = 1f, hold = 0.3f, touch = 1.2f,
                   scatter = 0.3f, bob = 0.12f, appear = new[] { "Fight! Fight! Oh!" }, touched = new[] { "Sorry!" } },
        new Spec { id = "TourGroup", kind = StreetObstacle.Kind.Along,
                   parts = new[] { new Part("Ambient_Tourist", -0.8f, 0.5f), new Part("Ambient_Tourist", 0.3f, 0.6f),
                                   new Part("Ambient_Tourist", -0.2f, -0.1f), new Part("Ambient_Tourist", 0.9f, 0f),
                                   new Part("Ambient_Tourist", -0.6f, -0.6f), new Part("Ambient_Tourist", 0.5f, -0.6f),
                                   new Part("TourGuide", 1.6f, 0f) }, leader = "TourGuide",
                   colliderSize = new Vector2(2.6f, 1.8f), colliderOffset = new Vector2(0f, 0.1f), solid = true, face = true,
                   speed = 0.8f, travel = 20f, every = 25f, ahead = 12f, scatter = 0.4f, bob = 0.04f,
                   pauseEvery = 5f, pauseSeconds = 3f, appear = new[] { "Wow, so pretty! Let's take a picture!" } },
    };

    [MenuItem("Otsukai/Town/Rebuild Steps/Place Street Obstacles")]
    public static void Place()
    {
        foreach (Spec s in Specs) Build(s);
        BuildCrow();
        IncidentPoolTool.Fill();
        Debug.Log("Street obstacles: " + (Specs.Length + 1) + " incident objects ready.");
    }

    static GameObject Root(string id)
    {
        string name = "Incident_" + id;
        GameObject go = GameObject.Find(name);
        if (go == null)
        {
            go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
        }
        return go;
    }

    static GameObject FreshChild(GameObject root, string name)
    {
        Transform old = root.transform.Find(name);
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        GameObject child = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(child, UndoName);
        Undo.SetTransformParent(child.transform, root.transform, UndoName);
        return child;
    }

    static Sprite Load(string key)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Temp + key + ".png");
        if (sprite == null) Debug.LogWarning("Street obstacles: " + Temp + key + ".png missing.");
        return sprite;
    }

    static void Build(Spec s)
    {
        GameObject root = Root(s.id);
        bool isNew = root.GetComponent<StreetObstacle>() == null;
        StreetObstacle so = isNew ? Undo.AddComponent<StreetObstacle>(root) : root.GetComponent<StreetObstacle>();

        GameObject body = FreshChild(root, "Body");
        Rigidbody2D rb = body.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;   // moves through walls at the street sides, pushes the player
        body.AddComponent<SortingGroup>();
        var faces = new System.Collections.Generic.List<SpriteRenderer>();
        SpriteRenderer leaderRenderer = null;
        foreach (Part part in s.parts)
        {
            Sprite sprite = Load(part.sprite);
            GameObject v = new GameObject(part.sprite);
            v.transform.SetParent(body.transform, false);
            // people stand on their feet at the part position; the sprite pivot is its centre
            v.transform.localPosition = new Vector3(part.at.x, part.at.y + (sprite != null ? sprite.bounds.size.y / 2f : 1f), 0f);
            SpriteRenderer sr = v.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = part.order;
            if (s.face) faces.Add(sr);
            if (part.sprite == s.leader) leaderRenderer = sr;
        }
        if (s.colliderSize != Vector2.zero)
        {
            BoxCollider2D box = body.AddComponent<BoxCollider2D>();
            box.size = s.colliderSize;
            box.offset = s.colliderOffset;
            box.isTrigger = !s.solid;
        }
        body.SetActive(false);

        Undo.RecordObject(so, UndoName);
        so.incidentId = s.id;
        so.kind = s.kind;
        so.body = rb;
        so.faceRenderers = faces.ToArray();
        so.turnOnVerticalStreet = s.turn;
        so.chasePlayer = s.chase;
        so.leader = leaderRenderer;
        if (isNew)   // tuning values only on the first run, so Inspector changes survive a re-run
        {
            so.speed = s.speed; so.travelTiles = s.travel; so.staySeconds = s.stay; so.everySeconds = s.every;
            so.onFestivalStreet = s.id == "Mikoshi";   // only during a festival, on its street
            so.aheadTiles = s.ahead; so.knockbackTiles = s.knockback; so.holdSeconds = s.hold;
            if (s.slow > 0f) so.slowFactor = s.slow;
            if (s.touch > 0f) so.touchRadius = s.touch;
            so.appearLines = s.appear ?? new string[0];
            so.touchLines = s.touched ?? new string[0];
        }
        bool oldReply = so.playerReplyLines != null && so.playerReplyLines.Length == 1 && so.playerReplyLines[0] == "It's up the hill, over there!";
        if (isNew || oldReply || so.playerReplyLines == null || so.playerReplyLines.Length == 0) so.playerReplyLines = s.replies ?? new string[0];
        // crowd values are new: also filled on objects made before they existed (while still at zero)
        if (isNew || (so.scatterTiles == 0f && so.bobHeight == 0f && so.pauseEvery == 0f))
        {
            so.scatterTiles = s.scatter; so.bobHeight = s.bob; so.pauseEvery = s.pauseEvery;
            if (s.pauseSeconds > 0f) so.pauseSeconds = s.pauseSeconds;
        }
        EditorSceneManager.MarkSceneDirty(root.scene);
    }

    static void BuildCrow()
    {
        GameObject root = Root("Crow");
        CrowThief crow = root.GetComponent<CrowThief>();
        if (crow == null) crow = Undo.AddComponent<CrowThief>(root);

        GameObject bird = FreshChild(root, "Crow");
        SpriteRenderer birdRenderer = bird.AddComponent<SpriteRenderer>();
        birdRenderer.sprite = Load("Crow");
        birdRenderer.sortingOrder = 100;   // flies over everything
        bird.SetActive(false);

        GameObject drop = FreshChild(root, "Drop Template");
        drop.AddComponent<SpriteRenderer>();
        Pickup pickup = drop.AddComponent<Pickup>();
        pickup.promptText = "[E] Pick it up";
        drop.SetActive(false);

        Undo.RecordObject(crow, UndoName);
        crow.crow = bird.transform;
        crow.crowRenderer = birdRenderer;
        crow.dropTemplate = pickup;
        EditorSceneManager.MarkSceneDirty(root.scene);
    }
}

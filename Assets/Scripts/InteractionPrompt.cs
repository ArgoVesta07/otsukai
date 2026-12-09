using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(100)]   // runs after CameraFollow to prevent shaking
public class InteractionPrompt : MonoBehaviour
{
    static InteractionPrompt instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text label;

    sealed class Candidate
    {
        public MonoBehaviour owner;
        public string text;
        public Transform target;
        public bool asLabel;
    }

    [Header("Position")]
    [SerializeField] float gap = 0.15f;            // gap between the panel and the object (world units)
    [SerializeField] float moveSpeed = 12f;        // panel side-switching speed
    [SerializeField] float switchMargin = 0.2f;    // higher values make switching harder (prevents flickering)
    [SerializeField] float screenMargin = 20f;     // minimum distance from the edge of the screen (pixels)

    [Header("Name label style (ShowLabel: objects with nothing to do)")]
    [SerializeField] Color labelTextColor = new Color(1f, 1f, 1f, 0.85f);
    [SerializeField, Range(0f, 1f)] float labelPanelAlpha = 0.6f;
    [SerializeField] float labelFontScale = 0.85f;

    static readonly Vector2[] sides =
    {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right
    };

    RectTransform panelRect;
    Vector2 defaultAnchoredPos;
    Transform target;
    Transform player;
    Vector2 targetExtents;       // half the object's width and height (world units)
    Vector2 targetCenterOffset;  // object's center relative to its position
    Vector2 offsetNow;
    int currentSide;
    readonly List<Candidate> candidates = new List<Candidate>();
    MonoBehaviour shownOwner;
    string shownText;
    bool shownAsLabel;

    // The normal look, remembered so ShowLabel can be undone
    Graphic panelGraphic;
    Color normalPanelColor;
    Color normalTextColor;
    float normalFontSize;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        panelRect = panel.GetComponent<RectTransform>();
        defaultAnchoredPos = panelRect.anchoredPosition;

        panelGraphic = panel.GetComponent<Graphic>();
        if (panelGraphic != null) normalPanelColor = panelGraphic.color;
        normalTextColor = label.color;
        normalFontSize = label.fontSize;

        panel.SetActive(false);
    }

    /// <summary>Registers an actionable prompt and positions it beside its interaction target.</summary>
    public static void Show(string text, MonoBehaviour owner, Transform target = null, int priority = 0)
    {
        Open(text, owner, target, priority, false);
    }

    // A quieter version for just naming an object ("Postbox"). Style is set in the Inspector.
    /// <summary>Registers a non-actionable label with lower focus priority than actionable prompts.</summary>
    public static void ShowLabel(string text, MonoBehaviour owner, Transform target = null, int priority = 0)
    {
        Open(text, owner, target, priority - 1, true);
    }

    static void Open(string text, MonoBehaviour owner, Transform target, int priority, bool asLabel)
    {
        if (owner == null || string.IsNullOrEmpty(text))
        {
            Hide(owner);
            return;
        }

        float distanceSquared = 0f;
        if (target != null && instance != null)
        {
            instance.FindPlayer();
            if (instance.player != null)
                distanceSquared = ((Vector2)target.position - (Vector2)instance.player.position).sqrMagnitude;
        }

        InteractionState.Register(owner, priority, distanceSquared);
        if (instance != null)
        {
            Candidate candidate = new Candidate
            {
                owner = owner,
                text = text,
                target = target,
                asLabel = asLabel
            };
            int existingIndex = instance.candidates.FindIndex(item => item.owner == owner);
            if (existingIndex >= 0) instance.candidates[existingIndex] = candidate;
            else instance.candidates.Add(candidate);
            instance.RefreshFocus();
        }
    }

    void ApplyStyle(bool asLabel)
    {
        label.color = asLabel ? labelTextColor : normalTextColor;
        label.fontSize = asLabel ? normalFontSize * labelFontScale : normalFontSize;

        if (panelGraphic != null)
        {
            Color c = normalPanelColor;
            if (asLabel) c.a *= labelPanelAlpha;
            panelGraphic.color = c;
        }
    }

    /// <summary>Removes the prompt candidate owned by an interactable.</summary>
    public static void Hide(MonoBehaviour owner)
    {
        if (owner == null) return;

        InteractionState.Unregister(owner);
        if (instance == null) return;

        instance.candidates.RemoveAll(candidate => candidate.owner == owner);
        instance.RefreshFocus();
    }

    void LateUpdate()
    {
        PruneCandidates();
        RefreshFocus();
        if (!panel.activeSelf) return;

        if (target != null)
        {
            FindPlayer();
            UpdateSide();

            Vector2 desired = OffsetForSide(currentSide);
            float t = 1f - Mathf.Exp(-moveSpeed * Time.deltaTime);
            offsetNow = Vector2.Lerp(offsetNow, desired, t);
        }

        UpdatePosition();
    }

    void PruneCandidates()
    {
        for (int i = candidates.Count - 1; i >= 0; i--)
        {
            Candidate candidate = candidates[i];
            if (candidate.owner != null && candidate.owner.isActiveAndEnabled) continue;

            InteractionState.Unregister(candidate.owner);
            candidates.RemoveAt(i);
        }
    }

    void RefreshFocus()
    {
        Candidate candidate = null;
        MonoBehaviour owner = InteractionState.FocusedOwner as MonoBehaviour;
        if (owner != null)
            candidate = candidates.Find(item => item.owner == owner);

        if (candidate == null)
        {
            shownOwner = null;
            shownText = null;
            shownAsLabel = false;
            target = null;
            if (panel.activeSelf) panel.SetActive(false);
            return;
        }

        if (shownOwner == candidate.owner && shownText == candidate.text &&
            shownAsLabel == candidate.asLabel && target == candidate.target)
            return;

        shownOwner = candidate.owner;
        shownText = candidate.text;
        shownAsLabel = candidate.asLabel;
        ApplyStyle(candidate.asLabel);
        label.text = Loc.T(candidate.text);
        target = candidate.target;
        panel.SetActive(true);

        if (target != null)
        {
            MeasureTarget();
            FindPlayer();
            currentSide = BestSide();
            offsetNow = OffsetForSide(currentSide);
        }

        UpdatePosition();
    }

    void FindPlayer()
    {
        if (player == null)
        {
            var p = FindAnyObjectByType<PlayerMovement>();
            if (p != null) player = p.transform;
        }
    }

    // Measure the object: use the sprite first, then the collider, or 1x1 if neither exists.
    void MeasureTarget()
    {
        Bounds b;
        var r = target.GetComponentInChildren<Renderer>();

        if (r != null)
        {
            b = r.bounds;
        }
        else
        {
            var c = target.GetComponentInChildren<Collider2D>();
            b = c != null ? c.bounds : new Bounds(target.position, Vector3.one);
        }

        targetExtents = new Vector2(b.extents.x, b.extents.y);
        targetCenterOffset = (Vector2)b.center - (Vector2)target.position;
    }

    // Score each side: the more it points "from the player to the object," the better.
    int BestSide()
    {
        if (player == null || target == null) return 0;

        Vector2 away = target.position - player.position;
        if (away.sqrMagnitude < 0.0001f) return currentSide;
        away.Normalize();

        int best = 0;
        float bestScore = float.MinValue;
        for (int i = 0; i < sides.Length; i++)
        {
            float score = Vector2.Dot(sides[i], away);
            if (score > bestScore)
            {
                bestScore = score;
                best = i;
            }
        }
        return best;
    }

    void UpdateSide()
    {
        if (player == null) return;

        Vector2 away = target.position - player.position;
        if (away.sqrMagnitude < 0.0001f) return;
        away.Normalize();

        int best = BestSide();
        float bestScore = Vector2.Dot(sides[best], away);
        float currentScore = Vector2.Dot(sides[currentSide], away);

        // Switch sides only when the new side is clearly better (prevents flickering diagonally).
        if (best != currentSide && bestScore > currentScore + switchMargin)
            currentSide = best;
    }

    // Half the panel size in world units (orthographic camera).
    Vector2 PanelHalfWorld(Camera cam)
    {
        float pixelsPerUnit = Screen.height / (2f * cam.orthographicSize);

        return new Vector2(
            panelRect.rect.width * panelRect.lossyScale.x,
            panelRect.rect.height * panelRect.lossyScale.y) * 0.5f / pixelsPerUnit;
    }

    Vector2 OffsetForSide(int side)
    {
        Camera cam = Camera.main;
        Vector2 panelHalf = cam != null ? PanelHalfWorld(cam) : Vector2.zero;

        float horizontal = targetExtents.x + panelHalf.x + gap;
        float vertical = targetExtents.y + panelHalf.y + gap;

        Vector2 dir = sides[side];
        return targetCenterOffset + new Vector2(dir.x * horizontal, dir.y * vertical);
    }

    void UpdatePosition()
    {
        if (target == null)
        {
            panelRect.anchoredPosition = defaultAnchoredPos;
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 world = target.position + (Vector3)offsetNow;
        Vector3 screen = cam.WorldToScreenPoint(world);

        // Keep the panel inside the screen.
        Vector2 half = new Vector2(
            panelRect.rect.width * panelRect.lossyScale.x,
            panelRect.rect.height * panelRect.lossyScale.y) * 0.5f;

        screen.x = Mathf.Clamp(screen.x, half.x + screenMargin, Screen.width - half.x - screenMargin);
        screen.y = Mathf.Clamp(screen.y, half.y + screenMargin, Screen.height - half.y - screenMargin);

        panelRect.position = screen;
    }
}
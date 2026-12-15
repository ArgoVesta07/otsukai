using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogBox : MonoBehaviour
{
    static DialogBox instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text bodyText;   // Overflow must be set to Page in the Inspector
    [SerializeField] TMP_Text nextHint;   // optional "▼ E", blinks while the box is open

    string[] lines;
    int index;
    Action onFinished;
    bool selfDriven;   // opened by OpenOwn: the box takes E itself (no NPC is talking)
    int openedFrame;

    /// <summary>Opens the box with nobody to drive it (errand lines): it locks the player, advances on E
    /// and unlocks after the last line.</summary>
    public static void OpenOwn(string speaker, string[] newLines, Action finished = null)
    {
        if (instance == null) { finished?.Invoke(); return; }
        InteractionState.IsInteracting = true;
        Open(speaker, newLines, () => { InteractionState.IsInteracting = false; finished?.Invoke(); });
        instance.selfDriven = true;
        instance.openedFrame = Time.frameCount;   // the E press that finished the step must not skip line 1
    }

    void Update()
    {
        if (nextHint != null && panel.activeSelf)
            nextHint.alpha = 0.35f + 0.65f * Mathf.PingPong(Time.unscaledTime * 1.5f, 1f);
        if (!selfDriven || !panel.activeSelf || Time.frameCount == openedFrame) return;
        var k = Keyboard.current;
        if (k != null && k.eKey.wasPressedThisFrame && InteractionState.TryUseInteract(this, true)) Next();
    }

    public static bool IsOpen => instance != null && instance.panel.activeSelf;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        panel.SetActive(false);
    }

    // Opens the box and shows the first line. onFinished runs after the last line.
    public static void Open(string speaker, string[] newLines, Action finished = null)
    {
        if (instance == null)
        {
            Debug.LogWarning("DialogBox was not found!");
            finished?.Invoke();
            return;
        }

        instance.selfDriven = false;   // an NPC drives it (OpenOwn sets this back)
        instance.nameText.text = Loc.T(speaker);
        instance.lines = Loc.T(newLines);   // dialogue comes straight from the Inspector
        instance.index = 0;
        instance.onFinished = finished;
        instance.panel.SetActive(true);   // must be active before measuring the text
        instance.ShowLine();
    }

    // Next page of the current line, or the next line, or close after the last one.
    public static void Next()
    {
        if (!IsOpen) return;

        // Still has pages left in this line? Show the next page first.
        if (instance.bodyText.pageToDisplay < instance.bodyText.textInfo.pageCount)
        {
            instance.bodyText.pageToDisplay++;
            return;
        }

        instance.index++;

        if (instance.index >= instance.lines.Length)
        {
            Action done = instance.onFinished;
            instance.Close();
            done?.Invoke();
        }
        else
        {
            instance.ShowLine();
        }
    }

    // Closes the box without running onFinished.
    public static void Cancel()
    {
        if (instance != null) instance.Close();
    }

    void ShowLine()
    {
        bodyText.text = lines[index];
        bodyText.pageToDisplay = 1;

        // Update layout now so textInfo.pageCount is correct this frame
        Canvas.ForceUpdateCanvases();
        bodyText.ForceMeshUpdate();
    }

    void Close()
    {
        selfDriven = false;
        panel.SetActive(false);
        onFinished = null;
    }
}
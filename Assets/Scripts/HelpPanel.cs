using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Explains the current mode (free, classic, challenge) in a window: opens by itself the first time a mode starts
// (remembered in PlayerPrefs), and again with the key or a click on the to-do list (Button OnClick -> Toggle).
// Texts live here (en keys, ja in the Game table); the window's look lives on its UI objects.
public class HelpPanel : MonoBehaviour
{
    [SerializeField] GameObject window;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Key toggleKey = Key.H;
    [SerializeField] string seenKeyPrefix = "Otsukai_HelpSeen_";

    [GameText] [SerializeField] string freeTitle = "Free mode";
    [GameText] [SerializeField, TextArea(3, 6)] string freeBody =
        "Walk around town as you like. Go to a mode board to start Classic or Challenge. At night, go home and sleep.";
    [GameText] [SerializeField] string classicTitle = "Classic mode";
    [GameText] [SerializeField, TextArea(3, 6)] string classicBody =
        "Your family asks you for errands (★, gold) a few times a day. Town requests (blue) are optional. " +
        "An errand only lasts until the time of day changes. The minimap and the distance show the way. " +
        "[Q] switches the errand you follow, [Tab] opens the memo.";
    [GameText] [SerializeField] string challengeTitle = "Challenge mode";
    [Tooltip("{0} = misses allowed")]
    [GameText] [SerializeField, TextArea(3, 6)] string challengeBody =
        "Every time of day: one errand (★) and town requests up to the quota. Each one you can't finish is a miss; " +
        "{0} misses and the game is over. Every finished one adds to your score. Requests start as soon as you talk.";

    [Tooltip("Added under the challenge text.")]
    [GameText] [SerializeField, TextArea(2, 4)] string challengeOrderBody =
        "★ comes first: town requests (!) open after you take the ★ errand from your family. " +
        "Street troubles (spilled oranges and so on) can be helped any time.";

    string seenMode;

    void Awake()
    {
        if (window != null) window.SetActive(false);
    }

    void Update()
    {
        string mode = CurrentMode();
        if (mode != seenMode)
        {
            seenMode = mode;
            if (mode != null && PlayerPrefs.GetInt(seenKeyPrefix + mode, 0) == 0)
            {
                PlayerPrefs.SetInt(seenKeyPrefix + mode, 1);
                Show();
            }
        }

        var k = Keyboard.current;
        if (k != null && k[toggleKey].wasPressedThisFrame) Toggle();
    }

    static string CurrentMode()
    {
        if (ChallengeManager.IsActive) return "Challenge";
        if (ClassicManager.IsActive) return "Classic";
        if (WorldClock.IsActive && WorldClock.Instance.Mode == ClockMode.Free) return "Free";
        return null;   // story mode, menus
    }

    public void Toggle()
    {
        if (window != null && window.activeSelf) Hide();
        else Show();
    }

    public void Show()
    {
        if (window == null) return;
        string mode = CurrentMode() ?? "Free";
        if (mode == "Challenge")
        {
            titleText.text = Loc.T(challengeTitle);
            bodyText.text = Loc.F(challengeBody, ChallengeManager.Instance.StrikesAllowed) + "\n\n" + Loc.T(challengeOrderBody);
        }
        else
        {
            titleText.text = Loc.T(mode == "Classic" ? classicTitle : freeTitle);
            bodyText.text = Loc.T(mode == "Classic" ? classicBody : freeBody);
        }
        window.SetActive(true);
    }

    public void Hide()
    {
        if (window != null) window.SetActive(false);
    }
}

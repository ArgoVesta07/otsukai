using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

// Main menu: Start (enters town in free mode), Continue (classic from its save, only when there is one, with a line
// about it), How to Play, Quit, the challenge best score and the language switch (see LanguageToggle).
// Continue and its line are added by Otsukai > UI > Add Classic Continue To Main Menu.
// Story and Challenge are chosen in town with a ModeSelectPoint.
public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "MainScene";

    [Tooltip("Optional panel that explains the game. Hidden at start.")]
    [SerializeField] GameObject howToPlayPanel;

    [Header("Challenge best score")]
    [SerializeField] TMP_Text bestScoreText;
    [Tooltip("Entry text uses {0} = score, {1} = day. Example: Challenge best: {0} · Day {1}")]
    [SerializeField] LocalizedString bestScoreFormat;
    [Tooltip("Shown when there is no challenge record yet.")]
    [SerializeField] LocalizedString noRecordText;

    [Header("Classic save")]
    [SerializeField] GameObject continueButton;
    [SerializeField] TMP_Text continueLabel;
    [SerializeField] TMP_Text classicInfoText;
    [Tooltip("For the time-of-day names (Assets/Data/TimeOfDay.asset).")]
    [SerializeField] TimeOfDayData timeOfDay;
    [Tooltip("{0} = \"Day 3 · Afternoon\"")]
    [GameText] [SerializeField] string continueFormat = "Continue (Classic {0})";
    [GameText] [SerializeField] string dayPhaseFormat = "Day {0} · {1}";
    [Tooltip("{0} = \"Day 3 · Afternoon\", {1} = errands done")]
    [GameText] [SerializeField] string classicInfoFormat = "Classic: {0} · {1} errands done";

    LocalizedString shownText;   // the one currently feeding bestScoreText

    void Start()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    void OnEnable()
    {
        ShowBestScore();
        ShowClassicSave();
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDisable()
    {
        StopListening();
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    void OnLocaleChanged(Locale locale) => ShowClassicSave();

    void ShowClassicSave()
    {
        bool has = ClassicManager.PeekSave(out int day, out int phaseIndex, out int done);
        if (continueButton != null) continueButton.SetActive(has);
        if (!has) { if (classicInfoText != null) classicInfoText.text = ""; return; }

        TimeOfDayData.Phase phase = timeOfDay != null ? timeOfDay.Get(phaseIndex) : null;
        string label = Loc.F(dayPhaseFormat, day, phase != null ? Loc.T(phase.name) : "");
        if (continueLabel != null) continueLabel.text = Loc.F(continueFormat, label);
        if (classicInfoText != null) classicInfoText.text = Loc.F(classicInfoFormat, label, done);
    }

    // Into town, then classic goes on from its save
    public void ContinueClassic()
    {
        SaveSystem.ResetProgress();
        ClassicManager.ContinueOnLoad = true;
        SceneManager.LoadScene(gameSceneName);
    }

    void ShowBestScore()
    {
        StopListening();
        if (bestScoreText == null) return;

        int best = ChallengeManager.BestScore;
        LocalizedString next = best > 0 ? bestScoreFormat : noRecordText;

        if (next == null || next.IsEmpty)
        {
            Debug.LogWarning("MainMenu: best score text is not set to a table entry.");
            bestScoreText.text = "";
            return;
        }

        if (best > 0)
            next.Arguments = new object[] { best, ChallengeManager.BestDay };

        shownText = next;
        shownText.StringChanged += SetBestScoreText;   // runs now and again on every language change
    }

    void StopListening()
    {
        if (shownText != null)
            shownText.StringChanged -= SetBestScoreText;
        shownText = null;
    }

    void SetBestScoreText(string value)
    {
        if (bestScoreText != null)
            bestScoreText.text = value;
    }

    public void StartGame()
    {
        SaveSystem.ResetProgress();
        ClassicManager.ContinueOnLoad = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenHowToPlay()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
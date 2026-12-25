using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Everything on screen around the play area. It only shows things and reports clicks.</summary>
public class GameHud : MonoBehaviour
{
    [SerializeField] private TMP_Text levelNumber;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text hint;
    [SerializeField] private TMP_Text nodeCount;
    [SerializeField] private TMP_Text time;
    [SerializeField] private TMP_Text runLabel;
    [SerializeField] private TMP_Text speedLabel;
    [SerializeField] private Button runButton;
    [SerializeField] private Button speedButton;
    [SerializeField] private Button clearButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button helpButton;
    [SerializeField] private TMP_Text helpLabel;

    [Header("Level complete")]
    [SerializeField] private GameObject completePanel;
    [SerializeField] private TMP_Text completeTitle;
    [SerializeField] private TMP_Text completeText;
    [SerializeField] private TMP_Text nextLabel;
    [SerializeField] private TMP_Text keepPlayingLabel;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button keepPlayingButton;
    [SerializeField] private Button completeMenuButton;

    public event Action RunClicked;
    public event Action SpeedClicked;
    public event Action ClearClicked;
    public event Action MenuClicked;
    public event Action SkipClicked;
    public event Action NextClicked;
    public event Action KeepPlayingClicked;

    private string levelHint;
    private string levelHelp;
    private bool canSkip;
    private bool helpShown;
    private float messageUntil;

    private void Awake()
    {
        runButton.onClick.AddListener(() => RunClicked?.Invoke());
        speedButton.onClick.AddListener(() => SpeedClicked?.Invoke());
        clearButton.onClick.AddListener(() => ClearClicked?.Invoke());
        menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        helpButton.onClick.AddListener(OnHelpClicked);
        completeMenuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        nextButton.onClick.AddListener(() => NextClicked?.Invoke());
        keepPlayingButton.onClick.AddListener(() => KeepPlayingClicked?.Invoke());
        completePanel.SetActive(false);
        ShowRunning(false);
        ShowSpeed(1);
    }

    private void Update()
    {
        if (messageUntil > 0f && Time.time > messageUntil)
        {
            messageUntil = 0f;
            hint.text = levelHint;
        }
    }

    public void ShowLevel(int index, LevelDefinition level, bool skippable)
    {
        levelNumber.text = (index + 1).ToString();
        title.text = level.title;
        levelHint = level.hint;
        levelHelp = level.help;
        canSkip = skippable;
        hint.text = levelHint;
    }

    // The first click shows a clearer hint, after that the button offers to move on.
    private void OnHelpClicked()
    {
        if (helpShown)
        {
            SkipClicked?.Invoke();
            return;
        }
        helpShown = true;
        levelHint = levelHelp;
        hint.text = levelHint;
        messageUntil = 0f;
        helpLabel.text = "Skip";
        helpButton.gameObject.SetActive(canSkip);
    }

    public void ShowMessage(string message)
    {
        hint.text = message;
        messageUntil = Time.time + 3f;
    }

    public void ShowNodeCount(int nodes, int par) => nodeCount.text = $"nodes {nodes}   goal {par}";

    public void ShowTime(float seconds) => time.text = $"{seconds:0.0}s";

    public void ShowSpeed(int speed) => speedLabel.text = speed + "x";

    public void ShowRunning(bool running)
    {
        runLabel.text = running ? "Reset" : "Run";
        clearButton.interactable = !running;
        completePanel.SetActive(false);
    }

    public void ShowComplete(LevelDefinition level, int nodes, float seconds, bool hasNext)
    {
        completePanel.SetActive(true);
        completeTitle.text = hasNext ? "Level complete!" : "You taught them everything!";
        string result = $"{nodes} nodes in {seconds:0.0} seconds.";
        string praise = nodes <= level.par
            ? "That is as tidy as it gets!"
            : $"It can be done with {level.par}.";
        string thanks = hasNext ? "" : "\nThe fuzzies finally know what to do. Thanks for playing!";
        completeText.text = $"{result} {praise}{thanks}";
        keepPlayingLabel.text = nodes <= level.par ? "Play again" : "Try a tidier way";
        nextLabel.text = hasNext ? "Next level" : "Finish";
    }
}

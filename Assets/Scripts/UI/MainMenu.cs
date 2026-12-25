using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Title screen and level select.</summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject titlePage;
    [SerializeField] private GameObject levelsPage;
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text playLabel;
    [SerializeField] private Button levelsButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private TMP_Text soundLabel;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button eraseButton;
    [SerializeField] private TMP_Text eraseLabel;
    [SerializeField] private TMP_Text progress;

    [Header("Level select templates")]
    [SerializeField] private GameObject chapterTemplate;
    [SerializeField] private Button levelTemplate;
    [SerializeField] private Color openColor = Color.white;
    [SerializeField] private Color solvedColor = Color.green;
    [SerializeField] private Color parColor = Color.yellow;

    private bool eraseArmed;

    private void Start()
    {
        playButton.onClick.AddListener(() => LevelManager.Play(LevelManager.FirstUnsolved()));
        levelsButton.onClick.AddListener(() => ShowLevels(true));
        backButton.onClick.AddListener(() => ShowLevels(false));
        soundButton.onClick.AddListener(ToggleSound);
        quitButton.onClick.AddListener(Application.Quit);
        eraseButton.onClick.AddListener(Erase);
        quitButton.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);

        playLabel.text = LevelManager.CountSolved() == 0 ? "Play" : "Continue";
        ShowSoundLabel();
        BuildLevels();
        ShowLevels(false);
    }

    private void ShowLevels(bool show)
    {
        titlePage.SetActive(!show);
        levelsPage.SetActive(show);
        eraseArmed = false;
        eraseLabel.text = "Erase progress";
    }

    private void BuildLevels()
    {
        int index = 0;
        foreach (Chapter chapter in LevelManager.Catalog.chapters)
        {
            GameObject row = Instantiate(chapterTemplate, chapterTemplate.transform.parent);
            row.SetActive(true);
            row.GetComponentInChildren<TMP_Text>().text = chapter.title;
            foreach (LevelDefinition level in chapter.levels) { AddLevelButton(row.transform, level, index++); }
        }
        progress.text = $"{LevelManager.CountSolved()} of {index} solved";
    }

    private void AddLevelButton(Transform row, LevelDefinition level, int index)
    {
        Button button = Instantiate(levelTemplate, row);
        button.gameObject.SetActive(true);
        button.interactable = LevelManager.IsUnlocked(index);
        button.GetComponentInChildren<TMP_Text>().text = (index + 1).ToString();
        button.image.color = LevelProgress.ReachedPar(level) ? parColor
            : LevelProgress.IsSolved(level) ? solvedColor : openColor;
        button.onClick.AddListener(() => LevelManager.Play(index));
    }

    private void ToggleSound()
    {
        Sound.Muted = !Sound.Muted;
        ShowSoundLabel();
    }

    private void ShowSoundLabel() => soundLabel.text = Sound.Muted ? "Sound: off" : "Sound: on";

    // The first click only asks, the second one erases.
    private void Erase()
    {
        if (!eraseArmed)
        {
            eraseArmed = true;
            eraseLabel.text = "Really erase?";
            return;
        }
        LevelProgress.ClearAll();
        LevelManager.OpenMenu();
    }
}

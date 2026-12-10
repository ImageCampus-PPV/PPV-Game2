using Systems.SceneLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneRef _firstLevel;
    [SerializeField] private Button[] _buttons;
    [SerializeField] private GameObject _credits;
    [SerializeField] private string _exitCheckMessage = "Are you sure you want to exit the game?";

    [SerializeField] GameObject _confirmationMenuPrefab;
    [SerializeField] GameObject _canvasGO;

    [Header("Cutscene")]
    [SerializeField] private GameObject _cutscenePanel;
    [SerializeField] private VideoPlayer _cutscenePlayer;
    [SerializeField] private Button _skipButton;

    private ConfirmationMenu _confirmationMenu;
    private bool _cutsceneStarted;
    private bool _loadingGameplay;

    private void Start()
    {
        _credits.SetActive(false);
        _cutscenePanel.SetActive(false);

        _buttons[0].onClick.AddListener(Play);
        _buttons[1].onClick.AddListener(ShowCredits);
        _buttons[2].onClick.AddListener(ConfirmExitGame);

        _skipButton.onClick.AddListener(StartGameplay);

        _cutscenePlayer.loopPointReached += OnCutsceneFinished;
        _cutscenePlayer.errorReceived += OnCutsceneError;

        GameObject confirmationMenuGO = Instantiate(_confirmationMenuPrefab);
        confirmationMenuGO.transform.SetParent(_canvasGO.transform, false);
        _confirmationMenu = confirmationMenuGO.GetComponent<ConfirmationMenu>();

        _confirmationMenu.Init();
    }

    private void OnCutsceneError(VideoPlayer source, string message)
    {
        Debug.LogError($"Cutscene playback failed: {message}");

        StartGameplay();
    }

    private void OnCutsceneFinished(VideoPlayer source)
    {
        StartGameplay();
    }

    private void StartGameplay()
    {
        if (_loadingGameplay)
            return;

        _loadingGameplay = true;

        _skipButton.interactable = false;
        _cutscenePlayer.Stop();

        ClearCutsceneTexture();

        SceneManager.LoadScene(_firstLevel.Index);
    }

    private void ClearCutsceneTexture()
    {
        RenderTexture targetTexture = _cutscenePlayer.targetTexture;

        if (targetTexture == null)
            return;

        RenderTexture previousTexture = RenderTexture.active;

        RenderTexture.active = targetTexture;
        GL.Clear(true, true, Color.black);

        RenderTexture.active = previousTexture;
    }

    private void Play()
    {
        if (_cutsceneStarted || _loadingGameplay)
            return;

        _cutsceneStarted = true;

        ClearCutsceneTexture();

        _cutscenePanel.SetActive(true);

        _cutscenePlayer.Play();
    }

    private void ShowCredits()
    {
        _credits.SetActive(true);
    }

    private void ConfirmExitGame()
    {
        _confirmationMenu.Show(_exitCheckMessage, ExitGame);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
                    Application.Quit(); 
#endif
    }

    private void OnDestroy()
    {
        _cutscenePlayer.loopPointReached -= OnCutsceneFinished;
        _cutscenePlayer.errorReceived -= OnCutsceneError;

        _skipButton.onClick.RemoveListener(StartGameplay);

        _buttons[0].onClick.RemoveListener(Play);
        _buttons[1].onClick.RemoveListener(ShowCredits);
        _buttons[2].onClick.RemoveListener(ConfirmExitGame);
    }
}

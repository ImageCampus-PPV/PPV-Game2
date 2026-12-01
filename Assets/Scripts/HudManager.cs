using ImageCampus.ToolBox.Events;
using ImageCampus.ToolBox.Services;
using System;
using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _turnText;
    [SerializeField] private TMP_Text _APText;
    [SerializeField] private Slider _APSilder;
    [SerializeField] private TMP_Text _playerLife;
    [SerializeField] private Slider _playerLifeSilder;
    [SerializeField] private GameObject _toolsGO;
    [SerializeField] private GameObject _successBgGO;
    [SerializeField] private GameObject _failedBgGO;
    [SerializeField] private GameplayButtons _gameplayButtons;
    [SerializeField] private string exitToMenuCheckMessage = "Are you sure you want to exit to the Main Menu?";
    [SerializeField] private string restartLevelCheckMessage = "Are you sure you want to restart the level?";

    [Header("Level options")]
    [SerializeField] private Button _optionsButton;
    [SerializeField] private GameObject _optionsGO;
    [SerializeField] private Button _restartLevelButton;
    [SerializeField] private Button _exitToMenuButton;

    [Header("Character expressions")]
    [SerializeField] private Sprite[] expressionsMaxToLow;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Image lowHealthMarker;
    [SerializeField] private float lowHealthPercentageMin = 0.5f;
    [SerializeField] private float lowHealthPercentageMax = 0.25f;

    [Header("End level UI")]
    [SerializeField] private float _endLevelDelay = 2f;
    [SerializeField] private GameObject _endTextGO;
    [SerializeField] private TextMeshProUGUI _endText;
    [SerializeField] private bool _isLastLevel = false;

    EventBus EventBus => ServiceProvider.Instance.GetService<EventBus>();

    public void Init()
    {
        if (_endText == null || _endTextGO == null)
        {
            Debug.LogError("No end text or GO provided");
            return;
        }

        _gameplayButtons.Init();

        _toolsGO.SetActive(false);
        _endTextGO.SetActive(false);
        _successBgGO.SetActive(false);
        _failedBgGO.SetActive(false);

        EventBus.Subscribe<TurnChangeEvent>(OnTurnChange);
        EventBus.Subscribe<APWalletChangeEvent>(OnAPChange);
        EventBus.Subscribe<PlayerChangeLifeEvent>(OnPlayerLifeChange);
        EventBus.Subscribe<LevelCompleteEvent>(OnWin);
        EventBus.Subscribe<LevelFailedEvent>(OnLoss);
        EventBus.Subscribe<ToggleToolsEvent>(OnToggleTools);

        Color color = lowHealthMarker.color;
        color.a = 0f;
        lowHealthMarker.color = color;

        if (_optionsButton == null || _restartLevelButton == null || _exitToMenuButton == null)
        {
            Debug.LogError("One of the buttons for options wasn't provided.");
            return;
        }

        _optionsButton.onClick.AddListener(OnOptionButtonClick);
        _restartLevelButton.onClick.AddListener(OnRestartLevelButtonClick);
        _exitToMenuButton.onClick.AddListener(OnExitToMenuButtonClick);
        _optionsGO.SetActive(false);
    }

    private void OnExitToMenuButtonClick()
    {
        EventBus.Raise<CheckUIDecisionEvent>(exitToMenuCheckMessage, (Action)(() => { EventBus.Raise<BackToMenuEvent>(); }));
    }

    private void OnRestartLevelButtonClick()
    {
        EventBus.Raise<CheckUIDecisionEvent>(restartLevelCheckMessage, (Action)(() => { EventBus.Raise<ResetLevelEvent>(); }));
    }

    private void OnOptionButtonClick()
    {
        _optionsGO.SetActive(!_optionsGO.activeSelf);
    }

    private void OnToggleTools(in ToggleToolsEvent callback)
    {
        _toolsGO.SetActive(!(_toolsGO.activeSelf));
    }

    private void OnLoss(in LevelFailedEvent callback)
    {
        _successBgGO.SetActive(false);
        _failedBgGO.SetActive(true);
        EndLevel("FAILED");
    }

    private void OnWin(in LevelCompleteEvent callback)
    {
        _successBgGO.SetActive(true);
        _failedBgGO.SetActive(false);
        NextLevel();
    }

    private void EndLevel(string endMessage)
    {
        _endText.text = endMessage;
        _endTextGO.SetActive(true);
        StartCoroutine(ResetLevel());
    }
    private void NextLevel()
    {
        _endText.text = "SUCCESS";
        _endTextGO.SetActive(true);
        StartCoroutine(GoToNextLevel());
    }

    //TODO: Use our scene manager (when available)
    private IEnumerator ResetLevel()
    {
        yield return new WaitForSeconds(_endLevelDelay);
        EventBus.Raise<ResetLevelEvent>();
        yield break;
    }

    private IEnumerator GoToNextLevel()
    {
        yield return new WaitForSeconds(_endLevelDelay);
        EventBus.Raise<NextLevelEvent>();
        yield break;
    }

    private void OnPlayerLifeChange(in PlayerChangeLifeEvent playerChangeLifeEvent)
    {
        float healthPercentage = Mathf.Clamp01((float)playerChangeLifeEvent.currentLife / playerChangeLifeEvent.maxLife);

        _playerLife.text = $"Life: {playerChangeLifeEvent.currentLife}";
        _playerLifeSilder.value = healthPercentage;

        UpdateCharacterExpression(healthPercentage);
        UpdateLowHealthMarker(healthPercentage);
    }

    private void UpdateLowHealthMarker(float healthPercentage)
    {
        if (lowHealthMarker == null)
            return;

        float opacity;

        float t = Mathf.InverseLerp(lowHealthPercentageMin, lowHealthPercentageMax, healthPercentage);
        opacity = healthPercentage > lowHealthPercentageMin ? 0f : Mathf.Lerp(lowHealthPercentageMin, 1f, t);

        Color color = lowHealthMarker.color;
        color.a = opacity;
        lowHealthMarker.color = color;
    }

    private void UpdateCharacterExpression(float healthPercentage)
    {
        if (expressionsMaxToLow == null || expressionsMaxToLow.Length == 0 || characterPortrait == null)
            return;

        int expressionIndex = Mathf.RoundToInt(Mathf.Lerp(expressionsMaxToLow.Length - 1, 0, healthPercentage));

        characterPortrait.sprite = expressionsMaxToLow[expressionIndex];
    }

    private void OnTurnChange(in TurnChangeEvent turnChangeEvent)
    {
        _turnText.text = $"Turn: {turnChangeEvent.currentTurn}.";
    }

    private void OnAPChange(in APWalletChangeEvent APWalletChangeEvent)
    {
        int currentAPToShow = APWalletChangeEvent.currentAPAmount;

        if (currentAPToShow < 0)
            currentAPToShow = 0;

        _APText.text = $"AP: {currentAPToShow} / {APWalletChangeEvent.maxAPamount}.";
        _APSilder.value = (float)currentAPToShow / (float)APWalletChangeEvent.maxAPamount;
    }

    private void ExitProgram()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}


public struct NextLevelEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}
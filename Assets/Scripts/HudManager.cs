using ImageCampus.ToolBox.Events;
using ImageCampus.ToolBox.Services;
using System;
using System.Collections;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _turnText;
    [SerializeField] private Slider _APSilder;
    [SerializeField] private TMP_Text _playerLife;
    [SerializeField] private Slider _playerLifeSilder;
    [SerializeField] private GameObject _toolsGO;
    [SerializeField] private GameObject _successBgGO;
    [SerializeField] private GameObject _failedBgGO;
    [SerializeField] private EndLevelManager _endLevelManager;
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

    [SerializeField, Range(0.1f, 3f)] private float _apWidthFactor = 1f;

    private float _lastWidthFactor = -1f;
    private int _lastMaxAP = -1;
    private Image _apFillImage;
    private RectTransform _apFillArea;
    private RectTransform _apSliderRect;
    private Canvas _apCanvas;

    private bool _apInitialized;
    private float _apBaseOffsetMinY;
    private float _apBaseOffsetMaxY;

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
        _endLevelManager.SetAction(() => EventBus.Raise<ResetLevelEvent>(), "Retry");
    }

    private void NextLevel()
    {
        _endText.text = "SUCCESS";
        _endTextGO.SetActive(true);
        _endLevelManager.SetAction(() => EventBus.Raise<NextLevelEvent>(), "Next Level");
    }

    private void OnPlayerLifeChange(in PlayerChangeLifeEvent playerChangeLifeEvent)
    {
        float healthPercentage = Mathf.Clamp01((float)playerChangeLifeEvent.currentLife / playerChangeLifeEvent.maxLife);

        _playerLife.text = $"HP: {playerChangeLifeEvent.currentLife}";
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
        int maxAP = APWalletChangeEvent.maxAPamount;
        int currentAPToShow = Mathf.Max(0, APWalletChangeEvent.currentAPAmount);

        if (maxAP != _lastMaxAP || !Mathf.Approximately(_apWidthFactor, _lastWidthFactor))
        {
            _lastMaxAP = maxAP;
            _lastWidthFactor = _apWidthFactor;
            ConfigureTiledAPSlider(maxAP);
        }

        _APSilder.value = currentAPToShow;
    }

    private void ConfigureTiledAPSlider(int maxAP)
    {
        if (maxAP <= 0)
            return;

        if (_apFillImage == null)
        {
            _apFillImage = _APSilder.fillRect.GetComponent<Image>();
            _apFillArea = (RectTransform)_APSilder.fillRect.parent;
            _apSliderRect = (RectTransform)_APSilder.transform;
            _apCanvas = _APSilder.GetComponentInParent<Canvas>();
        }

        Sprite sprite = _apFillImage.sprite;
        if (sprite == null)
            return;

        if (!_apInitialized)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_apSliderRect);
            _apBaseOffsetMinY = _apFillArea.offsetMin.y;
            _apBaseOffsetMaxY = _apFillArea.offsetMax.y;
            _apInitialized = true;
        }

        _APSilder.direction = Slider.Direction.BottomToTop;
        _APSilder.wholeNumbers = true;
        _APSilder.minValue = 0;
        _APSilder.maxValue = maxAP;

        _apFillImage.type = Image.Type.Tiled;
        _apFillImage.fillCenter = true;
        _apFillImage.preserveAspect = false;

        RectTransform fillRect = _APSilder.fillRect;
        fillRect.offsetMin = new Vector2(0f, fillRect.offsetMin.y);
        fillRect.offsetMax = new Vector2(0f, fillRect.offsetMax.y);

        _apFillArea.anchorMin = new Vector2(0.5f, _apFillArea.anchorMin.y);
        _apFillArea.anchorMax = new Vector2(0.5f, _apFillArea.anchorMax.y);
        _apFillArea.pivot = new Vector2(0.5f, _apFillArea.pivot.y);
        _apFillArea.offsetMin = new Vector2(_apFillArea.offsetMin.x, _apBaseOffsetMinY);
        _apFillArea.offsetMax = new Vector2(_apFillArea.offsetMax.x, _apBaseOffsetMaxY);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_apSliderRect);

        float areaHeight = _apFillArea.rect.height;
        if (areaHeight <= 0f)
        {
            _lastMaxAP = -1;
            return;
        }

        float tileHeight = areaHeight / maxAP;

        float tileWidth = tileHeight * sprite.rect.width / sprite.rect.height;

        _apFillArea.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tileWidth);
        _apFillArea.anchoredPosition = new Vector2(0f, _apFillArea.anchoredPosition.y);

        float refPPU = _apCanvas.referencePixelsPerUnit;
        _apFillImage.pixelsPerUnitMultiplier =
            (sprite.rect.height * refPPU) / (tileHeight * sprite.pixelsPerUnit);

        fillRect.pivot = new Vector2(0.5f, fillRect.pivot.y);
        fillRect.localScale = new Vector3(_apWidthFactor, 1f, 1f);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_apSliderRect);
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
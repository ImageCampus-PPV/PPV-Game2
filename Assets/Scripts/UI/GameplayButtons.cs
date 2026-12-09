using ImageCampus.ToolBox.Events;
using ImageCampus.ToolBox.Services;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ClickActionType
{
    Move,
    Hack,
    Push,
    Stun
}

public class GameplayButtons : MonoBehaviour
{
    private EventBus EventBus => ServiceProvider.Instance.GetService<EventBus>();

    [SerializeField] private Button _moveButton;
    [SerializeField] private Button _hackButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _undoButton;
    [SerializeField] private Button _endTurnButton;
    [SerializeField] private Button _confirmActionsButton;
    [SerializeField] private TMP_Text _actionTypeText;
    [SerializeField] private TMP_Text _entityTurnText;
    [SerializeField] private Button _endTurnConfirmation;
    [SerializeField] private Button _cancelEndTurn;

    [Header("End Turn Confirmation Animation")]
    [SerializeField] private Vector2 _endTurnOffset = new Vector2(-120f, 80f);
    [SerializeField] private Vector2 _cancelOffset = new Vector2(120f, 80f);
    [SerializeField] private float _confirmationAnimDuration = 0.25f;

    private Coroutine _confirmationRoutine;
    private bool _isConfirmationOpen;

    [SerializeField] private Button _kickButton;
    [SerializeField] private TMP_Text _kickText;

    [SerializeField] private Button _punchButton;
    [SerializeField] private TMP_Text _punchText;

    [SerializeField] private GameObject _cooldownVisualPrefab;

    [SerializeField] private TerminalConfiguration _terminalConfiguration;

    private readonly Dictionary<TMP_Text, GameObject> _cooldownVisualPerText = new();

    private AbilitySystem AbilitySystem => ServiceProvider.Instance.GetService<AbilitySystem>();

    public void Init()
    {
        AssignButtonEvents();
        _actionTypeText.text = "Action selected: ";
        _actionTypeText.textWrappingMode = TextWrappingModes.NoWrap;
        SetCurrentActionText(ClickActionType.Move);

        _endTurnButton.gameObject.SetActive(false);
        _cancelEndTurn.gameObject.SetActive(false);

        EventBus.Subscribe<EntityTurnStartEvent>(OnEntityTurnStart);
        EventBus.Subscribe<AbilityCooldownChangedEvent>(OnAbilityCooldownChanged);
        EventBus.Subscribe<OnTurnEndEvent>(EnablePlayerActions);
        EventBus.Subscribe<PlayerActionEndedEvent>(DisablePlayerActions);
    }

    private void AssignButtonEvents()
    {
        _moveButton.onClick.AddListener(() => EventBus.Raise<MoveButtonEvent>());
        _hackButton.onClick.AddListener(() => EventBus.Raise<HackButtonEvent>());
        //_waitButton.onClick.AddListener(() => EventBus.Raise<WaitButtonEvent>());
        _restartButton.onClick.AddListener(() => EventBus.Raise<RestartButtonEvent>());
        _undoButton.onClick.AddListener(() => EventBus.Raise<UndoButtonEvent>());
        _endTurnButton.onClick.AddListener(EndTurnEvent);
        //_confirmActionsButton.onClick.AddListener(() => EventBus.Raise<ConfirmActionsButtonEvent>());

        _moveButton.onClick.AddListener(() => SetCurrentActionText(ClickActionType.Move));
        _hackButton.onClick.AddListener(() => SetCurrentActionText(ClickActionType.Hack));

        //Abilities
        _kickButton.onClick.AddListener(() => EventBus.Raise<KickButtonEvent>());
        _kickButton.onClick.AddListener(() => SetCurrentActionText(ClickActionType.Push));

        _punchButton.onClick.AddListener(() => EventBus.Raise<PunchButtonEvent>());
        _punchButton.onClick.AddListener(() => SetCurrentActionText(ClickActionType.Stun));

        _endTurnConfirmation.onClick.AddListener(ShowEndTurnConfirmation);

        _cancelEndTurn.onClick.AddListener(HideEndTurnConfirmation);
        _endTurnButton.onClick.AddListener(HideEndTurnConfirmation);

        void EndTurnEvent()
        {
            EventBus.Raise<EndTurnButtonEvent>();
        }
    }

    private void EnablePlayerActions(in OnTurnEndEvent _)
    {
        _moveButton.interactable = true;
        _hackButton.interactable = true;
        _restartButton.interactable = true;
        _undoButton.interactable = true;
        _endTurnButton.interactable = true;
        _confirmActionsButton.interactable = true;
        _endTurnConfirmation.interactable = true;
        _cancelEndTurn.interactable = true;
        _kickButton.interactable = true;
        _punchButton.interactable = true;
    }

    private void DisablePlayerActions(in PlayerActionEndedEvent _)
    {
        _moveButton.interactable = false;
        _hackButton.interactable = false;
        _restartButton.interactable = false;
        _undoButton.interactable = false;
        _endTurnButton.interactable = false;
        _confirmActionsButton.interactable = false;
        _endTurnConfirmation.interactable = false;
        _cancelEndTurn.interactable = false;
        _kickButton.interactable = false;
        _punchButton.interactable = false;
    }

    private void ShowEndTurnConfirmation()
    {
        if (_isConfirmationOpen)
        {
            HideEndTurnConfirmation();
            return;
        }

        _isConfirmationOpen = true;
        StartConfirmationAnimation(show: true);
    }

    private void HideEndTurnConfirmation()
    {
        if (!_isConfirmationOpen)
            return;

        _isConfirmationOpen = false;
        StartConfirmationAnimation(show: false);
    }

    private void StartConfirmationAnimation(bool show)
    {
        if (_confirmationRoutine != null)
            StopCoroutine(_confirmationRoutine);

        _confirmationRoutine = StartCoroutine(AnimateConfirmationButtons(show));
    }

    private IEnumerator AnimateConfirmationButtons(bool show)
    {
        RectTransform endTurnRect = (RectTransform)_endTurnButton.transform;
        RectTransform cancelRect = (RectTransform)_cancelEndTurn.transform;
        RectTransform confirmationRect = (RectTransform)_endTurnConfirmation.transform;

        Vector3 center = GetVisualCenter(confirmationRect);
        Vector3 scale = confirmationRect.lossyScale;
        Vector3 endTurnTarget = center + new Vector3(_endTurnOffset.x * scale.x, _endTurnOffset.y * scale.y, 0f);
        Vector3 cancelTarget = center + new Vector3(_cancelOffset.x * scale.x, _cancelOffset.y * scale.y, 0f);

        if (show)
        {
            _endTurnButton.gameObject.SetActive(true);
            _cancelEndTurn.gameObject.SetActive(true);

            SetVisualCenter(endTurnRect, center);
            SetVisualCenter(cancelRect, center);

            if (endTurnRect.parent == confirmationRect.parent && cancelRect.parent == confirmationRect.parent)
            {
                int confirmationIndex = confirmationRect.GetSiblingIndex();
                endTurnRect.SetSiblingIndex(confirmationIndex);
                cancelRect.SetSiblingIndex(confirmationIndex);
            }
        }

        _endTurnButton.interactable = false;
        _cancelEndTurn.interactable = false;

        Vector3 endTurnFrom = show ? center : GetVisualCenter(endTurnRect);
        Vector3 cancelFrom = show ? center : GetVisualCenter(cancelRect);
        Vector3 endTurnTo = show ? endTurnTarget : center;
        Vector3 cancelTo = show ? cancelTarget : center;

        float elapsed = 0f;

        while (elapsed < _confirmationAnimDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / _confirmationAnimDuration));

            SetVisualCenter(endTurnRect, Vector3.Lerp(endTurnFrom, endTurnTo, t));
            SetVisualCenter(cancelRect, Vector3.Lerp(cancelFrom, cancelTo, t));

            yield return null;
        }

        SetVisualCenter(endTurnRect, endTurnTo);
        SetVisualCenter(cancelRect, cancelTo);

        _endTurnButton.interactable = true;
        _cancelEndTurn.interactable = true;

        if (!show)
        {
            _endTurnButton.gameObject.SetActive(false);
            _cancelEndTurn.gameObject.SetActive(false);
        }

        _confirmationRoutine = null;
    }

    private static Vector3 GetVisualCenter(RectTransform rect)
    {
        return rect.TransformPoint(rect.rect.center);
    }

    private static void SetVisualCenter(RectTransform rect, Vector3 worldCenter)
    {
        rect.position += worldCenter - GetVisualCenter(rect);
    }

    private void SetCurrentActionText(ClickActionType actionType)
    {
        string actionDescription = string.Empty;

        switch (actionType)
        {
            case ClickActionType.Move:
                actionDescription = $"Move ({Player.MOVEMENT_COST} AP/cell)";
                _moveButton.Select();
                break;

            case ClickActionType.Hack:
                TerminalBalanceData balance = _terminalConfiguration.GetBalance(TerminalType.FloorObjective);

                actionDescription = $"Hack ({balance.apCost} AP to start hack)";
                _hackButton.Select();
                break;

            case ClickActionType.Push:
                PushAbility push = AbilitySystem.GetAbility<PushAbility>();

                actionDescription = $"Push ({push.APCost} AP)";
                _kickButton.Select();
                break;

            case ClickActionType.Stun:
                StunAbility stun = AbilitySystem.GetAbility<StunAbility>();

                actionDescription = $"Stun ({stun.APCost} AP)";
                _punchButton.Select();
                break;
        }

        _actionTypeText.text = $"Action selected: {actionDescription}";
    }

    private void OnEntityTurnStart(in EntityTurnStartEvent callback)
    {
        if (callback.Entity == null)
            return;
    }

    private void UpdateAbilityText(IAbility ability, TMP_Text text)
    {
        text.textWrappingMode = TextWrappingModes.NoWrap;

        if (ability.RemainingCooldown > 0)
        {
            text.text = $"  {ability.RemainingCooldown}";
            EnableCooldownVisual(text);
        }
        else
        {
            DisableCooldownVisual(text);
            text.text = $"{ability.Name}";
        }
    }

    private void EnableCooldownVisual(TMP_Text text)
    {
        if (!_cooldownVisualPerText.TryGetValue(text, out GameObject visual))
        {
            visual = Instantiate(_cooldownVisualPrefab, text.transform, false);

            RectTransform visualRect = (RectTransform)visual.transform;

            visualRect.anchorMin = new Vector2(0.5f, 0.5f);
            visualRect.anchorMax = new Vector2(0.5f, 0.5f);
            visualRect.pivot = new Vector2(0.5f, 0.5f);
            visualRect.anchoredPosition3D = Vector3.zero;
            visualRect.localScale = Vector3.one;
            visualRect.localRotation = Quaternion.identity;

            _cooldownVisualPerText.Add(text, visual);
        }

        visual.SetActive(true);
    }

    private void DisableCooldownVisual(TMP_Text text)
    {
        if (_cooldownVisualPerText.TryGetValue(text, out GameObject visual))
            visual.SetActive(false);
    }

    private void OnAbilityCooldownChanged(in AbilityCooldownChangedEvent callback)
    {
        if (callback.Ability is PushAbility)
            UpdateAbilityText(callback.Ability, _kickText);
        else if (callback.Ability is StunAbility)
            UpdateAbilityText(callback.Ability, _punchText);
    }

}
public struct MoveButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct HackButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct KickButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct PunchButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct WaitButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct RestartButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct UndoButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct ConfirmActionsButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct EndTurnButtonEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct PlayerExecuteActionEvent : IEvent
{
    public void Assign(params object[] parameters)
    {
    }

    public void Reset()
    {
    }
}

public struct EntityTurnStartEvent : IEvent
{
    public Unit Entity;

    public void Assign(params object[] parameters)
    {
        Entity = (Unit)parameters[0];
    }

    public void Reset()
    {
        Entity = null;
    }
}

public struct AbilityCooldownChangedEvent : IEvent
{
    public IAbility Ability;
    public int RemainingCooldown;

    public void Assign(params object[] parameters)
    {
        Ability = parameters[0] as IAbility;
        RemainingCooldown = (int)parameters[1];
    }

    public void Reset()
    {
        Ability = null;
        RemainingCooldown = 0;
    }
}
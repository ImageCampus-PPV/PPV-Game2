using ImageCampus.ToolBox.Events;
using ImageCampus.ToolBox.Services;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationMenu : MonoBehaviour, IService
{
    [SerializeField] private GameObject _confirmationPanel;
    [SerializeField] private TextMeshProUGUI _confirmationText;
    [SerializeField] private Button _yesButton;
    [SerializeField] private Button _noButton;
    private EventBus _subscribedEventBus;
    private bool _initialized;

    private Action _onConfirm;
    private EventBus EventBus => ServiceProvider.Instance.ContainsService<EventBus>() ? ServiceProvider.Instance.GetService<EventBus>() : null;

    public bool IsOpen => _confirmationPanel.activeSelf;

    public bool IsPersistance => false;

    public void Init()
    {
        EventBus?.Subscribe<CheckUIDecisionEvent>(OnConfirmationRequested);

        _yesButton.onClick.AddListener(Confirm);
        _noButton.onClick.AddListener(Cancel);

        _confirmationPanel.SetActive(false);
    }

    private void OnConfirmationRequested(in CheckUIDecisionEvent callback)
    {
        Show(callback.Message, callback.OnConfirm);
    }

    public void Show(string message, Action onConfirm)
    {
        _confirmationText.text = message;
        _onConfirm = onConfirm;

        _confirmationPanel.SetActive(true);
        Time.timeScale = 0.0f;
    }

    private void Confirm()
    {
        Action callback = _onConfirm;

        Close();

        callback?.Invoke();
    }

    private void Cancel()
    {
        Close();
    }

    private void Close()
    {
        Time.timeScale = 1.0f;
        _onConfirm = null;
        _confirmationPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        _yesButton.onClick.RemoveListener(Confirm);
        _noButton.onClick.RemoveListener(Cancel);
        Close();

        EventBus?.Unsubscribe<CheckUIDecisionEvent>(OnConfirmationRequested);
    }
}

public struct CheckUIDecisionEvent : IEvent
{
    public string Message { get; private set; }
    public Action OnConfirm { get; private set; }

    public void Assign(params object[] parameters)
    {
        Message = (string)parameters[0];
        OnConfirm = (Action)parameters[1];
    }

    public void Reset()
    {
        Message = null;
        OnConfirm = null;
    }
}

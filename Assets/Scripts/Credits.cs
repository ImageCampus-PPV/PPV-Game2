using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Credits : MonoBehaviour
{
    [Serializable]
    private struct CreditsData
    {
        public string title;
        [TextArea(2, 10)] public string members;
    }

    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text membersText;
    [SerializeField] private Button exitToMenu;

    [SerializeField] private CreditsData[] screens;

    [Header("Timing (seconds)")]
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float holdDuration = 4f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    [SerializeField] private float gapBetweenScreens = 0.5f;

    private Action onCreditsFinished;

    private void Start()
    {
        onCreditsFinished = CloseCredits;
        exitToMenu.onClick.AddListener(CloseCredits);
    }

    private void OnDestroy()
    {
        exitToMenu.onClick.RemoveAllListeners();
    }

    private void OnEnable()
    {
        StartCoroutine(PlayCredits());
    }

    private IEnumerator PlayCredits()
    {
        SetAlpha(0f);

        foreach (CreditsData screen in screens)
        {
            titleText.text = screen.title;
            membersText.text = screen.members;

            yield return Fade(0f, 1f, fadeInDuration);
            yield return new WaitForSeconds(holdDuration);
            yield return Fade(1f, 0f, fadeOutDuration);
            yield return new WaitForSeconds(gapBetweenScreens);
        }

        onCreditsFinished?.Invoke();
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);
    }

    private void SetAlpha(float a)
    {
        titleText.alpha = a;
        membersText.alpha = a;
    }

    private void CloseCredits()
    {
        StopAllCoroutines();
        gameObject.SetActive(false);
    }
}
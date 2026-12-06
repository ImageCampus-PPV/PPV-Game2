using System;
using Systems.SceneLoader;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndLevelManager : MonoBehaviour
{
    [SerializeField] private Button confirmScreenAction;
    [SerializeField] private TMP_Text confirmScreenText;
    [SerializeField] private Button goToMainMenu;
    [SerializeField] private SceneRef mainMenuScene;

    private void Awake()
    {
        goToMainMenu.onClick.AddListener(GoToMainMenu);
    }


    public void SetAction(UnityAction action, string text)
    {
        confirmScreenAction.onClick.RemoveAllListeners();
        confirmScreenAction.onClick.AddListener(action);
        confirmScreenText.text = text;
    }

    private void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene.Index);
    }
}

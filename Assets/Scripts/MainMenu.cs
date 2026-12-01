using ImageCampus.ToolBox.Events;
using ImageCampus.ToolBox.Services;
using System;
using Systems.SceneLoader;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneRef levelOne;
    [SerializeField] private Button[] buttons;
    [SerializeField] private string exitCheckMessage = "Are you sure you want to exit the game?";

    [SerializeField] GameObject _confirmationMenuPrefab;
    [SerializeField] GameObject credits;
    [SerializeField] GameObject _canvasGO;

    private ConfirmationMenu _confirmationMenu;

    private void Start()
    {
        credits.SetActive(false);
        GameObject confirmationMenuGO = Instantiate(_confirmationMenuPrefab);
        confirmationMenuGO.transform.SetParent(_canvasGO.transform, false);
        _confirmationMenu = confirmationMenuGO.GetComponent<ConfirmationMenu>();

        _confirmationMenu.Init();

        buttons[0].onClick.AddListener(LoadLevelOne);
        buttons[1].onClick.AddListener(ShowCredits);
        buttons[2].onClick.AddListener(ConfirmExitGame);
    }

    private void LoadLevelOne()
    {
        SceneManager.LoadScene(levelOne.Index);
    }

    private void ShowCredits()
    {
        credits.SetActive(true);
    }

    private void ConfirmExitGame()
    {
        _confirmationMenu.Show(exitCheckMessage, ExitGame);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit(); 
#endif
    }
}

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
    [SerializeField] private SceneRef firstLevel;
    [SerializeField] private Button[] buttons;
    [SerializeField] private GameObject credits;
    [SerializeField] private string exitCheckMessage = "Are you sure you want to exit the game?";

    [SerializeField] GameObject _confirmationMenuPrefab;
    [SerializeField] GameObject _canvasGO;

    private ConfirmationMenu _confirmationMenu;

    private void Start()
    {
        credits.SetActive(false);
        buttons[0].onClick.AddListener(LoadScene);
        buttons[1].onClick.AddListener(ShowCredits);
        buttons[2].onClick.AddListener(ConfirmExitGame);
        
        GameObject confirmationMenuGO = Instantiate(_confirmationMenuPrefab);
        confirmationMenuGO.transform.SetParent(_canvasGO.transform, false);
        _confirmationMenu = confirmationMenuGO.GetComponent<ConfirmationMenu>();

        _confirmationMenu.Init();
    }
    
    private void LoadScene()
    {
        SceneManager.LoadScene(firstLevel.Index);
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

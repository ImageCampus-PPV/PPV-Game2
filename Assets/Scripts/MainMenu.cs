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
    [SerializeField] private SceneRef[] scenes;
    [SerializeField] private Button[] buttons;
    [SerializeField] private Button exitButton;
    [SerializeField] private string exitCheckMessage = "Are you sure you want to exit the game?";

    [SerializeField] GameObject _confirmationMenuPrefab;
    [SerializeField] GameObject _canvasGO;

    private ConfirmationMenu _confirmationMenu;

    private void Start()
    {
        GameObject confirmationMenuGO = Instantiate(_confirmationMenuPrefab);
        confirmationMenuGO.transform.SetParent(_canvasGO.transform, false);
        _confirmationMenu = confirmationMenuGO.GetComponent<ConfirmationMenu>();

        _confirmationMenu.Init();

        for (int i = 0; i < scenes.Length; ++i)
        {
            if (i == buttons.Length)
                break;

            int index = i;

            buttons[i]?.onClick.AddListener(() => { LoadScene(scenes[index].Index); });
        }

        exitButton?.onClick.AddListener(ConfirmExitGame);
    }

    private void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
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

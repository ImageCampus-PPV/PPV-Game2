using Systems.SceneLoader;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneRef firstLevel;
    [SerializeField] private Button[] buttons;
    [SerializeField] private Button exitButton;
    [SerializeField] private GameObject credits;

    private void Start()
    {
        credits.SetActive(false);
        buttons[0].onClick.AddListener(LoadScene);
        buttons[1].onClick.AddListener(ShowCredits);
        buttons[2].onClick.AddListener(ExitGame);
    }

    private void LoadScene()
    {
        SceneManager.LoadScene(firstLevel.Index);
    }

    private void ShowCredits()
    {
        credits.SetActive(true);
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

using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Scene Config")]
    [SerializeField] private string gameSceneName = "MAINGAME";

    void Start()
    {
        //makes cursour visable to player
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowMainMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        // Destroy the main menu before loading the game
        Destroy(mainMenuPanel.transform.root.gameObject);

        // Load the actual game scene
        SceneManager.LoadScene(gameSceneName);
    }
    public void ShowSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game triggered."); // Confirms it works inside the Unity Editor
        Application.Quit();
    }
}

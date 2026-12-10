using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CreditsManager : MonoBehaviour
{
    [Header("Credits Settings")]
    public float creditsDuration = 15f;

    [Header("Scene Settings")]
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        StartCoroutine(ReturnToMainMenu());
    }

    IEnumerator ReturnToMainMenu()
    {
        // Wait for credits to finish
        yield return new WaitForSeconds(creditsDuration);

        // Return to Main Menu
        SceneManager.LoadScene(mainMenuScene);
    }
}
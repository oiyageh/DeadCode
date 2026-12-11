
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using System.Collections;

public class LoadCredits : MonoBehaviour
{
    [YarnCommand("start_credits")]
    public void StartCredits()
    {
        StartCoroutine(LoadCreditsScene());
    }

    IEnumerator LoadCreditsScene()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Credits");
    }
}

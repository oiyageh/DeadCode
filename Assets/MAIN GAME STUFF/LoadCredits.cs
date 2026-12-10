
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class LoadCredits : MonoBehaviour
{
    [YarnCommand("start_credits")]
    public void StartCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}

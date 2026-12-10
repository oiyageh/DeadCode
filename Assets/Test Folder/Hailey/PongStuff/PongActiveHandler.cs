using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class PongActiveHandler : MonoBehaviour
{
    public GameObject pongGame;
    public bool gameEnded;
    private bool gameStarted;
    //yarn command
    [YarnCommand("StartPongGame")]
    public IEnumerator StartMinigame()
    {
        pongGame.SetActive(true);
        gameStarted = true;
        yield return new WaitUntil(() => !gameStarted);
    }
    //end of yarn command

    private void Update()
    {
       if (!gameStarted)
       {
            pongGame.SetActive(false);
       }
       else
        {
            pongGame.SetActive(true);
        }
       if (gameEnded)
        {
            pongGame.SetActive(false);
            gameEnded = false;
            gameStarted = false;
        }
    }
}
using Unity.VisualScripting;
using UnityEngine;
using Yarn.Unity;

public class SortTracker : MonoBehaviour
{
    public SortingBox boxOne;
    public SortingBox boxTwo;

    public bool gameEnd;

    public bool gameStarted;

    [Header("Game Canvas")]

    public Canvas sortingGameCanvas;

    [YarnCommand("StartSortingGame")]
    public void StartMiniGame()
    {
        if (!gameStarted)
        {
            gameStarted = true;
        }
        else
        {
            Debug.Log("Game has already started.");
        }
        sortingGameCanvas.enabled = true;
    }

    public void Update()
    {
        if (!gameStarted)
        {
            sortingGameCanvas.enabled = false;
            gameEnd = false;
        }
        if ((boxOne.numCaptured >= boxOne.totalToCapture) && (boxTwo.numCaptured >= boxTwo.totalToCapture))
        {
            gameEnd = true;
            gameStarted = false;
            Debug.Log("Game won!");
            boxOne.numCaptured = 0;
            boxTwo.numCaptured = 0;
        }
    }
}

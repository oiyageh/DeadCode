using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class MixGameManager : MonoBehaviour
{
    public Canvas gameCanvas;
    public MixingStation mixingStationScript;

    public GameObject mixingButton;

    public GameObject serveButton;

    
    public Texture emptyGlass;
    public GameObject glassObject;
    private Texture glassTexture;


    private bool gameStarted;
    //yarn command
    [YarnCommand("StartMixingGame")]
    public IEnumerator StartMinigame()
    {
        glassTexture = emptyGlass;
        gameCanvas.enabled = true;
        mixingButton.SetActive(false);
        serveButton.SetActive(false);
        gameStarted = true;
        yield return new WaitUntil(() => !gameStarted);
    }
    //end of yarn command

    void Update()
    {
        if (!gameStarted)
        {
            gameCanvas.enabled = false;
        }
        if (mixingStationScript.gameEnded == true)
        {
            gameCanvas.enabled = false;
            mixingStationScript.gameEnded = false;
            gameStarted = false;
        }
    }
}
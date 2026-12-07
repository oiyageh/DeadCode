using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class MixGameManager : MonoBehaviour
{
    public Canvas gameCanvas;
    public MixingStation mixingStationScript;

    public Button mixingButton;
    //yarn command
    [YarnCommand("StartMixingGame")]
    public void StartMinigame()
    {
        gameCanvas.enabled = true;
        mixingButton.enabled = false;

    }
    //end of yarn command

    void Update()
    {
        if (mixingStationScript.gameEnded == true)
        {
            gameCanvas.enabled = false;
            mixingStationScript.gameEnded = false;
        }
    }
}

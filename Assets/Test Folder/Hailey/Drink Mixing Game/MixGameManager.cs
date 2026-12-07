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
    public void StartMinigame()
    {
        glassTexture = emptyGlass;
        gameCanvas.enabled = true;
        mixingButton.SetActive(false);
        serveButton.SetActive(false);
        gameStarted = true;
    }
    //end of yarn command

    void Update()
    {
        glassTexture = glassObject.GetComponent<Texture>();
        if (!gameStarted)
        {
            gameCanvas.enabled = false;
        }
        if (mixingStationScript.gameEnded == true)
        {
            gameCanvas.enabled = false;
            mixingStationScript.gameEnded = false;
        }
    }
}

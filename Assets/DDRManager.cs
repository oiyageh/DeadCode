using UnityEngine;
using Yarn.Unity;

public class DDRManager : MonoBehaviour
{
    public GameObject DDR;

    [YarnCommand("start_DDR")]
    public void ActivateDDR()
    {
        if (DDR == null)
        {
            Debug.LogError("DDR GameObject is missing!");
            return;
        }

        DDR.SetActive(true);

        DDRGame game = DDR.GetComponent<DDRGame>();

        if (game != null)
        {
            game.StartGame();
        }
        else
        {
            Debug.LogError("DDRGame script not found!");
        }
    }
}

using UnityEngine;
using Yarn.Unity;

public class DDRManager : MonoBehaviour
{
    public GameObject DDR;

    void Start()
    {
        DDR.SetActive(false);
    }

    [YarnCommand("start_DDR")]
    public void ActivateDDR()
    {
        DDR.SetActive(true);

        // Start the rhythm game when activated
        DDR.GetComponent<DDRGame>().StartGame();
    }
}

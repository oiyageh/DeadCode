using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class DDRManager : MonoBehaviour
{
    public GameObject DDR;

    [YarnCommand("start_DDR")]
    public IEnumerator ActivateDDR()
    {
        if (DDR == null) yield break;

        DDR.SetActive(true);

        DDRGame game = DDR.GetComponent<DDRGame>();
        if (game == null) yield break;

        game.StartGame();
        yield return new WaitUntil(() => !DDR.activeSelf);
    }
}
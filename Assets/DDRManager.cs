using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class DDRManager : MonoBehaviour
{
    public GameObject DDR;
    public float resultsScreenSeconds = 0f;

    [YarnCommand("start_DDR")]
    public IEnumerator ActivateDDR()
    {
        if (DDR == null) yield break;

        DDR.SetActive(true);

        DDRGame game = DDR.GetComponent<DDRGame>();

        if (game == null) yield break;

        game.StartGame();

        yield return new WaitUntil(() => game.HasEnded);

        float t = 0f;
        while (t < resultsScreenSeconds && !Input.anyKeyDown)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        game.ContinueGame();

        Debug.Log("DDR finished. Yarn dialogue continuing.");
    }
}
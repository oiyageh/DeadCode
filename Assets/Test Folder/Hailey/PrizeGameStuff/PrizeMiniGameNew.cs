using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Yarn.Unity;

public class PrizeMiniGameNew : MonoBehaviour
{
    [SerializeField] private List<Prize> PrizeList;

    public Prize requestedPrize;

    public TextMeshProUGUI text;

    private bool miniGameStarted = false;
    private bool playerEnded = false;

    public Canvas prizeCanvas;

    public Prize GetRandomPrize()
    {
        return PrizeList[Random.Range(0, PrizeList.Count)];
    }

    //yarn command
    [YarnCommand("StartPrizeGame")]
    public IEnumerator StartGame()
    {
        if (miniGameStarted)
        {
            Debug.Log("Minigame already started");
            yield break;
        }
        prizeCanvas.enabled = true;
        miniGameStarted = true;
        Debug.Log("Minigame stated");
        requestedPrize = GetRandomPrize();
        text.text = requestedPrize.ToString();
        Debug.Log("Requested Prize: " +  requestedPrize);
        yield return new WaitUntil(() => !miniGameStarted);
    }
    //end of yarn command

    void Update()
    {
        if (miniGameStarted)
        {
            if (GameObject.Find(requestedPrize.name).GetComponent<PrizeBehaviour>().correctClicked == true)
            {
                Debug.Log("Game won!");
                playerEnded = true;
                miniGameStarted = false;
            }
        }
        else
        {
            prizeCanvas.enabled = false;
        }
    }
}
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Yarn.Unity;
using static PrizeMiniGame;

public class PrizeMiniGameNew : MonoBehaviour
{
    [SerializeField] private List<Prize> PrizeList;

    public Prize requestedPrize;

    private bool miniGameStarted = false;
    private bool playerEnded = false;

    public Prize GetRandomPrize()
    {
        return PrizeList[Random.Range(0, PrizeList.Count)];
    }

    [ContextMenu("TestStartPrizeGame")]
    [YarnCommand("TestStartPrizeGame")]
    public void StartGame()
    {
        if (miniGameStarted)
        {
            Debug.Log("Minigame already started");
            return;
        }
        miniGameStarted = true;
        Debug.Log("Minigame stated");
        requestedPrize = GetRandomPrize();
        Debug.Log("Requested Prize: " +  requestedPrize);
    }

    //temporary; for playtesting purposes.
    void Start()
    {
        StartGame();
    }

    void Update()
    {
        if (miniGameStarted)
        {
            if (GameObject.Find(requestedPrize.name).GetComponent<PrizeBehaviour>().correctClicked == true)
            {
                Debug.Log("Game won!");
                playerEnded = true;
            }
        }
    }
}
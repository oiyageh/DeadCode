using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Yarn.Unity;
using UnityEngine.EventSystems;
[System.Serializable]
public class PrizeSender : UnityEvent<Prize> { }
public class PrizeMiniGame : MonoBehaviour 
{
    
    [SerializeField] private List<Prize> PrizeList;

    [System.Serializable]
    public struct minigameDelays
    {
        public float timeBeforeCharacterAsk;
        public float timeBeforePlayerTurn;
    }
    [Header("Delays")]
    [SerializeField] private minigameDelays delays;

    [System.Serializable]
    public struct minigameEvents
    {
        public UnityEvent OnMinigameStart;
        public UnityEvent OnPlayerWin;
        public UnityEvent OnPlayerFail;
        public PrizeSender OnPrizeRequested;
    }
    [Header("Events")]
    [SerializeField] private minigameEvents events;

    private Prize requestedPrize;

    private bool miniGameStarted = false;
    private bool playerEnded = false;

    [Header("Text")]

    public TextMeshProUGUI text;


    void Awake()
    {
        miniGameStarted = false;
        playerEnded = false;
    }
    [ContextMenu("Test Start Minigame")]
    [YarnCommand("StartMinigame")]
    public void StartGame()
    {
        if (miniGameStarted)
        {
            Debug.Log("Minigame already started");
            return;
        }
        miniGameStarted = true;
        StartCoroutine(PrizeMiniGameSequence());
    }

    //temporary; for playtesting purposes.
    void Start()
    {
        StartGame();
    }


    public IEnumerator PrizeMiniGameSequence()
    {
        //Prize minigame steps:
        //Ask for a specific prize
        //If player clicks wrong prize, return angry
        //If player clicks right prize, Do Event
        playerEnded = false;
        events.OnMinigameStart?.Invoke();
        Debug.Log("Minigame Started");
        requestedPrize = GetRandomPrize();
        Debug.Log(requestedPrize);
        events.OnPrizeRequested?.Invoke(requestedPrize);
        text.text = requestedPrize.ToString(); //this is for playtesting
        Debug.Log("Prize Requested");

        //Waiting for player to select an object
        
        while (true)
        {
            if (playerEnded) break;
            yield return new WaitForSeconds(0.1f);
        }

        Debug.Log("Minigame Ended");
        miniGameStarted = false;
    }
    public LayerMask prizeLayer;
    void Update()
    {
        if (miniGameStarted && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Ray mouseDirection = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if(Physics.Raycast(mouseDirection,out hitInfo, 20f, prizeLayer))
            {
                playerEnded = true;
                if (hitInfo.transform.GetComponent<PrizeContainer>().thisPrize.name == requestedPrize.name)
                {

                    Debug.Log("Won!");
                    events.OnPlayerWin?.Invoke();
                }
                else
                {
                    Debug.Log("Lost");
                    events.OnPlayerFail?.Invoke();
                }
            }

            
        }
        
    }
    public Prize GetRandomPrize()
    {
        return PrizeList[Random.Range(0, PrizeList.Count)];
    }
}


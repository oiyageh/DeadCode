
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class Interactable : MonoBehaviour
{
    public string idleNode;
    public string taskNode;
    public string completedNode;
    public string returnNode;
    public string concernedNode;

    //array of penny's many dialogues
    public string[] pennyNodes = { "Penny_1", "Penny_2", "Penny_3", "Penny_Game" };
    public int pennyStage = 1;

    //for now, this is just for rosaline's dialogue after she completes her break
    public bool ReturnDialogueActive = false;

    //for rosaline's final dialogue
    public bool rosalineConcerned = false;

    //this keeps track of the NPC's tasks
    public bool ActiveTask = false;
    public bool TaskComplete = false;

    //prevents idle dialogue from repeating itself
    public bool idlePlayed = false;

    [Header("Interaction Prompt")]
    public GameObject interactionPrompt;
    private NPCManager npcManager;
    private bool playerNearby = false;
    private DialogueRunner dialogueRunner;

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
        npcManager = FindFirstObjectByType<NPCManager>();
        dialogueRunner = FindFirstObjectByType<DialogueRunner>();
    }

    void Update()
    {
        if (playerNearby && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Interact();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
            playerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            playerNearby = false;
        }
    }

    void Interact()
    {
        if (dialogueRunner.IsDialogueRunning)
            return;

        npcManager.SetNPC(gameObject);

        //penny can only talk when her task is active
        if (gameObject == npcManager.penny && !ActiveTask)
            return;

        //prevents dialogue from playing for no reason
        if (idlePlayed && !ActiveTask && !TaskComplete && !ReturnDialogueActive && !rosalineConcerned)
            return;

        string node = idleNode;

        if (gameObject == npcManager.penny)
        {
            node = pennyNodes[pennyStage - 1];
        }
        else if (ReturnDialogueActive)
        {
            node = returnNode;
            ReturnDialogueActive = false;
            TaskComplete = false;
            idlePlayed = true;
        }
        else if (rosalineConcerned)
        {
            node = concernedNode;
            rosalineConcerned = false;
        }
        else if (ActiveTask)
        {
            node = taskNode;
        }
        else if (TaskComplete)
        {
            node = completedNode;
        }

        if (!string.IsNullOrEmpty(node))
        {
            if (!ActiveTask && !TaskComplete)
                idlePlayed = true;

            dialogueRunner.StartDialogue(node);
        }
    }
}


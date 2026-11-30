using UnityEngine;
using Yarn.Unity;

public class Interactable : MonoBehaviour
{
    public string idleNode;
    public string taskNode;
    public string completedNode;
    public string returnNode;

    //for now, this is just for rosaline's dialogue after she completes her break
    public bool ReturnDialogueActive = false;

    //this keeps track of the NPC's tasks
    public bool ActiveTask = false;
    public bool TaskComplete = false;

    //prevents idle dialogue from repeating itself
    public bool idlePlayed = false;

    private NPCManager npcManager;

    void Start()
    {
        npcManager = FindFirstObjectByType<NPCManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            npcManager.SetNPC(gameObject);
            //prevents dialogue from playing for no reason
            if (idlePlayed && !ActiveTask && !TaskComplete)
                return;

            string node = idleNode;

        if (ReturnDialogueActive)
        {
            node = returnNode;
            ReturnDialogueActive = false;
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

                FindFirstObjectByType<DialogueRunner>().StartDialogue(node);
            }
        }
    }
}
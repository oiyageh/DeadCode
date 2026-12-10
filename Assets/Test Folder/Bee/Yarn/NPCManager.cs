
using UnityEngine;
using Yarn.Unity;
using TMPro;

public class NPCManager : MonoBehaviour
{
    //npcs
    public GameObject currentNPC;
    public Interactable Penny;
    public GameObject penny;
    public Interactable Rosaline;
    public Interactable Alcoholic;
    public Interactable Russell;
    public Interactable Faceless;
    public Interactable Buyer;
    public int activeTasks = 0;
    public bool pennyComplete = false;

    private DialogueRunner dialogueRunner;

    public TMP_Text taskNotif;

    public void SetNPC(GameObject npc)
    {
        currentNPC = npc;
    }

    [YarnCommand("deactivate_npc")]
    public void DeactivateNPC()
    {
        //penny stays in the scene while moving between locations
        if (currentNPC == Penny.gameObject)
            return;

        currentNPC.SetActive(false);
    }

    //finds the npcs destination and sends them toward it
    [YarnCommand("walk_away")]
    public void WalkAway()
    {
        currentNPC.GetComponent<NPCMovement>
        ().StartWalking();
    }

    //sends russell and buyer back to their entry points
    [YarnCommand("walk_out")]
    public void WalkOut()
    {
        currentNPC.GetComponent<NPCEntryMovement>().ReturnToEntry();
    }

    //activates tasks after russell or buyer reaches their destination
    public void NPCArrived(GameObject npc)
    {
        if (npc == Russell.gameObject)
        {
            Russell.ActiveTask = true;
            activeTasks++;
            ShowTask("Someone is at the bar.");
        }

        if (npc == Buyer.gameObject)
        {
            Buyer.ActiveTask = true;
            activeTasks++;
            ShowTask("Somebody's at the door.");
        }
    }

    //for when rosaline gets back from her break
    [YarnCommand("rosaline_complete")]
    public void RosalineReturnCompleted()
    {
        ShowTask("Go make up with Penny.");
    }

    [YarnCommand("penny_stage")]
    public void StageUp()
    {
        if (Penny.pennyStage == 3)
        {
            Penny.pennyStage++;
            Penny.gameObject.SetActive(true);
            Penny.ActiveTask = true;
            ShowTask("Go make up with Penny.");
        }
        else
        {
            Invoke("DelayStage", 5f);
            Debug.Log("Penny will want something in a few seconds.");
            //number of seconds will eventually change.....
        }
    }

    [YarnCommand("take_break")]
    public void Break()
    {
        ShowTask("The game ends here for now!");
    }

    [YarnCommand("talk_penny")]
    public void FirstTask()
    {
        ShowTask("Find the little girl.");
    }

    void DelayStage()
    {
        if (Penny.pennyStage < 4)
        {
            Penny.pennyStage++;
            Penny.gameObject.SetActive(true);
            Penny.ActiveTask = true;
            ShowTask("Penny wants something.");
        }
    }

    [YarnCommand("penny_2_complete")]
    public void InvokeFaceless()
    {
        Invoke("FacelessTask", 10f);
        Debug.Log("the faceless ghost will appear soon");
    }

    [YarnCommand("penny_3_complete")]
    public void InvokeAlcoholic()
    {
        Invoke("AlcoholicTask", 10f);
        Debug.Log("someone will visit the bar soon");
    }

    [YarnCommand("completed_task")]
    public void CompleteTask()
    {
        GameObject completedNPC = currentNPC;

        currentNPC.GetComponent<Interactable>().TaskComplete = true;
        currentNPC.GetComponent<Interactable>().ActiveTask = false;
        activeTasks--;

        //penny walks to her next location after finishing a task
        if (completedNPC == Penny.gameObject)
        {
            Penny.GetComponent<PennyMovement>().MoveAfterTask(Penny.pennyStage);
        }

        if (completedNPC == Faceless.gameObject)
        {
            StageUp();
        }

        if (completedNPC == Alcoholic.gameObject)
        {
            Invoke("RussellTask", 10f);
            Debug.Log("russell's task will start soon");
        }

        if (completedNPC == Russell.gameObject)
        {
            Invoke("RosalineReturn", 10f);
            Debug.Log("rosaline will be back soon");
        }

        if (completedNPC == Buyer.gameObject)
        {
            Invoke("RosalineConcern", 10f);
            Debug.Log("rosaline will check up soon");
        }

        Debug.Log("task complete");
    }

    [YarnCommand("reset_text")]
    public void TextReset()
    {
        taskNotif.text = "";
    }

    [YarnCommand("penny_complete")]
    public void CompletePenny()
    {
        pennyComplete = true;
        Debug.Log("penny has been spoken to");
        Invoke("RosalineTask", 10f);
    }

    void ShowTask(string message)
    {
        taskNotif.text = message;
    }

    void Start()
    {
        dialogueRunner = FindFirstObjectByType<DialogueRunner>();

        Penny.ActiveTask = true;
        activeTasks++;
    }

    void RosalineTask()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("RosalineTask", 1f);
        }
        else
        {
            Rosaline.ActiveTask = true;
            activeTasks++;
            ShowTask("It seems like Rosaline wants something.");
        }
    }

    void AlcoholicTask()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("AlcoholicTask", 1f);
        }
        else
        {
            Alcoholic.gameObject.SetActive(true);
            Alcoholic.ActiveTask = true;
            activeTasks++;
            ShowTask("Something is happening at the bar.");
        }
    }

    void RussellTask()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("RussellTask", 1f);
        }
        else
        {
            Russell.gameObject.SetActive(true);
            Russell.GetComponent<NPCEntryMovement>().WalkToDestination();
        }
    }

    [YarnCommand("faceless_task")]
    public void EnterFaceless()
    {
        Invoke("FacelessTask", 5f);
        Debug.Log("the faceless ghost will appear soon");
    }

    void FacelessTask()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("FacelessTask", 1f);
        }
        else
        {
            Faceless.gameObject.SetActive(true);
            Faceless.ActiveTask = true;
            activeTasks++;
            ShowTask("You feel a new presence somewhere.");

        }
    }

    [YarnCommand("buyer_task")]
    public void EnterBuyer()
    {
        Invoke("BuyerTask", 5f);
    }

    void BuyerTask()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("BuyerTask", 1f);
        }
        else
        {
            Buyer.gameObject.SetActive(true);
            Buyer.GetComponent<NPCEntryMovement>().WalkToDestination();
        }
    }

    void RosalineReturn()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("RosalineReturn", 1f);
        }
        else
        {
            Rosaline.gameObject.SetActive(true);
            Rosaline.TaskComplete = false;
            Rosaline.ReturnDialogueActive = true;
            ShowTask("Rosaline is back from her break.");
        }
    }

    void RosalineConcern()
    {
        if (dialogueRunner.IsDialogueRunning)
        {
            Invoke("RosalineConcern", 1f);
        }
        else
        {
            Rosaline.ActiveTask = true;
            Rosaline.rosalineConcerned = true;
            activeTasks++;
            ShowTask("Rosaline has something to say to you.");
        }
    }
}

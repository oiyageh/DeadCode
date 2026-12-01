using UnityEngine;
using Yarn.Unity;
using TMPro;

public class NPCManager : MonoBehaviour
{
    public GameObject currentNPC;
    public Interactable Penny;
    public GameObject penny;
    public Interactable Rosaline;
    public Interactable Alcoholic;
    public Interactable Russell;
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
        currentNPC.SetActive(false);
    }

    //for when rosaline gets back from her breal
    [YarnCommand("rosaline_complete")]
    public void RosalineReturnCompleted()
    {
        ShowTask("Go make up with Penny.");
    }

    [YarnCommand("penny_stage")]
    public void StageUp()
    {
        if (Penny.pennyStage < 4)
        {
        Penny.pennyStage++;
        Penny.gameObject.SetActive(true);
        }
    }

    [YarnCommand("penny_2_complete")]
    public void InvokeDrunk()
    {
        Invoke("AlcoholicTask", 10f);
        Debug.Log("someone will visit the bar soon");
    }

       [YarnCommand("penny_3_complete")]
    public void InvokeRussell()
    {
        Invoke("RussellTask", 10f);
        Debug.Log("russell's task will start soon");
    }


    [YarnCommand("completed_task")]
    public void CompleteTask()
    {
    currentNPC.GetComponent<Interactable>().TaskComplete = true;
    currentNPC.GetComponent<Interactable>().ActiveTask = false;
    activeTasks--;

   // if (currentNPC == Rosaline.gameObject)
   // {
 //       Invoke("AlcoholicTask", 10f);
     //   Debug.Log("someone will visit the bar soon");
//
 //   }
  //  else if (currentNPC == Alcoholic.gameObject)
 //   {
      //  Invoke("RussellTask", 10f);
  //      Debug.Log("russell's task will start soon");
    //    }

     if (currentNPC == Russell.gameObject)
    {
        Invoke("RosalineReturn", 10f);
        Debug.Log("rosaline will be back soon");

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
    {
        Invoke("RosalineTask", 10f);
    }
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
        Russell.ActiveTask = true;
        activeTasks++;
        ShowTask("Someone is at the bar.");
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
}

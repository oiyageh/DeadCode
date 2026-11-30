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

    [YarnCommand("completed_task")]
    public void CompleteTask()
    {
    currentNPC.GetComponent<Interactable>().TaskComplete = true;
    currentNPC.GetComponent<Interactable>().TaskComplete = false;
    activeTasks--;

    if (currentNPC == Penny.gameObject)
    {
        Invoke("RosalineTask", 35f);
    }

    else if (currentNPC == Rosaline.gameObject)
    {
        Invoke("AlcoholicTask", 30f);
    }
    else if (currentNPC == Alcoholic.gameObject)
    {
        Invoke("RussellTask", 60f);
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
}
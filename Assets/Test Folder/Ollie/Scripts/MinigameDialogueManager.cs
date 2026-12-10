using UnityEngine;
using Yarn.Unity;
using System.Collections;

public class MinigameDialogueManager : MonoBehaviour
{
  

    [SerializeField] private GameObject minigameRoot;
    [SerializeField] private GameObject dialogueUI; // Optional: hide dialogue box during gameplay

    private bool isMinigameRunning = false;

    // Yarn Spinner automatically pauses dialogue until this IEnumerator finishes
    [YarnCommand("play_minigame")]
    public IEnumerator PlayMinigame(string minigameName)
    {
        isMinigameRunning = true;

        if (dialogueUI != null) dialogueUI.SetActive(false);
        minigameRoot.SetActive(true);

        // Start your minigame logic here (e.g., load specific minigame by name)
        Debug.Log($"Starting minigame: {minigameName}");

        // Wait here until CompleteMinigame() sets isMinigameRunning to false
        yield return new WaitWhile(() => isMinigameRunning);

        minigameRoot.SetActive(false);
        if (dialogueUI != null) dialogueUI.SetActive(true);
    }

    // Call this method from your minigame script when the player wins, loses, or exits
    public void CompleteMinigame()
    {
        isMinigameRunning = false;
    }
}


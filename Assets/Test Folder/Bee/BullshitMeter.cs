
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class BullshitMeter : MonoBehaviour
{
    public static BullshitMeter Instance;

    [Header("Meter Settings")]
    public Slider slider;

    public TMP_Text taskCountText;

    public float maxProblems = 100;
    public float currentProblems = 0;
    public float meterSpeed = 0.5f;

    // Now stores HauntedProblem instead of ParanormalProblem.
    private HashSet<HauntedProblem> activeProblems =
        new HashSet<HauntedProblem>();

    private NPCManager npcManager;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (slider != null)
        {
            slider.maxValue = maxProblems;
            slider.value = currentProblems;
        }

        npcManager = FindFirstObjectByType<NPCManager>();
    }



    void Update()
    {
        int npcTasks = 0;

        if (npcManager != null)
            npcTasks = Mathf.Max(0, npcManager.activeTasks);

        if (taskCountText != null)
        {
            taskCountText.text = "Things to fix: " +
                (npcTasks + activeProblems.Count);
        }

        // Calculate target meter value.
        float target = npcTasks * 25;

        foreach (HauntedProblem problem in activeProblems)
        {
            if (problem != null)
            {
                target += Mathf.Max(0, problem.problemValue);
            }
        }

        // Keep target between 0 and 100.
        target = Mathf.Clamp(target, 0f, maxProblems);

        // Keep current meter within limits BEFORE moving.
        currentProblems = Mathf.Clamp(currentProblems, 0f, maxProblems);

        // Allow meter to increase AND decrease.
        currentProblems = Mathf.MoveTowards(
            currentProblems,
            target,
            Time.deltaTime * meterSpeed
        );

        // Final safety check. Never below 0 or above maximum.
        currentProblems = Mathf.Clamp(currentProblems, 0f, maxProblems);

        if (slider != null)
            slider.value = currentProblems;
    }



    // ADD HAUNTED PROBLEM

    // ADD HAUNTED PROBLEM
    public void AddProblem(HauntedProblem problem)
    {
        if (problem == null)
            return;

        if (activeProblems.Add(problem))
        {
            Debug.Log("Added haunted problem: " + problem.gameObject.name);
        }
    }

    // SOLVE HAUNTED PROBLEM
    public void SolveProblem(HauntedProblem problem)
    {
        if (problem == null)
            return;

        if (activeProblems.Remove(problem))
        {
            Debug.Log("Solved haunted problem: " + problem.gameObject.name);
        }
    }
}

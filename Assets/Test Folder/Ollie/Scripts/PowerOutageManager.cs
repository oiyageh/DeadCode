
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Yarn.Unity;

public class PowerOutageManager : MonoBehaviour
{
    private HashSet<HauntedProblem> activeProblems = new HashSet<HauntedProblem>();
    public static PowerOutageManager Instance;

    [Header("Power Settings")]
    public int problemsRequired = 3;

    [Header("Power Outage Fog")]
    public bool useFog = true;

    public Color normalFogColor = Color.gray;
    public Color blackoutFogColor = Color.black;

    public float normalFogDensity = 0.01f;
    public float blackoutFogDensity = 0.08f;

    [Header("Breaker Box")]
    public GameObject interactionPrompt;
    public GameObject powerOutageMessage;
    public GameObject breakerOutline;

    [Header("Room Lights")]
    public Light[] roomLights;

    private bool[] originalLightStates;

    [Header("Vignette Effect")]
    public Image vignetteOverlay;
    [Range(0f, 1f)]
    public float vignetteStrength = 0.85f;


    public float vignetteFadeSpeed = 2f;

    private Coroutine vignetteRoutine;

    public bool powerOutage = false;

    [Header("Flashlight")]
    public GameObject flashlight;
    public Light flashlightLight;

    private bool flashlightUnlocked = false;

    private HashSet<HauntedProblem> powerProblems =
      new HashSet<HauntedProblem>();

    private bool playerNearby;
    private bool outageArmed = true;

    [Header("Power Outage Countdown")]
    public float outageCountdown = 10f;
    public GameObject countdownMessage;
    public TMPro.TMP_Text countdownText;

    private Coroutine outageCountdownRoutine;
    private bool countdownRunning = false;

    [Header("Dialogue Settings")]
    public DialogueRunner dialogueRunner;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (flashlight != null)
            flashlight.SetActive(false);

        if (flashlightLight != null)
            flashlightLight.enabled = false;

        if (breakerOutline != null)
            breakerOutline.SetActive(false);

        // Remember which lights were originally on
        if (roomLights != null)
        {
            originalLightStates = new bool[roomLights.Length];

            for (int i = 0; i < roomLights.Length; i++)
            {
                if (roomLights[i] != null)
                    originalLightStates[i] = roomLights[i].enabled;
            }
        }
        else
        {
            originalLightStates = new bool[0];
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (powerOutageMessage != null)
            powerOutageMessage.SetActive(false);

        if (vignetteOverlay != null)
        {
            vignetteOverlay.gameObject.SetActive(false);

            Color color = vignetteOverlay.color;
            color.a = 0f;
            vignetteOverlay.color = color;

            vignetteOverlay.raycastTarget = false;
        }
    }

    void Update()
    {

        if (flashlightUnlocked &&
        flashlightLight != null &&
        Keyboard.current != null &&
        Keyboard.current.fKey.wasPressedThisFrame)
        {
            flashlightLight.enabled = !flashlightLight.enabled;
        }

        if (!playerNearby || !powerOutage)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ResetPower();
        }
    }

    // =====================================
    // REGISTER BROKEN LIGHT
    // =====================================



    IEnumerator OutageCountdown()
    {
        countdownRunning = true;

        float timer = outageCountdown;

        if (countdownMessage != null)
            countdownMessage.SetActive(true);

        while (timer > 0)
        {
            // Cancel if enough problems get repaired
            if (powerProblems.Count < problemsRequired)
            {
                CancelOutageCountdown();
                yield break;
            }

            // Pause countdown during Yarn dialogue
            if (dialogueRunner != null &&
                dialogueRunner.IsDialogueRunning)
            {
                if (countdownText != null)
                    countdownText.text = "POWER FAILURE PAUSED";

                yield return null;
                continue;
            }

            if (countdownText != null)
                countdownText.text = "POWER FAILURE IN: " +
                    Mathf.CeilToInt(timer);

            yield return new WaitForSeconds(1f);

            timer -= 1f;
        }

        if (powerProblems.Count < problemsRequired)
        {
            CancelOutageCountdown();
            yield break;
        }

        // Double-check dialogue before blackout
        if (dialogueRunner != null &&
            dialogueRunner.IsDialogueRunning)
        {
            while (dialogueRunner.IsDialogueRunning)
                yield return null;
        }

        if (countdownMessage != null)
            countdownMessage.SetActive(false);

        countdownRunning = false;
        outageCountdownRoutine = null;

        TriggerPowerOutage();
    }

    void CancelOutageCountdown()
    {
        if (outageCountdownRoutine != null)
        {
            StopCoroutine(outageCountdownRoutine);
            outageCountdownRoutine = null;
        }

        countdownRunning = false;

        if (countdownMessage != null)
            countdownMessage.SetActive(false);

        Debug.Log("Power outage countdown cancelled!");
    }


    // =====================================
    // POWER OUTAGE
    // =====================================

    void TriggerPowerOutage()
    {
        StartBlackoutFog();
        if (powerOutage) return;

        powerOutage = true;
        outageArmed = false;

        // Give the player a flashlight
        flashlightUnlocked = true;

        if (flashlight != null)
            flashlight.SetActive(true);

        if (flashlightLight != null)
            flashlightLight.enabled = true;

        // Show breaker box outline
        if (breakerOutline != null)
            breakerOutline.SetActive(true);

        Debug.Log("POWER OUTAGE STARTED!");

        // Turn on vignette
        SetVignette(vignetteStrength);

        // Turn off room lights
        for (int i = 0; i < roomLights.Length; i++)
        {
            if (roomLights[i] != null)
            {
                roomLights[i].enabled = false;
            }
        }

        // Reset all active problems
        List<HauntedProblem> problemsToReset =
            new List<HauntedProblem>(activeProblems);

        foreach (HauntedProblem problem in problemsToReset)
        {
            if (problem != null)
            {
                problem.ResetProblemFromOutage();
            }
        }

        if (powerOutageMessage != null)
            powerOutageMessage.SetActive(true);

        if (playerNearby && interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }
    // =====================================
    // VIGNETTE EFFECT
    // =====================================

    void SetVignette(float targetAlpha)
    {
        if (vignetteOverlay == null)
        {
            Debug.LogError("Vignette Overlay is NOT assigned!");
            return;
        }

        if (vignetteRoutine != null)
        {
            StopCoroutine(vignetteRoutine);
        }

        vignetteOverlay.gameObject.SetActive(true);

        vignetteRoutine = StartCoroutine(FadeVignette(targetAlpha));
    }

    IEnumerator FadeVignette(float targetAlpha)
    {
        Color color = vignetteOverlay.color;

        while (Mathf.Abs(color.a - targetAlpha) > 0.01f)
        {
            color.a = Mathf.MoveTowards(
                color.a,
                targetAlpha,
                vignetteFadeSpeed * Time.deltaTime
            );

            vignetteOverlay.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        vignetteOverlay.color = color;

        if (targetAlpha <= 0f)
        {
            vignetteOverlay.gameObject.SetActive(false);
        }

        vignetteRoutine = null;
    }

    // =====================================
    // BREAKER BOX INTERACTION
    // =====================================

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(powerOutage);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    // =====================================
    // RESET POWER
    // =====================================

    public void ResetPower()
    {
        ResetBlackoutFog();
        if (!powerOutage)
            return;

        // Hide breaker box outline
        if (breakerOutline != null)
            breakerOutline.SetActive(false);

        powerOutage = false;

        // Restore original room light states
        for (int i = 0; i < roomLights.Length; i++)
        {
            if (roomLights[i] != null)
                roomLights[i].enabled = originalLightStates[i];
        }

        // Hide outage message
        if (powerOutageMessage != null)
            powerOutageMessage.SetActive(false);

        // Fade vignette away
        SetVignette(0f);

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        Debug.Log("Power restored!");
    }

    public void RegisterProblem(HauntedProblem problem)
    {
        if (problem == null)
            return;

        activeProblems.Add(problem);
        powerProblems.Add(problem);

        Debug.Log("Active power problems: " + powerProblems.Count);

        if (powerProblems.Count >= problemsRequired &&
            outageArmed &&
            !countdownRunning &&
            !powerOutage)
        {
            outageCountdownRoutine = StartCoroutine(OutageCountdown());
        }
    }

    public void RemoveProblem(HauntedProblem problem)
    {
        if (problem == null)
            return;

        activeProblems.Remove(problem);
        powerProblems.Remove(problem);

        Debug.Log("Active power problems: " + powerProblems.Count);

        if (powerProblems.Count < problemsRequired)
        {
            outageArmed = true;

            if (countdownRunning)
                CancelOutageCountdown();
        }
    }

    void StartBlackoutFog()
    {
        if (!useFog) return;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;

        RenderSettings.fogColor = blackoutFogColor;
        RenderSettings.fogDensity = blackoutFogDensity;

        Debug.Log("Blackout fog activated!");
    }

    void ResetBlackoutFog()
    {
        if (!useFog) return;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;

        RenderSettings.fogColor = normalFogColor;
        RenderSettings.fogDensity = normalFogDensity;

        Debug.Log("Blackout fog removed!");
    }
}

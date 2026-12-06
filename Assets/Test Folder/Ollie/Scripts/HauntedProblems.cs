
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HauntedProblem : MonoBehaviour
{
    public enum ProblemType
    {
        HauntedLight,
        BrokenArcade
    }

    // =====================================
    // PROBLEM SETTINGS
    // =====================================

    [Header("Problem Type")]
    public ProblemType problemType;

    [Header("Problem Meter")]
    public float problemValue = 20f;

    [Header("Problem Indicator")]
    public GameObject indicator;
    public float heightAboveObject = 1f;

    private bool problemActive;
    private Camera playerCamera;

    public bool IsHaunted { get; private set; }

    // =====================================
    // LIGHT SETTINGS
    // =====================================

    [Header("Light Settings")]
    public Light targetLight;
    public float minFlickerTime = 0.1f;
    public float maxFlickerTime = 0.8f;

    private float flickerTimer;
    private bool originalLightState;

    // =====================================
    // ARCADE SETTINGS
    // =====================================

    [Header("Arcade Settings")]
    public float repairTime = 4f;
    public GameObject arcadeRepairPanel;
    public Slider arcadeRepairSlider;

    private float arcadeProgress;

    // =====================================
    // LIGHT REPAIR MINIGAME
    // =====================================

    [Header("Light Repair UI")]
    public GameObject lightRepairPanel;
    public RectTransform oldBulb;
    public GameObject emptySocket;
    public RectTransform newBulb;
    public RectTransform socket;

    [Header("Light Repair Settings")]
    public float turnsRequired = 360f;
    public float rotationSensitivity = 0.2f;

    private float rotationProgress;
    private float previousMouseX;

    [Header("Old Bulb Animation")]
    public Animator oldBulbAnimator;
    public string oldBulbAnimationName = "OldBulbRotate";

    private enum RepairStep
    {
        UnscrewBulb,
        ReplaceBulb
    }

    private RepairStep currentStep;

    private bool rotatingBulb;
    private bool draggingNewBulb;

    private Vector2 newBulbStartPosition;
    private Quaternion oldBulbStartRotation;

    private Canvas canvas;

    // =====================================
    // PLAYER SETTINGS
    // =====================================

    [Header("Player Controls")]
    public MonoBehaviour playerMovement;
    public MonoBehaviour cameraLook;

    private bool playerNearby;
    private bool minigameOpen;

    private bool movementWasEnabled;
    private bool cameraWasEnabled;

    // =====================================
    // START
    // =====================================

    void Start()
    {
        playerCamera = Camera.main;

        if (indicator != null)
            indicator.SetActive(false);

        if (targetLight != null)
            originalLightState = targetLight.enabled;

        if (lightRepairPanel != null)
        {
            canvas = lightRepairPanel.GetComponentInParent<Canvas>();
            lightRepairPanel.SetActive(false);
        }

        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        if (oldBulb != null)
            oldBulbStartRotation = oldBulb.localRotation;

        if (newBulb != null)
        {
            newBulbStartPosition = newBulb.anchoredPosition;
            newBulb.gameObject.SetActive(false);
        }

        if (emptySocket != null)
            emptySocket.SetActive(false);

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 0;
    }

    // =====================================
    // UPDATE
    // =====================================

    void Update()
    {
        HandleLightFlicker();

        // Continue minigame even if player leaves trigger
        if (minigameOpen)
        {
            HandleLightMinigame();
            return;
        }

        if (!playerNearby || !IsHaunted)
            return;

        if (problemType == ProblemType.HauntedLight)
        {
            HandleLightInteraction();
        }

        if (problemType == ProblemType.BrokenArcade)
        {
            HandleArcadeRepair();
        }
    }

    // =====================================
    // PROBLEM INDICATOR
    // =====================================

    void LateUpdate()
    {
        if (!problemActive || indicator == null)
            return;

        Collider objectCollider = GetComponent<Collider>();

        if (objectCollider != null)
        {
            indicator.transform.position = new Vector3(
                objectCollider.bounds.center.x,
                objectCollider.bounds.max.y + heightAboveObject,
                objectCollider.bounds.center.z
            );
        }
        else
        {
            indicator.transform.position =
                transform.position + Vector3.up * heightAboveObject;
        }

        if (playerCamera != null)
        {
            Vector3 direction =
                playerCamera.transform.position -
                indicator.transform.position;

            if (direction != Vector3.zero)
            {
                indicator.transform.rotation =
                    Quaternion.LookRotation(direction);
            }
        }
    }

    // =====================================
    // START HAUNTING
    // =====================================

    public void StartHaunting()
    {
        if (IsHaunted)
            return;

        IsHaunted = true;
        problemActive = true;

        if (BullshitMeter.Instance != null)
            BullshitMeter.Instance.AddProblem(this);

        if (indicator != null)
            indicator.SetActive(true);

        if (problemType == ProblemType.HauntedLight)
        {
            flickerTimer = 0;
        }

        if (problemType == ProblemType.BrokenArcade)
        {
            arcadeProgress = 0;

            if (arcadeRepairSlider != null)
                arcadeRepairSlider.value = 0;
        }

        Debug.Log(gameObject.name + " is being haunted!");
    }

    // =====================================
    // SOLVE HAUNTING
    // =====================================

    public void SolveHaunting()
    {
        if (!IsHaunted)
            return;

        IsHaunted = false;
        problemActive = false;

        if (BullshitMeter.Instance != null)
            BullshitMeter.Instance.SolveProblem(this);

        if (indicator != null)
            indicator.SetActive(false);

        if (targetLight != null)
            targetLight.enabled = true;

        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        Debug.Log(gameObject.name + " is no longer haunted!");
    }

    // =====================================
    // LIGHT FLICKERING
    // =====================================

    void HandleLightFlicker()
    {
        if (problemType != ProblemType.HauntedLight)
            return;

        if (!IsHaunted || targetLight == null)
            return;

        flickerTimer -= Time.deltaTime;

        if (flickerTimer <= 0)
        {
            targetLight.enabled = !targetLight.enabled;

            flickerTimer = Random.Range(
                minFlickerTime,
                maxFlickerTime
            );
        }
    }

    // =====================================
    // LIGHT INTERACTION
    // =====================================

    void HandleLightInteraction()
    {
        if (minigameOpen || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenLightMinigame();
        }
    }

    // =====================================
    // OPEN LIGHT MINIGAME
    // =====================================

    void OpenLightMinigame()
    {
        if (lightRepairPanel == null)
        {
            Debug.LogError("Light Repair Panel is missing!");
            return;
        }

        minigameOpen = true;

        // Reset minigame
        currentStep = RepairStep.UnscrewBulb;
        rotationProgress = 0f;
        rotatingBulb = false;
        draggingNewBulb = false;

        // Reset old bulb
        if (oldBulb != null)
        {
            oldBulb.gameObject.SetActive(true);
            oldBulb.localRotation = oldBulbStartRotation;
        }

        // Reset empty socket
        if (emptySocket != null)
            emptySocket.SetActive(false);

        // Reset new bulb
        if (newBulb != null)
        {
            newBulb.gameObject.SetActive(false);
            newBulb.anchoredPosition = newBulbStartPosition;
        }

        lightRepairPanel.SetActive(true);

        // Remember original player settings
        if (playerMovement != null)
        {
            movementWasEnabled = playerMovement.enabled;
            playerMovement.enabled = false;
        }

        if (cameraLook != null)
        {
            cameraWasEnabled = cameraLook.enabled;
            cameraLook.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // =====================================
    // LIGHT MINIGAME INPUT
    // =====================================

    void HandleLightMinigame()
    {
        if (!minigameOpen || Mouse.current == null)
            return;

        if (currentStep == RepairStep.UnscrewBulb)
            HandleOldBulb();

        if (currentStep == RepairStep.ReplaceBulb)
            HandleNewBulb();
    }

    // =====================================
    // UI CAMERA
    // =====================================

    Camera GetUICamera()
    {
        if (canvas == null)
            return null;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        return canvas.worldCamera;
    }

    // =====================================
    // ROTATE OLD BULB
    // =====================================

    void HandleOldBulb()
    {
        if (oldBulb == null || Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Camera uiCamera = GetUICamera();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                oldBulb,
                mousePosition,
                uiCamera))
            {
                rotatingBulb = true;
                previousMouseX = mousePosition.x;
            }
        }

        if (Mouse.current.leftButton.isPressed && rotatingBulb)
        {
            float currentMouseX = mousePosition.x;

            float mouseDifference = mousePosition.x - previousMouseX;
            float rotationAmount = mouseDifference * rotationSensitivity;

            oldBulb.Rotate(0f, 0f, -rotationAmount);

            rotationProgress += Mathf.Abs(rotationAmount);

            // Play animation when the old bulb is rotated
            if (Mathf.Abs(mouseDifference) > 0.1f)
            {
                if (oldBulbAnimator != null &&
                    !oldBulbAnimator.GetCurrentAnimatorStateInfo(0).IsName(oldBulbAnimationName))
                {
                    oldBulbAnimator.Play(oldBulbAnimationName, 0, 0f);
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            rotatingBulb = false;
        }
    }

    // =====================================
    // REMOVE OLD BULB
    // =====================================

    void OldBulbRemoved()
    {
        rotatingBulb = false;

        currentStep = RepairStep.ReplaceBulb;

        if (oldBulb != null)
            oldBulb.gameObject.SetActive(false);

        if (emptySocket != null)
            emptySocket.SetActive(true);

        if (newBulb != null)
            newBulb.gameObject.SetActive(true);
    }

    // =====================================
    // DRAG NEW BULB
    // =====================================

    void HandleNewBulb()
    {
        if (newBulb == null || socket == null || canvas == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Camera uiCamera = GetUICamera();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                newBulb,
                mousePosition,
                uiCamera))
            {
                draggingNewBulb = true;
            }
        }

        if (Mouse.current.leftButton.isPressed && draggingNewBulb)
        {
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvas.transform as RectTransform,
                mousePosition,
                uiCamera,
                out Vector3 worldPosition))
            {
                newBulb.position = worldPosition;
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame &&
            draggingNewBulb)
        {
            draggingNewBulb = false;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                socket,
                mousePosition,
                uiCamera))
            {
                FinishLightRepair();
            }
            else
            {
                newBulb.anchoredPosition = newBulbStartPosition;
            }
        }
    }

    // =====================================
    // FINISH LIGHT REPAIR
    // =====================================

    void FinishLightRepair()
    {
        minigameOpen = false;

        // Turn the light back on
        if (targetLight != null)
            targetLight.enabled = true;

        // Solve the problem
        SolveHaunting();

        // Close repair UI
        if (lightRepairPanel != null)
            lightRepairPanel.SetActive(false);

        // Restore player movement
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
            Debug.Log("Player movement restored!");
        }

        // Restore camera movement
        if (cameraLook != null)
        {
            cameraLook.enabled = true;
            Debug.Log("Camera movement restored!");
        }

        // Lock mouse again
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Light successfully repaired!");
    }

    // =====================================
    // ARCADE REPAIR
    // =====================================

    void HandleArcadeRepair()
    {
        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(true);

        if (Keyboard.current != null &&
            Keyboard.current.eKey.isPressed)
        {
            arcadeProgress += Time.deltaTime / repairTime;

            arcadeProgress = Mathf.Clamp01(arcadeProgress);

            if (arcadeRepairSlider != null)
                arcadeRepairSlider.value = arcadeProgress;
        }

        if (arcadeProgress >= 1f)
        {
            FinishArcadeRepair();
        }
    }

    void FinishArcadeRepair()
    {
        SolveHaunting();

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 1;

        Debug.Log("Arcade successfully repaired!");
    }

    // =====================================
    // PLAYER DETECTION
    // =====================================

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (arcadeRepairPanel != null)
                arcadeRepairPanel.SetActive(false);
        }
    }
}

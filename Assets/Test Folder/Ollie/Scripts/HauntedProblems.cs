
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

    public enum ArcadeRepairType
    {
        HoldButton,
        Timing
    }

    [Header("Arcade Settings")]
    public ArcadeRepairType arcadeRepairType;

    public GameObject arcadeRepairPanel;

    // Hold E minigame
    [Header("Hold E Repair")]
    public Slider arcadeRepairSlider;
    public float repairTime = 4f;

    // Timing minigame
    [Header("Timing Repair")]
    public RectTransform timingTrack;
    public RectTransform timingMarker;
    public RectTransform timingTarget;
    public Slider timingProgressSlider;

    public float timingMoveSpeed = 350f;
    public float timingHoldDuration = 3f;

    private float arcadeProgress;
    private float timingProgress;
    private bool arcadeMinigameOpen;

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

    [Header("Old Bulb Sprite Animation")]
    public Image oldBulbImage;
    public Sprite[] bulbRotationFrames;

    private float bulbAnimationProgress = 0f;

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
    private bool controlsSaved;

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
        {
            oldBulbStartRotation = oldBulb.localRotation;

            // Automatically find the Image component
            if (oldBulbImage == null)
                oldBulbImage = oldBulb.GetComponent<Image>();
        }

        if (oldBulbImage != null &&
            bulbRotationFrames != null &&
            bulbRotationFrames.Length > 0)
        {
            oldBulbImage.sprite = bulbRotationFrames[0];
        }

        if (newBulb != null)
        {
            newBulbStartPosition = newBulb.anchoredPosition;
            newBulb.gameObject.SetActive(false);
        }

        if (emptySocket != null)
            emptySocket.SetActive(false);
        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 0;
    }

    // =====================================
    // UPDATE
    // =====================================

    void Update()
    {
        HandleLightFlicker();

        if (minigameOpen)
        {
            if (problemType == ProblemType.HauntedLight)
                HandleLightMinigame();

            if (problemType == ProblemType.BrokenArcade)
                HandleArcadeMinigame();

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

        // Mark the problem as active FIRST
        IsHaunted = true;
        problemActive = true;

        // Add to the problem meter
        if (BullshitMeter.Instance != null)
            BullshitMeter.Instance.AddProblem(this);

        // Show problem indicator
        if (indicator != null)
            indicator.SetActive(true);

        // Set up the specific problem
        if (problemType == ProblemType.HauntedLight)
        {
            flickerTimer = 0;
        }

        if (problemType == ProblemType.BrokenArcade)
        {
            ResetArcadeMinigame();
        }

        // Register LAST because this can trigger a power outage
        if (PowerOutageManager.Instance != null)
        {
            PowerOutageManager.Instance.RegisterProblem(this);
        }

        Debug.Log(gameObject.name + " is being haunted!");
    }


    // =====================================
    // SOLVE HAUNTING
    // =====================================

    public void SolveHaunting()
    {
        if (PowerOutageManager.Instance != null)
        {
            PowerOutageManager.Instance.RemoveProblem(this);
        }
    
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
        bulbAnimationProgress = 0f;
        rotatingBulb = false;
        draggingNewBulb = false;

        // Reset old bulb
        if (oldBulb != null)
        {
            oldBulb.gameObject.SetActive(true);
            oldBulb.localRotation = oldBulbStartRotation;
        }

        // Reset old bulb sprite to first frame
        if (oldBulbImage != null &&
            bulbRotationFrames != null &&
            bulbRotationFrames.Length > 0)
        {
            oldBulbImage.sprite = bulbRotationFrames[0];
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

        FreezePlayerControls();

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
    // ROTATE OLD BULB WITH SPRITE FRAMES
    // =====================================


    void HandleOldBulb()
    {
        if (oldBulb == null || Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Camera uiCamera = GetUICamera();

        // Check if the player clicks the old bulb
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                oldBulb,
                mousePosition,
                uiCamera))
            {
                // Add rotation progress with each click
                float rotationAmount = turnsRequired / 10f;

                rotationProgress += rotationAmount;

                // Update sprite animation
                if (oldBulbImage != null &&
                    bulbRotationFrames != null &&
                    bulbRotationFrames.Length > 0)
                {
                    bulbAnimationProgress = Mathf.Clamp01(
                        rotationProgress / turnsRequired
                    );

                    int frame = Mathf.FloorToInt(
                        bulbAnimationProgress *
                        (bulbRotationFrames.Length - 1)
                    );

                    frame = Mathf.Clamp(
                        frame,
                        0,
                        bulbRotationFrames.Length - 1
                    );

                    oldBulbImage.sprite = bulbRotationFrames[frame];
                }

                // Check if bulb is fully unscrewed
                if (rotationProgress >= turnsRequired)
                {
                    OldBulbRemoved();
                }
            }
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

        if (targetLight != null)
            targetLight.enabled = true;

        SolveHaunting();

        if (lightRepairPanel != null)
            lightRepairPanel.SetActive(false);

        RestorePlayerControls();

        Debug.Log("Light repaired!");
    }


    // =====================================
    // ARCADE INTERACTION
    // =====================================

    void HandleArcadeRepair()
    {
        if (PowerOutageManager.Instance != null &&
            PowerOutageManager.Instance.powerOutage)
            return;

        // Press E once to open the arcade minigame
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenArcadeMinigame();
        }
    }


    // =====================================
    // OPEN ARCADE MINIGAME
    // =====================================

    void OpenArcadeMinigame()
    {
        if (arcadeRepairPanel == null)
        {
            Debug.LogError("Arcade Repair Panel is missing!");
            return;
        }

        minigameOpen = true;
        arcadeMinigameOpen = true;

        arcadeProgress = 0f;
        timingProgress = 0f;

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 0f;

        if (timingProgressSlider != null)
            timingProgressSlider.value = 0f;

        // Reset marker position
        if (timingMarker != null && timingTrack != null)
            timingMarker.anchoredPosition = new Vector2(
                -timingTrack.rect.width / 2f +
                timingMarker.rect.width / 2f,
                timingMarker.anchoredPosition.y
            );

        arcadeRepairPanel.SetActive(true);
        FreezePlayerControls();
    

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    // =====================================
    // ARCADE MINIGAME
    // =====================================

    void HandleArcadeMinigame()
    {
        if (!arcadeMinigameOpen || Keyboard.current == null)
            return;

        // Close minigame if a power outage happens
        if (PowerOutageManager.Instance != null &&
            PowerOutageManager.Instance.powerOutage)
        {
            CloseArcadeMinigame();
            return;
        }

        // Choose which minigame to play
        if (arcadeRepairType == ArcadeRepairType.HoldButton)
        {
            HandleHoldRepair();
        }
        else if (arcadeRepairType == ArcadeRepairType.Timing)
        {
            HandleTimingRepair();
        }
    }


    // =====================================
    // VARIANT 1: HOLD E
    // =====================================

    void HandleHoldRepair()
    {
        if (Keyboard.current.eKey.isPressed)
        {
            arcadeProgress += Time.deltaTime / repairTime;
            arcadeProgress = Mathf.Clamp01(arcadeProgress);
        }
        else
        {
            // Lose progress when E is released
            arcadeProgress = 0f;
        }

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = arcadeProgress;

        if (arcadeProgress >= 1f)
            FinishArcadeRepair();
    }


    // =====================================
    // VARIANT 2: TIMING MINIGAME
    // =====================================

    void HandleTimingRepair()
    {
        if (timingTrack == null ||
            timingMarker == null ||
            timingTarget == null)
            return;

        float movement = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movement -= 1f;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movement += 1f;

        // Move the green marker
        float minX = -timingTrack.rect.width / 2f +
                     timingMarker.rect.width / 2f;

        float maxX = timingTrack.rect.width / 2f -
                     timingMarker.rect.width / 2f;

        Vector2 position = timingMarker.anchoredPosition;

        position.x += movement * timingMoveSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(position.x, minX, maxX);

        timingMarker.anchoredPosition = position;

        // Check if marker is inside the target zone
        float distance = Mathf.Abs(
            timingMarker.anchoredPosition.x -
            timingTarget.anchoredPosition.x
        );

        float allowedDistance =
            (timingTarget.rect.width -
             timingMarker.rect.width) / 2f;

        bool insideTarget = distance <= allowedDistance;

        if (insideTarget)
        {
            timingProgress += Time.deltaTime;
        }
        else
        {
            // Progress resets if the player leaves the target
            timingProgress = 0f;
        }

        // Update progress slider
        if (timingProgressSlider != null)
        {
            timingProgressSlider.value =
                timingProgress / timingHoldDuration;
        }

        if (timingProgress >= timingHoldDuration)
            FinishArcadeRepair();
    }


    // =====================================
    // FINISH ARCADE REPAIR
    // =====================================

    void FinishArcadeRepair()
    {
        arcadeMinigameOpen = false;
        minigameOpen = false;

        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        SolveHaunting();

        RestorePlayerControls();

        Debug.Log("Arcade successfully repaired!");
    }


    // =====================================
    // CLOSE ARCADE MINIGAME
    // =====================================

    void CloseArcadeMinigame()
    {
        bool wasOpen = arcadeMinigameOpen;

        arcadeMinigameOpen = false;
        minigameOpen = false;

        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        arcadeProgress = 0f;
        timingProgress = 0f;

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 0f;

        if (timingProgressSlider != null)
            timingProgressSlider.value = 0f;

        // Only restore controls if the minigame was actually open
        if (wasOpen)
            RestorePlayerControls();
    }



    // =====================================
    // RESET ARCADE MINIGAME
    // =====================================

    void ResetArcadeMinigame()
    {
        if (arcadeMinigameOpen)
        {
            CloseArcadeMinigame();
        }
        else
        {
            arcadeProgress = 0f;
            timingProgress = 0f;

            if (arcadeRepairPanel != null)
                arcadeRepairPanel.SetActive(false);

            if (arcadeRepairSlider != null)
                arcadeRepairSlider.value = 0f;

            if (timingProgressSlider != null)
                timingProgressSlider.value = 0f;
        }

        Debug.Log("Arcade minigame reset!");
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

            if (problemType == ProblemType.BrokenArcade)
            {
                ResetArcadeMinigame();
            }
        }
    }

    public void ResetProblemFromOutage()
    {
        if (problemType == ProblemType.BrokenArcade)
        {
            CloseArcadeMinigame();
        }
        // Remove this problem from the meter FIRST
        if (BullshitMeter.Instance != null)
        {
            BullshitMeter.Instance.SolveProblem(this);
        }

        // Remove it from the power manager
        if (PowerOutageManager.Instance != null)
        {
            PowerOutageManager.Instance.RemoveProblem(this);
        }

        // Reset problem state
        problemActive = false;
        IsHaunted = false;

        // Stop light flickering
        if (targetLight != null)
        {
            targetLight.enabled = false;
        }

        // Hide indicator
        if (indicator != null)
        {
            indicator.SetActive(false);
        }

        // Close minigames
        if (arcadeRepairPanel != null)
            arcadeRepairPanel.SetActive(false);

        if (lightRepairPanel != null)
            lightRepairPanel.SetActive(false);

        // Reset arcade progress
        arcadeProgress = 0f;

        if (arcadeRepairSlider != null)
            arcadeRepairSlider.value = 0f;

        Debug.Log("Problem reset by power outage!");
    }

    // =====================================
    // FREEZE PLAYER CONTROLS
    // =====================================

    void FreezePlayerControls()
    {
        // Save original states
        if (!controlsSaved)
        {
            if (playerMovement != null)
                movementWasEnabled = playerMovement.enabled;

            if (cameraLook != null)
                cameraWasEnabled = cameraLook.enabled;

            controlsSaved = true;
        }

        // Disable movement
        if (playerMovement != null)
            playerMovement.enabled = false;

        // Disable camera
        if (cameraLook != null)
            cameraLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    // =====================================
    // RESTORE PLAYER CONTROLS
    // =====================================

    void RestorePlayerControls()
    {
        if (!controlsSaved)
            return;

        if (playerMovement != null)
            playerMovement.enabled = movementWasEnabled;

        if (cameraLook != null)
            cameraLook.enabled = cameraWasEnabled;

        controlsSaved = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Player movement and camera restored!");
    }

}

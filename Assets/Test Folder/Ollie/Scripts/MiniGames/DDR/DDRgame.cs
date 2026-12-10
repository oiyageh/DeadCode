
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DDRGame : MonoBehaviour
{
    [System.Serializable]
    public class Note
    {
        public RectTransform rect;
        public int lane;
    }

    [Header("Player Freeze")]
    public MonoBehaviour playerMovement;
    public MonoBehaviour playerCamera;

    [Header("Game UI")]
    public GameObject rhythmGamePanel;
    public GameObject completionPanel;

    [Header("Note Settings")]
    public RectTransform notePrefab;
    public RectTransform notesParent;
    public Sprite[] arrowSprites = new Sprite[4];

    public float[] laneXPositions = new float[4]
        { -240, -80, 80, 240 };

    public float spawnY = -400f;
    public float targetY = 300f;
    public float noteSpeed = 400f;
    public float spawnInterval = 0.8f;

    [Header("Music")]
    public AudioSource music;

    [Header("Hit Timing")]
    public float perfectWindow = 0.08f;
    public float greatWindow = 0.15f;
    public float goodWindow = 0.25f;
    public float missWindow = 0.35f;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text missText;
    public TMP_Text judgmentText;
    public TMP_Text finalScoreText;

    private List<Note> activeNotes = new List<Note>();

    private float spawnTimer;
    private int score;
    private int combo;
    private int misses;

    private bool gameActive = false;
    private bool gameEnded = false;
    private double songEndTime;
    private bool songStarted;

    void Start()
    {
        gameActive = false;
        gameEnded = false;

        if (rhythmGamePanel != null)
            rhythmGamePanel.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    void Update()
    {
        if (!gameActive || gameEnded)
            return;

        CheckMusicEnd();

        if (gameEnded)
            return;

        SpawnRandomNotes();
        MoveNotes();
        CheckInput();
    }

    // Automatically starts the minigame.
    public void StartGame()
    {
        score = 0;
        combo = 0;
        misses = 0;
        spawnTimer = 0f;

        gameEnded = false;
        gameActive = true;

        ClearNotes();

        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (rhythmGamePanel != null)
            rhythmGamePanel.SetActive(true);

        UpdateUI();

        if (judgmentText != null)
            judgmentText.text = "";

        if (music != null && music.clip != null)
        {
            music.loop = false;
            music.Stop();
            music.time = 0f;

            music.Play();

            songEndTime = AudioSettings.dspTime + music.clip.length;
            songStarted = true;

            Debug.Log("DDR Song Started: " + music.clip.name);
        }
        else
        {
            Debug.LogError("DDR Music or AudioClip is missing!");
        }
        // Freeze player movement and camera.
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerCamera != null)
            playerCamera.enabled = false;
        // Unlock mouse for the minigame.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CheckMusicEnd()
    {
        if (!songStarted || gameEnded)
            return;

        if (AudioSettings.dspTime >= songEndTime)
        {
            songStarted = false;
            EndGame();
        }
    }

    void SpawnRandomNotes()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            int randomLane = Random.Range(0, 4);
            SpawnNote(randomLane);
        }
    }

    void SpawnNote(int lane)
    {
        RectTransform newNote = Instantiate(notePrefab, notesParent);

        newNote.anchoredPosition =
            new Vector2(laneXPositions[lane], spawnY);

        Image noteImage = newNote.GetComponent<Image>();

        if (noteImage != null)
            noteImage.sprite = arrowSprites[lane];

        Note note = new Note();
        note.rect = newNote;
        note.lane = lane;

        activeNotes.Add(note);
    }

    void MoveNotes()
    {
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            Note note = activeNotes[i];

            if (note.rect == null)
            {
                activeNotes.RemoveAt(i);
                continue;
            }

            Vector2 position = note.rect.anchoredPosition;
            position.y += noteSpeed * Time.deltaTime;
            note.rect.anchoredPosition = position;

            float timeDifference =
                (position.y - targetY) / noteSpeed;

            if (timeDifference > missWindow)
            {
                MissNote(note);
                activeNotes.RemoveAt(i);
            }
        }
    }

    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            CheckLane(0);

        if (Input.GetKeyDown(KeyCode.DownArrow))
            CheckLane(1);

        if (Input.GetKeyDown(KeyCode.UpArrow))
            CheckLane(2);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            CheckLane(3);
    }

    void CheckLane(int lane)
    {
        Note closestNote = null;
        float closestDistance = float.MaxValue;

        foreach (Note note in activeNotes)
        {
            if (note.lane != lane || note.rect == null)
                continue;

            float distance = Mathf.Abs(
                targetY - note.rect.anchoredPosition.y
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNote = note;
            }
        }

        if (closestNote == null)
            return;

        float timing = closestDistance / noteSpeed;

        if (timing <= missWindow)
        {
            HitNote(closestNote, timing);
            activeNotes.Remove(closestNote);
        }
    }

    void HitNote(Note note, float timing)
    {
        if (timing <= perfectWindow)
        {
            score += 300;
            combo++;
            ShowJudgment("PERFECT!");
        }
        else if (timing <= greatWindow)
        {
            score += 200;
            combo++;
            ShowJudgment("GREAT!");
        }
        else if (timing <= goodWindow)
        {
            score += 100;
            combo++;
            ShowJudgment("GOOD!");
        }
        else
        {
            MissNote(note);
            return;
        }

        if (note.rect != null)
            Destroy(note.rect.gameObject);

        UpdateUI();
    }

    void MissNote(Note note)
    {
        misses++;
        combo = 0;

        ShowJudgment("MISS!");

        if (note.rect != null)
            Destroy(note.rect.gameObject);

        UpdateUI();
    }

    void ShowJudgment(string message)
    {
        if (judgmentText != null)
            judgmentText.text = message;
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (comboText != null)
            comboText.text = "Combo: " + combo;

        if (missText != null)
            missText.text = "Misses: " + misses;
    }

    void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        gameActive = false;

        // Remove remaining arrows.
        ClearNotes();

        // Stop the music.
        if (music != null)
            music.Stop();

        // Show final score.
        if (finalScoreText != null)
            finalScoreText.text =
                "FINAL SCORE: " + score +
                "\nMISSES: " + misses;

        // Hide the actual rhythm game.
        if (rhythmGamePanel != null)
            rhythmGamePanel.SetActive(false);

        // Show the score screen.
        if (completionPanel != null)
            completionPanel.SetActive(true);

        // Automatically close after 5 seconds.
        Invoke(nameof(ContinueGame), 5f);
    }

    void ClearNotes()
    {
        foreach (Note note in activeNotes)
        {
            if (note.rect != null)
                Destroy(note.rect.gameObject);
        }

        activeNotes.Clear();
    }

    // Connect to the Continue button.

    public void ContinueGame()
    {
        songStarted = false;
        CancelInvoke(nameof(ContinueGame));

        if (music != null)
            music.Stop();

        gameActive = false;
        gameEnded = false;

        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (rhythmGamePanel != null)
            rhythmGamePanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerCamera != null)
            playerCamera.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Do NOT deactivate the entire DDR GameObject.
    }

}
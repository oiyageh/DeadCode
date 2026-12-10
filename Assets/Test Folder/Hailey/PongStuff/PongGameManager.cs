using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PongGameManager : MonoBehaviour
{
    public PongActiveHandler pongActiveHandler;
    public Rigidbody2D ballBody;

    public float forceAmount = 10f;

    public int xLaunchVelocity = 20;
    public int yLaunchVelocity = 15;

    public bool ballLaunched;

    public int score;

    public TextMeshProUGUI scoreTextBox;
    public TextMeshProUGUI pressSpace;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeScore();
    }

    // Update is called once per frame
    void Update()
    {
        if (!ballLaunched)
        {
            pressSpace.text = "Press E to launch the ball!";
        }
        else
        {
            pressSpace.text = "";
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (ballLaunched == false)
            {
                StartBall();
                ballLaunched = true;
            }

            Debug.Log("I pressed E");
        }
    }

    private void StartBall()
    {
        int rand = Random.Range(0, 2);

        Debug.Log("Rand returned " + rand);

        if (rand < 1)
        {
            ballBody.AddForce(new Vector2(-xLaunchVelocity, yLaunchVelocity) * forceAmount);
        }
        else
        {
            ballBody.AddForce(new Vector2(xLaunchVelocity, yLaunchVelocity) * forceAmount);
        }
    }

    public void UpdateScore()
    {
        score += 100;
        scoreTextBox.text = "Score: " + score + "/600";
        if (score >= 600)
        {
            pongActiveHandler.gameEnded = true;
            score = 0;
        }
    }

    public void InitializeScore()
    {
        scoreTextBox.text = "Score: " + score + "/600";
    }
}

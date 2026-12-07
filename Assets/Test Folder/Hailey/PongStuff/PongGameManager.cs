using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PongGameManager : MonoBehaviour

{
    public PongActiveHandler pongActiveHandler;
   public Rigidbody2D ballBody;
public InputActionAsset inputActions;

   public float forceAmount = 10f;


   public int xLaunchVelocity = 20;
   public int yLaunchVelocity = 15;

   public bool ballLaunched;


   public int score;

      public TextMeshProUGUI scoreTextBox;

    public TextMeshProUGUI pressSpace;

   private InputAction startAction;


   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
   {
        startAction = inputActions.FindAction("Start", true);
        startAction.Enable();
        InitializeScore();
   }


   // Update is called once per frame
   void Update()
   {
       if (!ballLaunched)
        {
            pressSpace.text = "Press SPACE to launch the ball!";
        }
       else
        {
            pressSpace.text = "";
        }
       if (startAction.WasPressedThisFrame())
       { if(ballLaunched == false)
           {
                 StartBall();
                   ballLaunched = true;
           }


           Debug.Log("I pressed space");
       }
   }






   private void StartBall()
   {
       int rand = Random.Range(0, 2);


       Debug.Log("Rand returned " + rand);


       if (rand <1)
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
        score+=100;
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



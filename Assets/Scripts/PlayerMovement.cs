using System;
using TMPro;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Variablat e UI
    public TMP_Text StopWatchDisplay;
    public TMP_Text GameOverText;
    public TMP_Text EnergyLevelDisplay;
    public TMP_Text ScoreDisplay;

    // Variablat e Levizjes
    private Rigidbody rb;
    public float forwardForce;
    public float sideForce;
    public float jumpForce;

    // Gjendjet e lojes
    private bool offGround = false;
    private bool timerActive = false;
    private bool gameOver = false;
    private bool isWin = false; 

    // Variablat e lojtarit
    public int energyLevel = 3;
    public int score = 0;

    // Kohematesi
    private TimeSpan stopWatchTime;
    private float timeTrack = 0;

    // Pjesa e startimit te lojes
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (GameOverText != null)
            GameOverText.gameObject.SetActive(false);

        if (EnergyLevelDisplay != null)
            EnergyLevelDisplay.text = "Energy: " + energyLevel;

        if (ScoreDisplay != null)
            ScoreDisplay.text = "Score: " + score;
    }

    void Update()
    {
        // Rënie nga platforma
        if (transform.position.y <= -10 && !gameOver)
        {
            TriggerGameOver("You fell off!");
        }

        // Kronometri
        if (timerActive && !gameOver)
        {
            timeTrack += Time.deltaTime;
            stopWatchTime = TimeSpan.FromSeconds(timeTrack);
            StopWatchDisplay.text = stopWatchTime.ToString(@"mm\:ss\:fff");
        }
        // Kur loja mbaron
        else if (gameOver && StopWatchDisplay != null)
        {
            if (isWin)
            {
                StopWatchDisplay.text = "YOU WIN!";
            }
            else
            {
                StopWatchDisplay.text = "Game Over";
            }
        }
    }

    // Levizjet e lojtarit
    void FixedUpdate()
    {
        if (gameOver) return;

        if (Input.GetKey("w"))
            rb.AddForce(0, 0, forwardForce * Time.deltaTime);

        if (Input.GetKey("z"))
            rb.AddForce(0, 0, -forwardForce * Time.deltaTime);

        if (Input.GetKey("d"))
            rb.AddForce(sideForce * Time.deltaTime, 0, 0);

        if (Input.GetKey("a"))
            rb.AddForce(-sideForce * Time.deltaTime, 0, 0);

        if (Input.GetKey("j") && !offGround)
        {
            offGround = true;
            rb.linearVelocity = Vector3.up * jumpForce;
        }
    }

    // Kur ndeshemi me nje objekt
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.name == "End")
            return;

        if (collisionInfo.collider.CompareTag("Obstacle"))
        {
            energyLevel--;
            if (EnergyLevelDisplay != null)
                EnergyLevelDisplay.text = "Energy: " + energyLevel;

            if (energyLevel <= 0 && !gameOver)
                TriggerGameOver("No energy left!");
        }
    }

    void OnCollisionStay(Collision collisionInfo)
    {
        if (collisionInfo.collider.name == "Ground")
            offGround = false;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (gameOver) return;

        Debug.Log("Triggered with: " + collider.name + " - Tag: " + collider.tag);

        if (collider.name == "Start")
        {
            timerActive = true;
            Debug.Log("Timer started!");
        }
        else if (collider.name == "End")
        {
            Debug.Log("END trigger detected - WIN condition!");
            isWin = true;       
            timerActive = false;
            gameOver = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (GameOverText != null)
            {
                GameOverText.gameObject.SetActive(true);
                GameOverText.text = "🏆 YOU WIN! 🏆";
                GameOverText.color = Color.yellow;
                GameOverText.fontSize = 72;
                GameOverText.alignment = TextAlignmentOptions.Center;
            }

            Debug.Log("You reached the END! - VICTORY!");
        }
        else if (collider.CompareTag("PickUp"))
        {
            collider.gameObject.SetActive(false);
            score++;

            if (ScoreDisplay != null)
                ScoreDisplay.text = "Score: " + score;

            // BONUS: rrit energjinë kur merr monedha
            energyLevel++;
            if (EnergyLevelDisplay != null)
                EnergyLevelDisplay.text = "Energy: " + energyLevel;
        }
    }

    private void TriggerGameOver(string message)
    {
        gameOver = true;
        isWin = false; 
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (GameOverText != null)
        {
            GameOverText.gameObject.SetActive(true);
            GameOverText.text = "Game Over: " + message;
            GameOverText.color = Color.red;
            GameOverText.fontSize = 48;
            GameOverText.alignment = TextAlignmentOptions.Center;
        }
    }
}

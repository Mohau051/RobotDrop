using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class PlayerMovement : MonoBehaviour
{
    public TextMeshProUGUI scoreTextTMP;
    private int score = 0;
    public TextMeshProUGUI winMessageTMP;


    public TextMeshProUGUI deathMessageTMP;
    public TextMeshProUGUI startPromptTMP;
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.right; // default movement is right
    private bool isRunning = false;
    private Vector3 originalScale;
    private Animator anim;
    private bool isDead = false; // to prevent multiple triggers



    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
        anim = GetComponent<Animator>();
        if (startPromptTMP != null)
            Debug.Log("Start prompt text is set.");
        else
            Debug.LogWarning("Start prompt text is NOT set!");
    }

    void Update()
    {
        if (isDead)
        {
            // Only allow restart when dead
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartLevel();
            }
            return; // Exit update � ignore other inputs
        }


        // Start the game
        if (!isRunning)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isRunning = true;
                anim.SetBool("isRunning", true);

                // Hide start message
                if (startPromptTMP != null)
                    startPromptTMP.gameObject.SetActive(false);
            }

            return;
        }

        if (isRunning)
        {
            // Flip direction input
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                moveDirection = Vector2.right;
                transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                moveDirection = Vector2.left;
                transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
            }

            // Handle drop animation
            bool falling = rb.linearVelocity.y < -0.1f;
            anim.SetBool("isDropping", falling);
        }
    }


    void FixedUpdate()
    {
        if (isRunning)
        {
            // Constant movement in current direction
            rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rb.linearVelocity.y);
        }
        else if (isDead)
        {
            // Apply extra downward force when dead
            rb.linearVelocity += Vector2.down * 15f * Time.fixedDeltaTime;
        }
        else
        {
            // Idle (before spacebar is pressed)
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.CompareTag("Spike") || collision.CompareTag("Blob")) && !isDead)
        {
            isDead = true;
            isRunning = false;

            // Stop horizontal movement, let player fall naturally
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            // Play death animation
            anim.SetTrigger("Die");

            Debug.Log("Player Died!");

            if (deathMessageTMP != null)
                deathMessageTMP.gameObject.SetActive(true);
        }


        if (collision.gameObject.name.Contains("Win") && !isDead)

        {
            isDead = true; // Reuse same flag to disable controls
            isRunning = false;
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
            Debug.Log("YOU WIN!");

            if (winMessageTMP != null)
                winMessageTMP.gameObject.SetActive(true);

        }

        if (collision.CompareTag("ScoreTrigger") && !isDead)
        {
            score++;
            UpdateScoreUI();
            Destroy(collision.gameObject); // Optional: remove the trigger after passing
        }


    }
    void RestartLevel()
    {
        score = 0;
        UpdateScoreUI(); // Reset text before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }





    void UpdateScoreUI()
    {
        if (scoreTextTMP != null)
            scoreTextTMP.text = "Score: " + score;
    }







}

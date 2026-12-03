using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject skier;
    public Transform skierCamera;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    private Vector2 direction;

    public GameObject gameOverPanel;
    public GameObject[] otherYetis;

    // Behaviors
    public bool followPlayer = false;
    public bool moveLeft = false;
    public bool moveUpLeft = false;
    public bool moveUpRight = false;
    public bool moveDownLeft = false;
    public bool moveDownRight = false;
    public bool blockPlayerPath = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();

        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // Other yetis stop moving if the player is caught
        if (!playerControls.inputEnabled)
        {
            speed = 0;
            animator.SetFloat("Speed", 0f);
            return;
        }
        
        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance)
        {
            if (followPlayer)
            {
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveLeft)
            {
                direction = new Vector2(-1, 0);
            }
            else if (moveUpLeft)
            {
                direction = new Vector2(-1, 1);
            }
            else if (moveUpRight)
            {
                direction = new Vector2(1, 1);
            }
            else if (moveDownLeft)
            {
                direction = new Vector2(-1, -1);
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else
            {
                direction = new Vector2(1, 0);
            }

            if (blockPlayerPath)
            {
                if (skier.transform.position.y < this.transform.position.y + (aggressiveDistance / 3))
                {
                    speed = 0;
                }
            }

            // Normalize direction for consistent speed
            direction.Normalize();

            // Move yeti using new direction
            transform.Translate(direction * speed * Time.deltaTime);

            // Animate walking yeti
            animator.SetFloat("Speed", speed);
        }

        if (skier.transform.position.y < -68)
        {
            speed = 0;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            if (playerControls.isAirborne)
            {
                return;
            }
            
            // Detach camera from skier
            skierCamera.parent = null;
            
            // Rotate skier 90 degrees
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // Reposition skier above the yeti
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            // Stop skier movement on collision
            playerControls.inputEnabled = false;

            // Play roar sound effect if not playing already
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }

            // Enable the "GAME OVER" message, making it appear on-screen
            gameOverPanel.SetActive(true);

            speed = 0;

            // Invoke a method with a delay
            Invoke("RestartScene", 3f);
        }
    }

    void RestartScene()
    {
        // Restart the game based on current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

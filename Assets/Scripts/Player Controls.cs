using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    // Variables and Classes
    public float speed = 4f;
    public float downhillSpeed = 6f;

    public float pushOffVelocity = 6f;
    public float pushFriction = 4f;
    private float currentPushSpeed = 0f;

    public bool inputEnabled = true;

    private Rigidbody2D rb;
    private Animator animator;

    public bool hasStarted = false;

    public AudioSource sfx;
    public AudioClip bonk;
    public AudioClip whoosh;

    public float jumpDuration = 0.5f;
    public float jumpSpeed = 1f;
    private float jumpTimer = 0f;
    public bool isAirborne = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        sfx = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputEnabled == false)
        {
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }

        bool isPushing = false;
        
        // Get value of horizontal input
        float xInput = 0;
        float yInput = 0;
        
        // If the player has not started moving
        if (!hasStarted)
        {
            // If the player presses the down arrow or S key, the bool changes to true
            // This prevents this loop of code from running during the next frame
            // This also results in the player movement beginning
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                hasStarted = true;
            }
            // If the player does not push the down arrow or S key, the player remains still
            // The "return" keyword here short-circuits all of the remaining code in the Update() function
            // This results in no player movement this frame
            else
            {
                return;
            }
        }
        
        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                xInput += speed;
            }
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                xInput -= speed;
            }
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
            {
                yInput += speed;
            }
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                currentPushSpeed = pushOffVelocity;
                isPushing = true;
            }
        }

        if (currentPushSpeed > 0)
        {
            currentPushSpeed -= pushFriction * Time.deltaTime;
        }

        animator.SetBool("Pushing", isPushing);

        if (isAirborne)
        {
            rb.linearVelocity = new Vector2((xInput * jumpSpeed), yInput - (downhillSpeed * jumpSpeed) - currentPushSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector2(xInput, yInput - downhillSpeed - currentPushSpeed);
        }

        HandleJumpTimer();

        if (!sfx.isPlaying && isPushing)
        {
            sfx.PlayOneShot(whoosh);
        }
    }

    private void HandleJumpTimer()
    {
        if (!isAirborne)
        {
            return;
        }

        jumpTimer -= Time.deltaTime;
        if (jumpTimer <= 0f)
        {
            isAirborne = false;
            jumpTimer = 0f;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAirborne)
        {
        sfx.PlayOneShot(bonk);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ramp"))
        {
            LaunchFromRamp();
        }
    }

    private void LaunchFromRamp()
    {
        if (isAirborne)
        {
            return;
        }

        isAirborne = true;
        jumpTimer = jumpDuration;

        if (!sfx.isPlaying)
        {
            sfx.PlayOneShot(whoosh);
        }
    }
}

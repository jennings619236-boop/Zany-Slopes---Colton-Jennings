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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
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

        rb.linearVelocity = new Vector2(xInput, yInput - downhillSpeed - currentPushSpeed);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class YetiControls : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    // Update is called once per frame
    void Update()
    {
        // Get value of horizontal input
        float xInput = 0;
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
        }

        // Move sprite using horizonal input times deltaTime
        transform.Translate(new Vector2(xInput, 0) * Time.deltaTime);

        // Transition animator animations based on Speed condition and xInput absolute value
        animator.SetFloat("Speed", Mathf.Abs(xInput));

    }
}

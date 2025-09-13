using UnityEngine;

[RequireComponent(typeof(CharacterController2D))]
public class PlayerInput : MonoBehaviour
{
    public Animator animator; // Assign in Inspector

    private CharacterController2D controller;
    private float horizontalMove = 0f;
    private bool jump = false;

    void Awake()
    {
        controller = GetComponent<CharacterController2D>();
    }

    void Update()
    {
        // Get horizontal movement input (A/D or arrow keys)
        horizontalMove = Input.GetAxisRaw("Horizontal");

        // Trigger run animation
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalMove));
        }

        // Check jump key (W or Space)
        if (Input.GetKeyDown(KeyCode.W) || Input.GetButtonDown("Jump"))
        {
            jump = true;
        }
    }

    void FixedUpdate()
    {
        // Call character move function
        controller.Move(horizontalMove, jump);
        jump = false;
    }
}

//set speed as greater than 0.01 to move in animator
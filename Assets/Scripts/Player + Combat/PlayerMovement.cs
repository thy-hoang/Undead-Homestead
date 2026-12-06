/***************************************************************
*file: PlayerMovement.cs
*author: Thy Hoang, Josephine Villar
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the player's movement mechanics, 
including speed, direction, and animation control.
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackDistance = 0.7f;
    [SerializeField] private float moveSpeed = 4f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 lastFacingDirection = Vector2.down;
    private Rigidbody2D rb;
    private Vector2 movementInput;

    private bool movementLocked;

    // function: Awake
    // purpose: Initializes the Rigidbody2D, Animator, and SpriteRenderer components for handling movement and animations.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // function: OnMove
    // purpose: Handles the movement input from the player and updates the movementInput variable.
    public void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    // function: Update
    // purpose: Updates the player's animations based on movement input and adjusts the attack point's position based on the last facing direction.
    private void Update()
    {
        UpdateAnimations();
        
        if (movementLocked)
            return;

        if (movementInput == Vector2.zero)
            return;

        attackPoint.localPosition = lastFacingDirection * attackDistance;
    }

    // function: FixedUpdate
    // purpose: Applies the movement input to the Rigidbody2D's velocity, allowing for smooth player movement.
    private void FixedUpdate()
    {
        if (movementLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movementInput * moveSpeed;
    }

    // function: UpdateAnimations
    // purpose: Updates the animator parameters based on the player's movement input to control walking animations and sprite flipping.
    void UpdateAnimations()
    {
        animator.SetBool("isWalkingUp", false);
        animator.SetBool("isWalkingDown", false);
        animator.SetBool("isWalkingSide", false);

        if (movementInput == Vector2.zero) return;

        if (movementInput.y > 0)
        {
            animator.SetBool("isWalkingUp", true);
        }
        else if (movementInput.y < 0)
        {
            animator.SetBool("isWalkingDown", true);
        }
        else if (movementInput.x != 0)
        {
            animator.SetBool("isWalkingSide", true);
            spriteRenderer.flipX = movementInput.x < 0;
        }
    }

    // function: SetMovementLocked
    // purpose: Locks or unlocks the player's movement, stopping any current movement when locked.
    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;

        if (locked && rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}
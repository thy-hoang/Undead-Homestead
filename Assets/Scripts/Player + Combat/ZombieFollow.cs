/***************************************************************
*file: ZombieFollow.cs
*author: Thy Hoang, Josephine Villar
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the zombie's follow mechanics, 
including movement and targeting.
****************************************************************/
using UnityEngine;

public class ZombieFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float stoppingDistance = 1f;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public bool IsKnockedBack { get; set; }

    // function: Start
    // purpose: Initializes the zombie's components and finds the player target if not already assigned.
    private void Start()
    {
        FindPlayer();
    }

    // function: Awake
    // purpose: Initializes the Rigidbody2D, Animator, and SpriteRenderer components for handling movement and animations.
    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;

            Debug.Log(
                gameObject.name +
                " is following " +
                player.name
            );
        }
        else
        {
            Debug.LogError(
                "No active object tagged Player was found."
            );
        }
    }

    // function: Awake
    // purpose: Initializes the Rigidbody2D, Animator, and SpriteRenderer components for handling movement and animations.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (target == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogError(
                    "ZombieFollow could not find the Player."
                );
            }
        }

        if (rb == null)
        {
            Debug.LogError(
                "ZombieFollow requires a Rigidbody2D on " +
                gameObject.name
            );
        }
    }

    // function: Update
    // purpose: Updates the zombie's animations based on the direction towards the target.
    private void Update()
    {
        
        if (target == null) return;
        Vector2 direction = (target.position - transform.position).normalized;

        UpdateAnimations(direction);
    }

    // function: FixedUpdate
    // purpose: Moves the zombie towards the target if it is not within the stopping distance and not knocked back.
    private void FixedUpdate()
    {
        if (target == null || IsKnockedBack)
            return;

        Vector2 currentPosition = rb.position;
        Vector2 targetPosition = target.position;

        float distance =
            Vector2.Distance(
                currentPosition,
                targetPosition
            );

        if (distance <= stoppingDistance)
            return;

        Vector2 newPosition = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        // Debug.Log(
        //     gameObject.name +
        //     " current: " + currentPosition +
        //     " target: " + targetPosition +
        //     " new: " + newPosition
        // );

        rb.position = newPosition;
    }

    // function: SetTarget
    // purpose: Allows external scripts to set a new target for the zombie to follow.
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    // function: UpdateAnimations
    // purpose: Updates the zombie's animator parameters based on the direction towards the target to control walking animations and sprite flipping.
    void UpdateAnimations(Vector2 direction)
    {
        // Reset all
        animator.SetBool("isWalkingUp", false);
        animator.SetBool("isWalkingDown", false);
        animator.SetBool("isWalkingSide", false);

        if (direction == Vector2.zero) return;

        // Use whichever axis is dominant
        if (Mathf.Abs(direction.y) >= Mathf.Abs(direction.x))
        {
            if (direction.y > 0)
                animator.SetBool("isWalkingUp", true);
            else
                animator.SetBool("isWalkingDown", true);
        }
        else
        {
            animator.SetBool("isWalkingSide", true);
            spriteRenderer.flipX = direction.x < 0;
        }
    }
}
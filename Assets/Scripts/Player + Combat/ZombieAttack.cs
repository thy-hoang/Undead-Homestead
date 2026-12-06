/***************************************************************
*file: ZombieAttack.cs
*author: Thy Hoang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the zombie's attack mechanics, 
including damage calculation, attack speed, and interaction with the player.
****************************************************************/
using UnityEngine;

public class ZombieAttack : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;

    private float nextAttackTime;

    // function: Update
    // purpose: Checks if the player is within attack range and applies damage if the cooldown has passed.
    private void Update()
    {
        if (target == null ||
            !target.gameObject.activeInHierarchy)
        {
            FindPlayer();

            if (target == null)
                return;
        }

        if (Time.time < nextAttackTime)
            return;

        float distanceToPlayer =
            Vector2.Distance(
                transform.position,
                target.position
            );

        if (distanceToPlayer > attackRange)
            return;

        PlayerHealth playerHealth =
            target.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth =
                target.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                target.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogError(
                "PlayerHealth was not found on " +
                target.name
            );
            return;
        }

        if (playerHealth.IsDead)
            return;

        playerHealth.TakeDamage(attackDamage);

        nextAttackTime =
            Time.time + attackCooldown;

        Debug.Log(
            name +
            " attacked the player for " +
            attackDamage +
            " damage."
        );
    }

    // function: FindPlayer
    // purpose: Searches for the player in the scene and assigns it to the target variable.
    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
        }
    }
}
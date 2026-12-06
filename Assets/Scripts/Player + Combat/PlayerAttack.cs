/***************************************************************
*file: PlayerAttack.cs
*author: Thy Hoang, Josephine Villar
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the player's attack mechanics, 
including damage calculation, attack speed, and interaction with enemies
and harvestable objects.
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Base Player Stats")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackSpeed = 2.5f;
    [SerializeField] private float attackRadius = 1.5f;

    [Header("References")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask harvestableLayer;
    [SerializeField] private HotbarManager hotbarManager;
    
    private Animator animator;
    private float nextAttackTime;

    // function: Awake
    // purpose: Initializes the animator component for handling attack animations.
    public void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // function: SetWeaponAnimations
    // purpose: Sets the attack animations based on the weapon type.
    private void SetWeaponAnimations(WeaponItem weapon)
    {
        switch(weapon.weaponType)
        {
            case WeaponType.Axe: animator.SetTrigger("usingAxe"); break;
            case WeaponType.Sword: animator.SetTrigger("usingSword"); break;
            case WeaponType.Scythe: animator.SetTrigger("usingScythe"); break;
            case WeaponType.Pickaxe: animator.SetTrigger("usingPickaxe"); break;
        }
    }

    // function: OnAttack
    // purpose: Handles the attack input from the player.
    public void OnAttack(InputValue value)
    {
        if (!value.isPressed || Time.time < nextAttackTime)
            return;

        Attack();

        float finalAttackSpeed = GetFinalAttackSpeed();
        nextAttackTime = Time.time + (1f / finalAttackSpeed);
    }

    // function: Attack
    // purpose: Performs the attack action, calculating damage and interacting
    // with enemies and harvestable objects within the attack radius.
    private void Attack()
    {
        HotbarItem selectedItem = hotbarManager.getSelectedItem();

        if (selectedItem is not WeaponItem weapon)
        {
            Debug.Log("Select a weapon before attacking.");
            return;
        }

        SetWeaponAnimations(weapon);

        int finalDamage =
            attackDamage + Mathf.RoundToInt(weapon.damage);

        float finalRadius =
            attackRadius + weapon.range;

        float finalAttackSpeed =
            attackSpeed + weapon.attackSpeed;

        float finalCooldown =
            1f / Mathf.Max(finalAttackSpeed, 0.01f);

        Debug.Log(
            $"Attacking with {weapon.itemName}. " +
            $"Damage: {finalDamage}, " +
            $"Range: {finalRadius}, " +
            $"Attack Speed: {finalAttackSpeed}"
        );

        if (weapon.canChopTrees)
        {
            Collider2D[] treesHit =
                Physics2D.OverlapCircleAll(
                    attackPoint.position,
                    finalRadius,
                    harvestableLayer
                );

            foreach (Collider2D treeCollider in treesHit)
            {
                TreeResource tree =
                    treeCollider.GetComponentInParent<TreeResource>();

                if (tree != null)
                {
                    tree.HitWithAxe();
                }
            }
        }

        if (weapon.canMineRocks)
        {
            Collider2D[] rocksHit =
                Physics2D.OverlapCircleAll(
                    attackPoint.position,
                    finalRadius,
                    harvestableLayer
                );

            foreach (Collider2D rockCollider in rocksHit)
            {
                RockResource rock =
                    rockCollider.GetComponentInParent<RockResource>();

                if (rock != null)
                {
                    rock.HitWithPickaxe();
                }
            }
        }

        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(
            attackPoint.position,
            finalRadius,
            enemyLayer
        );

        foreach (Collider2D enemy in enemiesHit)
        {
            ZombieHealth health = enemy.GetComponentInParent<ZombieHealth>();

            if (health != null)
            {
                health.TakeDamage(finalDamage, transform.position);
            }
        }

        nextAttackTime = Time.time + finalCooldown;
    }

    // function: GetFinalAttackSpeed
    // purpose: Calculates the final attack speed based on the player's base
    private float GetFinalAttackSpeed()
    {
        float finalSpeed = attackSpeed;

        if (hotbarManager != null)
        {
            HotbarItem selectedItem = hotbarManager.getSelectedItem();

            if (selectedItem is WeaponItem weapon)
            {
                finalSpeed += weapon.attackSpeed;
            }
        }

        return Mathf.Max(finalSpeed, 0.01f);
    }

    // function: OnDrawGizmosSelected
    // purpose: Draws a visual representation of the attack radius in the editor
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRadius
        );
    }
}
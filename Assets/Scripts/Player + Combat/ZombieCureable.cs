/***************************************************************
*file: ZombieCureable.cs
*author: Thy Hoang, Josephine Villar
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the zombie's cure mechanics, 
including curing logic.
****************************************************************/
using UnityEngine;

public class ZombieCureable : MonoBehaviour
{
    public bool IsCured { get; private set; }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color curedColor = Color.green;
    [SerializeField] private Animator animator;
    [SerializeField] private RuntimeAnimatorController curedAnimatorController;


    private GameObject zombieRoot;

    // function: Awake
    // purpose: Initializes the zombieRoot and ensures the SpriteRenderer is assigned for visual feedback when
    private void Awake()
    {
        zombieRoot = transform.root.gameObject;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

    }

    // function: CureAndReturn
    // purpose: Cures the zombie and initiates its return home, changing its color to indicate it has been cured.
    public bool CureAndReturn(string sceneName)
    {
        if (IsCured)
            return false;

        IsCured = true;

        if (spriteRenderer != null)
            spriteRenderer.color = curedColor;

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null && curedAnimatorController != null)
            anim.runtimeAnimatorController = curedAnimatorController;


        if (animator != null && curedAnimatorController != null)
            animator.runtimeAnimatorController = curedAnimatorController;


        CuredZombieReturnHome returnHome =
            zombieRoot.GetComponent<CuredZombieReturnHome>();

        if (returnHome == null)
        {
            Debug.LogError(
                "CuredZombieReturnHome is missing from " +
                zombieRoot.name
            );

            return false;
        }

        returnHome.beginReturnHome();

        Debug.Log(
            zombieRoot.name +
            " was cured and is returning home."
        );

        return true;
    }
}
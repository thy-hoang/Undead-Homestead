/***************************************************************
*file: CraftingMenuToggle.cs
*author: C. Huang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls the crafting menu near a crafting
*table. It displays the interaction prompt, opens and closes the
*crafting menu when the player presses E, and tracks how many
*crafting tables are currently near the player.
*
****************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(GUIOpener))]
public class CraftingMenuToggle : MonoBehaviour
{
    [Tooltip("The 'Press E to craft' prompt. Keep it a child of the table or a separate object that is active in the scene.")]
    [SerializeField] private GameObject interactionPrompt;

    // Stores the number of crafting tables currently in range of the player.
    private static int tablesInRange;

    //property: PlayerIsNearTable
    //purpose: this property returns true when the player is near at least one crafting table
    public static bool PlayerIsNearTable =>
        tablesInRange > 0;

    private GUIOpener guiOpener;
    private bool playerInRange;

    //function: Awake
    //purpose: this function gets the GUIOpener component attached to the crafting table
    private void Awake()
    {
        guiOpener =
            GetComponent<GUIOpener>();
    }

    //function: Start
    //purpose: this function hides the crafting interaction prompt when the game begins
    private void Start()
    {
        SetPrompt(false);
    }

    //function: Update
    //purpose: this function displays the interaction prompt and toggles the crafting menu
    //when the player presses the E key near the crafting table
    private void Update()
    {
        if (!playerInRange)
        {
            return;
        }

        // Hide the prompt while the crafting menu is open.
        SetPrompt(!guiOpener.IsOpen);

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            guiOpener.Toggle();
        }
    }

    //function: OnTriggerEnter2D
    //purpose: this function detects when the player enters the crafting table's interaction area
    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (!other.CompareTag("Player") ||
            playerInRange)
        {
            return;
        }

        playerInRange = true;
        tablesInRange++;
    }

    //function: OnTriggerExit2D
    //purpose: this function detects when the player leaves the crafting table's interaction area,
    //hides the prompt, and closes the crafting menu
    private void OnTriggerExit2D(
        Collider2D other)
    {
        if (!other.CompareTag("Player") ||
            !playerInRange)
        {
            return;
        }

        LeaveRange();

        // Close the menu when the player walks away.
        guiOpener.Close();
    }

    //function: OnDisable
    //purpose: this function removes the table from the number of active interaction areas
    //when the crafting table is disabled
    private void OnDisable()
    {
        if (playerInRange)
        {
            LeaveRange();
        }
    }

    //function: LeaveRange
    //purpose: this function marks the player as outside the interaction area,
    //decreases the table count, and hides the interaction prompt
    private void LeaveRange()
    {
        playerInRange = false;
        tablesInRange =
            Mathf.Max(
                0,
                tablesInRange - 1
            );

        SetPrompt(false);
    }

    //function: SetPrompt
    //purpose: this function shows or hides the crafting interaction prompt
    private void SetPrompt(bool show)
    {
        if (interactionPrompt != null &&
            interactionPrompt.activeSelf != show)
        {
            interactionPrompt.SetActive(show);
        }
    }
}
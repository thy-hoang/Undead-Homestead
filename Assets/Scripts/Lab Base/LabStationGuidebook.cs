/***************************************************************
*file: LabStationGuidebook.cs
*author: Carina Huang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: Handles the player's interaction with the lab station guidebook, 
allowing them to view tutorials.
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LabStationGuidebook : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionPrompt;

    private bool playerInRange;
    private bool openedAtDesk;

    //function: Start
    //purpose: this function hides the interaction prompt at the beginning
    private void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
            interactionPrompt.text = "Press E to view tutorial";
        }
    }

    //function: Update
    //purpose: this function opens or closes the guidebook when the player presses E at the desk
    private void Update()
    {
        GuidebookManager guidebook = GuidebookManager.Instance;

        if (guidebook == null)
        {
            return;
        }

        if (playerInRange &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            guidebook.Toggle();
            openedAtDesk = guidebook.IsOpen;
        }

        // Prompt shows only at the desk while the guidebook is closed
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(playerInRange && !guidebook.IsOpen);
        }
    }

    //function: OnTriggerEnter2D
    //purpose: this function marks the player as in range of the desk
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    //function: OnTriggerExit2D
    //purpose: this function hides the prompt and closes the guidebook if it was opened at the desk
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInRange = false;

        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }

        if (openedAtDesk && GuidebookManager.Instance != null)
        {
            GuidebookManager.Instance.Close();
            openedAtDesk = false;
        }
    }
}
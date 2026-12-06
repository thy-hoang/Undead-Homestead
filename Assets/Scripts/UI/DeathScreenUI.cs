/***************************************************************
*file: DeathScreenUI.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls the death screen UI by hiding the
*death panel when the game begins and displaying it when the player
*dies.
*
****************************************************************/
using UnityEngine;

public class DeathScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel;

    //function: Awake
    //purpose: this function hides the death panel when the game begins
    private void Awake()
    {
        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    //function: ShowDeathScreen
    //purpose: this function displays the death panel and logs a message
    //to confirm that the death screen is visible
    public void ShowDeathScreen()
    {
        if (deathPanel != null)
            deathPanel.SetActive(true);

        Debug.Log("Death screen displayed.");
    }
}
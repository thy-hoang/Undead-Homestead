/***************************************************************
*file: PopupToggle.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program toggles the visibility of a popup panel
*when the player presses the assigned keyboard key.
*
****************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

public class PopupToggle : MonoBehaviour
{
    public GameObject popupPanel;
    public Key toggleKey = Key.Tab;

    //function: Update
    //purpose: this function checks whether the assigned toggle key was pressed
    //and switches the popup panel between its visible and hidden states
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
        {
            popupPanel.SetActive(!popupPanel.activeSelf);
        }
    }
}

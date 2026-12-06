/***************************************************************
*file: GUIOpener.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script manages the opening and closing of GUI elements 
in the game. It allows for toggling the visibility of a specified GUI 
prefab, ensuring that it does not open while the player is in edit mode.
****************************************************************/
using UnityEngine;

public class GUIOpener : MonoBehaviour
{
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private GameObject guiPrefab;

    private GameObject instantiatedGUI;

    public bool IsOpen => instantiatedGUI != null && instantiatedGUI.activeSelf;

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        if (editMode == null)
        {
            editMode = FindAnyObjectByType<BaseEditMode>();
        }

        if (guiPrefab != null)
        {
            instantiatedGUI = Instantiate(guiPrefab);
            instantiatedGUI.SetActive(false);
        }
    }

    //function: Open
    //purpose: This function opens the GUI if it is not already open and the player is not in edit mode
    public void Open()
    {
        if (instantiatedGUI == null || (editMode != null && editMode.IsEditing))
        {
            return;
        }

        instantiatedGUI.SetActive(true);
    }

    //function: Close
    //purpose: This function closes the GUI if it is currently open
    public void Close()
    {
        if (instantiatedGUI != null)
        {
            instantiatedGUI.SetActive(false);
        }
    }

    //function: Toggle
    //purpose: This function toggles the GUI open or closed based on its current state
    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }
}
/***************************************************************
*file: PlaceableInventoryUI.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls the visibility of the placeable
*inventory panel. The panel is shown when base edit mode is active
*and hidden when base edit mode is inactive.
*
****************************************************************/

using UnityEngine;

public class PlaceableInventoryUI : MonoBehaviour
{
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private GameObject inventoryPanel;

    //function: Awake
    //purpose: this function hides the inventory panel when the game begins
    private void Awake()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    //function: OnEnable
    //purpose: this function subscribes to the edit mode changed event when the object is enabled
    private void OnEnable()
    {
        if (editMode != null)
        {
            editMode.EditModeChanged += OnEditModeChanged;
        }
    }

    //function: OnDisable
    //purpose: this function unsubscribes from the edit mode changed event when the object is disabled
    private void OnDisable()
    {
        if (editMode != null)
        {
            editMode.EditModeChanged -= OnEditModeChanged;
        }
    }

    //function: Start
    //purpose: this function updates the inventory panel based on the current edit mode state
    private void Start()
    {
        if (editMode != null)
        {
            OnEditModeChanged(editMode.IsEditing);
        }
    }

    //function: OnEditModeChanged
    //purpose: this function shows the inventory panel while editing and hides it when editing ends
    private void OnEditModeChanged(bool editing)
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(editing);
        }
    }
}
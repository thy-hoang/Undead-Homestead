/***************************************************************
*file: PlaceableItemButton.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls a UI button for a placeable item.
*It displays the current quantity, enables or disables the button
*based on inventory availability, and places the selected item
*when the button is clicked.
*
****************************************************************/

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlaceableItemButton : MonoBehaviour
{
    [SerializeField] private PlaceableItem placeableItem;
    [SerializeField] private PlaceablePlacementController placementController;
    [SerializeField] private PlaceableInventoryManager inventoryManager;
    [SerializeField] private TMP_Text quantityText;

    private Button button;

    //function: Awake
    //purpose: this function finds the button component and connects the button click event
    private void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(PlaceSelectedItem);
        }
    }

    //function: Start
    //purpose: this function finds the inventory manager, subscribes to inventory changes, and updates the display
    private void Start()
    {
        if (inventoryManager == null)
        {
            inventoryManager =
                FindAnyObjectByType<PlaceableInventoryManager>();
        }

        if (inventoryManager != null)
        {
            inventoryManager.InventoryChanged += RefreshDisplay;
        }

        RefreshDisplay();
    }

    //function: OnDestroy
    //purpose: this function unsubscribes from the inventory change event when the object is destroyed
    private void OnDestroy()
    {
        if (inventoryManager != null)
        {
            inventoryManager.InventoryChanged -= RefreshDisplay;
        }
    }

    //function: PlaceSelectedItem
    //purpose: this function sends the selected placeable item to the placement controller
    private void PlaceSelectedItem()
    {
        if (placementController != null &&
            placeableItem != null)
        {
            placementController.PlaceItem(placeableItem);
        }
    }

    //function: RefreshDisplay
    //purpose: this function updates the displayed item quantity and button interactability
    private void RefreshDisplay()
    {
        if (inventoryManager == null ||
            placeableItem == null)
        {
            return;
        }

        int quantity =
            inventoryManager.GetQuantity(placeableItem);

        if (quantityText != null)
        {
            quantityText.text = quantity.ToString();
        }

        if (button != null)
        {
            button.interactable = quantity > 0;
        }
    }
}
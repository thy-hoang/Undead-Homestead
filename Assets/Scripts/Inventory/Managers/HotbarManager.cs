/***************************************************************
*file: HotbarManager.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Manages the hotbar and its items.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class HotbarManager : MonoBehaviour
{
    public List<GameObject> childList = new List<GameObject>();

    public List<HotbarItem> hotbarItems = new List<HotbarItem>();

    [SerializeField] private Sprite selectedSlotBackground;
    [SerializeField] private Sprite unselectedSlotBackground;

    public int selectedSlotIndex = 0;

    public TMPro.TextMeshProUGUI slotText;

    // function: Start
    // purpose: Initializes the hotbar by populating the childList with the child GameObjects of this GameObject, ensuring that the hotbarItems list has the same number of entries as there are slots in the hotbar, and updating the UI to reflect the current state of the hotbar.
    private void Start()
    {
        childList.Clear();

        foreach (Transform child in transform)
        {
            childList.Add(child.gameObject);
        }

        // Remove extra hotbar entries if there are too many
        while (hotbarItems.Count > childList.Count)
        {
            hotbarItems.RemoveAt(hotbarItems.Count - 1);
        }

        // Add empty entries until there is one for every slot
        while (hotbarItems.Count < childList.Count)
        {
            hotbarItems.Add(null);
        }

        // Display items already assigned in the Inspector
        for (int i = 0; i < hotbarItems.Count; i++)
        {
            updateSlotUI(i);
        }

        selectSlot(selectedSlotIndex);
    }

    // function: setHotbarItem
    // purpose: Sets the item in the specified hotbar slot and updates the UI to reflect the change.
    void setHotbarItem(int slotIndex, HotbarItem item)
    {
        if (slotIndex < 0 || slotIndex >= childList.Count)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}");
            return;
        }

        hotbarItems[slotIndex] = item;

        Debug.Log($"HotbarManager: Set item in slot {slotIndex} to {item?.itemName ?? "None"}");

        updateSlotUI(slotIndex);
    }

    // function: removeHotbarItem
    // purpose: Removes the item from the specified hotbar slot and updates the UI to reflect the change.
    void removeHotbarItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= childList.Count)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}");
            return;
        }

        hotbarItems[slotIndex] = null;

        Debug.Log($"HotbarManager: Removed item from slot {slotIndex}");

        updateSlotUI(slotIndex);
    }

    // function: getHotbarItem
    // purpose: Retrieves the item in the specified hotbar slot.
    HotbarItem getHotbarItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= hotbarItems.Count)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}");
            return null;
        }

        var item = hotbarItems[slotIndex];
        return item;
    }

    // function: updateSlotUI
    // purpose: Updates the UI for the specified hotbar slot to reflect the current item in that slot.
    void updateSlotUI(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= childList.Count)
            return;

        var item = hotbarItems[slotIndex];

        var slotUI = childList[slotIndex]
            .transform
            .GetChild(0)
            .GetComponent<UnityEngine.UI.RawImage>();

        if (slotUI == null)
        {
            Debug.LogError("ItemRenderer needs a Raw Image component.");
            return;
        }

        if (item == null || item.icon == null)
        {
            slotUI.texture = null;
            slotUI.color = new Color(1, 1, 1, 0);
        }
        else
        {
            slotUI.texture = item.icon.texture;
            slotUI.color = Color.white;
        }
    }

    // function: Update
    // purpose: Checks for number key presses to select hotbar slots and updates the selected slot accordingly.
    void Update()
    {
        if (Keyboard.current == null) return;

        for (Key k = Key.Digit1; k <= Key.Digit9; k++)
        {
            if (Keyboard.current[k].wasPressedThisFrame)
            {
                int slotIndex = k - Key.Digit1;
                selectSlot(slotIndex);
                return;
            }
        }

        if (Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            selectSlot(9);
        }
    }

    // function: selectSlot
    // purpose: Selects the specified hotbar slot and updates the UI to reflect the selection.
    void selectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= childList.Count)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}");
            return;
        }

        selectedSlotIndex = slotIndex;

        var item = hotbarItems[slotIndex];
        slotText.text = item?.itemName ?? "";

        //update ui for all slots
        for (int i = 0; i < childList.Count; i++)
        {
            var slotUI = childList[i].transform.GetComponent<UnityEngine.UI.RawImage>();
            if (i == selectedSlotIndex)
            {
                slotUI.texture = selectedSlotBackground.texture;

            }
            else
            {   
                slotUI.texture = unselectedSlotBackground.texture;
            }

        }

    }

    // function: addItemInNextAvailableSlot
    // purpose: Adds the specified item to the next available hotbar slot, if one exists.
    public void addItemInNextAvailableSlot(HotbarItem item)
    {
        for (int i = 0; i < hotbarItems.Count; i++)
        {
            if (hotbarItems[i] == null)
            {
                setHotbarItem(i, item);
                return;
            }
        }

        Debug.LogWarning("HotbarManager: No available slot to add the item.");
    }

    // function: getSelectedItem
    // purpose: Retrieves the item in the currently selected hotbar slot.
    public HotbarItem getSelectedItem() 
    {
        return getHotbarItem(selectedSlotIndex);
    }

    // function: consumeSelectedItem
    // purpose: Consumes (removes) the item in the currently selected hotbar slot
    public bool consumeSelectedItem()
    {
        if (getHotbarItem(selectedSlotIndex) == null)
            return false;

        removeHotbarItem(selectedSlotIndex);
        return true;
    }

    // function: clearHotbar
    // purpose: Clears all items from the hotbar and updates the UI to reflect the change.
    public void clearHotbar()
    {
        for (int i = 0; i < hotbarItems.Count; i++)
        {
            hotbarItems[i] = null;

            if (i < childList.Count)
                updateSlotUI(i);
        }

        if (slotText != null)
            slotText.text = "";

        Debug.Log("Player hotbar cleared after death.");
    }
}
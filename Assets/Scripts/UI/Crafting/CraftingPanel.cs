/***************************************************************
*file: CraftingPanel.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program creates and manages the crafting panel UI.
*It loads craftable items, creates a blueprint button for each
*item, displays the item information and icon, and closes the
*crafting panel when the player presses E, Escape, or the close button.
*
****************************************************************/

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CraftingPanel : MonoBehaviour
{
    public List<CraftableItem> craftableItems =
        new List<CraftableItem>();

    [SerializeField] private GameObject buttonPrefab;

    // Stores the parent object for the generated crafting buttons.
    [SerializeField] private GameObject buttonParent;

    //function: Start
    //purpose: this function loads all craftable items, creates their blueprint buttons,
    //displays their names, descriptions, icons, and recipes, and connects the close button
    private void Start()
    {
        CraftableItem[] loadedItems =
            Resources.LoadAll<CraftableItem>("");

        craftableItems.AddRange(loadedItems);

        Debug.Log(
            $"CraftingPanel: Loaded {craftableItems.Count} craftable items."
        );

        // Create a blueprint button for each craftable item.
        foreach (CraftableItem item in craftableItems)
        {
            if (item is PlaceableItem placeableItem &&
                !placeableItem.canCraft)
            {
                continue;
            }

            GameObject buttonInstance =
                Instantiate(
                    buttonPrefab,
                    buttonParent.transform
                );

            buttonInstance.name =
                item.itemName + "Button";

            // Set the button's text to the item's name.
            TMPro.TextMeshProUGUI buttonText =
                buttonInstance.transform
                    .Find(
                        "CraftableSection/CraftableInfo/Name"
                    )
                    ?.GetComponent<TMPro.TextMeshProUGUI>();

            if (buttonText != null)
            {
                buttonText.text =
                    item.itemName;
            }
            else
            {
                Debug.LogError(
                    $"CraftingPanel: No Text component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Set the button's stats text.
            TMPro.TextMeshProUGUI buttonStatsText =
                buttonInstance.transform
                    .Find(
                        "CraftableSection/CraftableInfo/Stats"
                    )
                    ?.GetComponent<TMPro.TextMeshProUGUI>();

            if (buttonStatsText != null)
            {
                if (item is WeaponItem weaponItem)
                {
                    buttonStatsText.text =
                        weaponItem.damage.ToString() +
                        " DMG " +
                        weaponItem.attackSpeed.ToString() +
                        " ATK SPD " +
                        weaponItem.range.ToString() +
                        " RNG";
                }
                else
                {
                    buttonStatsText.text =
                        item.description;
                }
            }
            else
            {
                Debug.LogError(
                    $"CraftingPanel: No Stats component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Set the button's image to the item's icon.
            UnityEngine.UI.RawImage buttonImage =
                buttonInstance.transform
                    .Find(
                        "CraftableSection/CraftableIcon"
                    )
                    ?.GetComponent<UnityEngine.UI.RawImage>();

            if (buttonImage != null)
            {
                if (item.icon != null)
                {
                    buttonImage.texture =
                        item.icon.texture;
                }
                else
                {
                    Debug.LogError(
                        $"CraftingPanel: Item {item.itemName} " +
                        "has no icon assigned."
                    );
                }
            }
            else
            {
                Debug.LogError(
                    $"CraftingPanel: No Image component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Assign the craftable item to the blueprint button.
            BlueprintButton blueprintButton =
                buttonInstance.GetComponent<BlueprintButton>();

            if (blueprintButton != null)
            {
                blueprintButton.craftableItem =
                    item;
            }
            else
            {
                Debug.LogError(
                    $"CraftingPanel: No BlueprintButton component found in " +
                    $"{buttonInstance.name}"
                );
            }
        }

        // Connect the close button to the close method.
        Button closeButton =
            transform.Find("CloseButton")
                ?.GetComponent<Button>();

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(
                onCloseButtonClick
            );
        }
        else
        {
            Debug.LogError(
                $"CraftingPanel: No CloseButton component found in " +
                $"{gameObject.name}"
            );
        }
    }

    //function: Update
    //purpose: this function checks whether the player pressed E or Escape
    //and closes the crafting panel when either key is pressed
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            close();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            close();
        }
    }

    //function: onCloseButtonClick
    //purpose: this function closes the crafting panel when the UI close button is clicked
    private void onCloseButtonClick()
    {
        close();
    }

    //function: close
    //purpose: this function hides the parent object containing the crafting panel
    private void close()
    {
        if (transform.parent != null)
        {
            transform.parent.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError(
                $"CraftingPanel: No parent found for " +
                $"{gameObject.name}"
            );
        }
    }
}
/***************************************************************
*file: CookingPanel.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program creates and manages the cooking panel UI.
*It loads consumable items, creates a recipe button for each item,
*displays the item's name, health value, and icon, and closes the
*cooking panel when the player presses E, Escape, or the close button.
*
****************************************************************/

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CookingPanel : MonoBehaviour
{
    public List<ConsumableItem> consumableItems =
        new List<ConsumableItem>();

    [SerializeField] private GameObject buttonPrefab;

    // Stores the parent object for the generated cooking buttons.
    [SerializeField] private GameObject buttonParent;

    //function: Start
    //purpose: this function loads all consumable items, creates their recipe buttons,
    //displays their names, health values, icons, and recipes, and connects the close button
    private void Start()
    {
        ConsumableItem[] loadedItems =
            Resources.LoadAll<ConsumableItem>("");

        consumableItems.AddRange(loadedItems);

        Debug.Log(
            $"CookingPanel: Loaded " +
            $"{consumableItems.Count} consumable items."
        );

        // Create a recipe button for each consumable item.
        foreach (ConsumableItem item in consumableItems)
        {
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
                        "FoodSection/FoodInfo/Name"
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
                    $"CookingPanel: No Text component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Set the button's stats text to the item's health restored value.
            TMPro.TextMeshProUGUI buttonStatsText =
                buttonInstance.transform
                    .Find(
                        "FoodSection/FoodInfo/Stats"
                    )
                    ?.GetComponent<TMPro.TextMeshProUGUI>();

            if (buttonStatsText != null)
            {
                buttonStatsText.text =
                    item.healthRestored.ToString() +
                    " HP";
            }
            else
            {
                Debug.LogError(
                    $"CookingPanel: No Stats component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Set the button's image to the item's icon.
            UnityEngine.UI.RawImage buttonImage =
                buttonInstance.transform
                    .Find(
                        "FoodSection/FoodIcon"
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
                        $"CookingPanel: Item {item.itemName} " +
                        "has no icon assigned."
                    );
                }
            }
            else
            {
                Debug.LogError(
                    $"CookingPanel: No Image component found in " +
                    $"{buttonInstance.name}"
                );
            }

            // Assign the consumable item to the recipe button.
            RecipeButton recipeButton =
                buttonInstance.GetComponent<RecipeButton>();

            if (recipeButton != null)
            {
                recipeButton.consumableItem =
                    item;
            }
            else
            {
                Debug.LogError(
                    $"CookingPanel: No RecipeButton component found in " +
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
                $"CookingPanel: No CloseButton component found in " +
                $"{gameObject.name}"
            );
        }
    }

    //function: Update
    //purpose: this function checks whether the player pressed E or Escape
    //and closes the cooking panel when either key is pressed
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
    //purpose: this function closes the cooking panel when the UI close button is clicked
    private void onCloseButtonClick()
    {
        close();
    }

    //function: close
    //purpose: this function hides the parent object containing the cooking panel
    private void close()
    {
        if (transform.parent != null)
        {
            transform.parent.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError(
                $"CookingPanel: No parent found for " +
                $"{gameObject.name}"
            );
        }
    }
}
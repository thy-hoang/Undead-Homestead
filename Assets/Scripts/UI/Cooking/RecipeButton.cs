/***************************************************************
*file: RecipeButton.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*
*purpose: This program controls a cooking recipe button. It
*displays the required ingredients, checks whether the player has
*enough resources, removes the ingredients, and adds the cooked
*item to the player's hotbar.
*
****************************************************************/

using UnityEngine;
using UnityEngine.UI;

public class RecipeButton : MonoBehaviour
{
    public ConsumableItem consumableItem;

    [SerializeField] private GameObject ingredientPrefab;

    private Button myButton;
    private ResourceItemManager resourceItemManager;
    private HotbarManager hotbarManager;

    //function: Start
    //purpose: this function finds the required managers, creates the ingredient UI elements,
    //displays the ingredient icons and quantities, and connects the recipe button click event
    private void Start()
    {
        Transform ingredientsContainerTransform =
            transform.Find(
                "IngredientsSection/IngredientsContainer"
            );

        resourceItemManager =
            FindAnyObjectByType<ResourceItemManager>();

        hotbarManager =
            FindAnyObjectByType<HotbarManager>();

        foreach (RecipeIngredient ingredient in consumableItem.recipe)
        {
            // Create a UI element for each required ingredient.
            GameObject ingredientInstance =
                Instantiate(
                    ingredientPrefab,
                    ingredientsContainerTransform
                );

            // Display the resource icon for the required ingredient.
            ResourceItem resourceItem =
                resourceItemManager.GetResourceItemByName(
                    ingredient.item.itemName
                );

            if (resourceItem != null)
            {
                UnityEngine.UI.RawImage ingredientIcon =
                    ingredientInstance.transform
                        .Find("IngredientIcon")
                        ?.GetComponent<UnityEngine.UI.RawImage>();

                if (ingredientIcon != null)
                {
                    ingredientIcon.texture =
                        resourceItem.icon.texture;
                }
                else
                {
                    Debug.LogError(
                        $"RecipeButton: No RawImage component found in " +
                        $"{ingredientInstance.name}"
                    );
                }
            }
            else
            {
                Debug.LogError(
                    $"RecipeButton: No ResourceItem found with name " +
                    $"{ingredient.item.itemName}"
                );
            }

            // Display the required ingredient quantity.
            TMPro.TextMeshProUGUI ingredientAmount =
                ingredientInstance.transform
                    .Find("IngredientAmount")
                    ?.GetComponent<TMPro.TextMeshProUGUI>();

            if (ingredientAmount != null)
            {
                ingredientAmount.text =
                    ingredient.quantity.ToString();
            }
            else
            {
                Debug.LogError(
                    $"RecipeButton: No Text component found in " +
                    $"{ingredientInstance.name}"
                );
            }

            // Hide the plus sign after the last ingredient in the recipe.
            if (ingredient ==
                consumableItem.recipe[
                    consumableItem.recipe.Count - 1
                ])
            {
                Transform plusTextTransform =
                    ingredientInstance.transform.Find("Plus");

                if (plusTextTransform != null)
                {
                    plusTextTransform.gameObject.SetActive(false);
                }
                else
                {
                    Debug.LogError(
                        $"RecipeButton: No PlusText object found in " +
                        $"{ingredientInstance.name}"
                    );
                }
            }
        }

        myButton =
            GetComponent<Button>();

        if (myButton != null)
        {
            myButton.onClick.AddListener(
                OnButtonClick
            );
        }
        else
        {
            Debug.LogError(
                $"RecipeButton: No Button component found in " +
                $"{gameObject.name}"
            );
        }
    }

    //function: Update
    //purpose: this function runs once per frame and is reserved for future recipe button updates
    private void Update()
    {
    }

    //function: OnButtonClick
    //purpose: this function checks the player's resources, removes the required ingredients,
    //and adds the cooked item to the player's hotbar
    public void OnButtonClick()
    {
        bool hasAllIngredients = true;

        // Check whether the player has every required ingredient.
        foreach (RecipeIngredient ingredient in consumableItem.recipe)
        {
            if (resourceItemManager
                    .GetResourceItemByName(
                        ingredient.item.itemName
                    )
                    .quantity < ingredient.quantity)
            {
                hasAllIngredients = false;
                break;
            }
        }

        // Remove the required ingredients when the player has enough resources.
        if (hasAllIngredients)
        {
            foreach (RecipeIngredient ingredient in consumableItem.recipe)
            {
                ResourceItem resourceItem =
                    resourceItemManager.GetResourceItemByName(
                        ingredient.item.itemName
                    );

                if (resourceItem != null)
                {
                    resourceItem.quantity -=
                        ingredient.quantity;
                }
                else
                {
                    Debug.LogError(
                        $"RecipeButton: No ResourceItem found with name " +
                        $"{ingredient.item.itemName}"
                    );
                }
            }

            resourceItemManager.doUpdateDisplay = true;

            // Add the cooked item to the player's hotbar.
            hotbarManager.addItemInNextAvailableSlot(
                consumableItem
            );
        }
        else
        {
            Debug.Log(
                "You do not have all of the ingredients for this recipe."
            );
        }
    }
}
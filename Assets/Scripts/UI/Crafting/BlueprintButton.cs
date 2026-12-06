/***************************************************************
*file: BlueprintButton.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls a crafting blueprint button. It
*displays the required crafting components, checks whether the
*player has enough resources, removes the required resources, and
*adds the crafted item to the appropriate inventory.
*
****************************************************************/

using UnityEngine;
using UnityEngine.UI;

public class BlueprintButton : MonoBehaviour
{
    public CraftableItem craftableItem;

    [SerializeField] private GameObject componentPrefab;

    private Button myButton;
    private ResourceItemManager resourceItemManager;
    private HotbarManager hotbarManager;
    private PlaceableInventoryManager placeableInventoryManager;

    //function: Start
    //purpose: this function finds the required managers, creates the component UI elements,
    //displays the recipe information, and connects the button click event
    private void Start()
    {
        Transform componentsContainerTransform =
            transform.Find(
                "ComponentsSection/ComponentsContainer"
            );

        resourceItemManager =
            FindAnyObjectByType<ResourceItemManager>();

        hotbarManager =
            FindAnyObjectByType<HotbarManager>();

        placeableInventoryManager =
            FindAnyObjectByType<PlaceableInventoryManager>();

        foreach (CraftingComponent component in craftableItem.components)
        {
            // Create a UI element for each required crafting component.
            GameObject componentInstance =
                Instantiate(
                    componentPrefab,
                    componentsContainerTransform
                );

            // Display the resource icon for the required component.
            ResourceItem resourceItem =
                resourceItemManager.GetResourceItemByName(
                    component.item.itemName
                );

            if (resourceItem != null)
            {
                UnityEngine.UI.RawImage componentIcon =
                    componentInstance.transform
                        .Find("ComponentIcon")
                        ?.GetComponent<UnityEngine.UI.RawImage>();

                if (componentIcon != null)
                {
                    componentIcon.texture =
                        resourceItem.icon.texture;
                }
                else
                {
                    Debug.LogError(
                        $"BlueprintButton: No RawImage component found in " +
                        $"{componentInstance.name}"
                    );
                }
            }
            else
            {
                Debug.LogError(
                    $"BlueprintButton: No ResourceItem found with name " +
                    $"{component.item.itemName}"
                );
            }

            // Display the required quantity of the component.
            TMPro.TextMeshProUGUI componentAmount =
                componentInstance.transform
                    .Find("ComponentAmount")
                    ?.GetComponent<TMPro.TextMeshProUGUI>();

            if (componentAmount != null)
            {
                componentAmount.text =
                    component.quantity.ToString();
            }
            else
            {
                Debug.LogError(
                    $"BlueprintButton: No Text component found in " +
                    $"{componentInstance.name}"
                );
            }

            // Hide the plus sign after the last component in the recipe.
            if (component ==
                craftableItem.components[
                    craftableItem.components.Count - 1
                ])
            {
                Transform plusTextTransform =
                    componentInstance.transform.Find("Plus");

                if (plusTextTransform != null)
                {
                    plusTextTransform.gameObject.SetActive(false);
                }
                else
                {
                    Debug.LogError(
                        $"BlueprintButton: No PlusText object found in " +
                        $"{componentInstance.name}"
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
                $"BlueprintButton: No Button component found in " +
                $"{gameObject.name}"
            );
        }
    }

    //function: Update
    //purpose: this function runs once per frame and is reserved for future blueprint button updates
    private void Update()
    {
    }

    //function: OnButtonClick
    //purpose: this function checks the player's resources, removes the required components,
    //and adds the crafted item to the correct inventory
    public void OnButtonClick()
    {
        bool hasAllComponents = true;

        // Check whether the player has every required crafting component.
        foreach (CraftingComponent component in craftableItem.components)
        {
            if (resourceItemManager
                    .GetResourceItemByName(
                        component.item.itemName
                    )
                    .quantity < component.quantity)
            {
                hasAllComponents = false;
                break;
            }
        }

        // Remove the required components when the player has enough resources.
        if (hasAllComponents)
        {
            foreach (CraftingComponent component in craftableItem.components)
            {
                ResourceItem resourceItem =
                    resourceItemManager.GetResourceItemByName(
                        component.item.itemName
                    );

                if (resourceItem != null)
                {
                    resourceItem.quantity -=
                        component.quantity;
                }
                else
                {
                    Debug.LogError(
                        $"RecipeButton: No ResourceItem found with name " +
                        $"{component.item.itemName}"
                    );
                }
            }

            resourceItemManager.doUpdateDisplay = true;

            // Add placeable items to the placeable inventory.
            if (craftableItem is PlaceableItem placeableItem)
            {
                placeableInventoryManager.addQuantity(
                    placeableItem,
                    1
                );
            }
            else
            {
                // Add other crafted items to the hotbar.
                hotbarManager.addItemInNextAvailableSlot(
                    craftableItem
                );
            }

            // Update statistics for crafted iron weapons.
            if (craftableItem.itemName
                    .ToLower()
                    .Contains("iron"))
            {
                StatisticsManager.Instance.Increment(
                    "IronWeaponCrafted",
                    1
                );
            }

            // Update statistics for crafted stone weapons.
            if (craftableItem.itemName
                    .ToLower()
                    .Contains("stone"))
            {
                StatisticsManager.Instance.Increment(
                    "StoneWeaponCrafted",
                    1
                );
            }
        }
        else
        {
            Debug.Log(
                "You do not have all of the components for this blueprint."
            );
        }
    }
}
/***************************************************************
*file: ResourcePickup.cs
*author: Thy Hoang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the collection of resources by the player.
****************************************************************/
using UnityEngine;

public class ResourcePickup : MonoBehaviour
{
    [Header("Resource")]
    [SerializeField] private ResourceItem resourceItem;

    [SerializeField]
    private int amount = 1;

    private bool collected;

    // function: OnTriggerEnter2D
    // purpose: Detects when the player collides with the resource pickup, adds the resource to the player's inventory, and destroys the pickup object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        ResourceItemManager resourceItemManager =
            FindAnyObjectByType<ResourceItemManager>();

        if (resourceItemManager == null)
        {
            Debug.LogError(
                "No ResourceItemManager exists in this scene."
            );

            return;
        }

        if (resourceItem == null)
        {
            Debug.LogError(
                "ResourcePickup has no ResourceItem assigned."
            );

            return;
        }

        resourceItemManager.GetResourceItemByName(resourceItem.itemName).quantity += amount;

        resourceItemManager.doUpdateDisplay = true;

        collected = true;

        Debug.Log(
            "Picked up " +
            amount + " " +
            resourceItem.itemName
        );

        Destroy(gameObject);
    }

    // function: SetAmount
    // purpose: Sets the amount of the resource to be collected when the player picks up this item.
    public void SetAmount(int newAmount)
    {
        amount = newAmount;
    }
}
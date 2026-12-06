/***************************************************************
*file: ResourceItemManager.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Manages the loading and 
storage of resource items.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

public class ResourceItemManager : MonoBehaviour
{
    public List<ResourceItem> resourceItems = new List<ResourceItem>();

    public bool doUpdateDisplay = false;

    // function: Awake
    // purpose: Loads all ResourceItem assets from the Resources folder into the resourceItems list when the game starts.
    private void Awake()
    {
        ResourceItem[] loadedItems =
            Resources.LoadAll<ResourceItem>("");

        resourceItems.AddRange(loadedItems);

        Debug.Log(
            "Loaded resource items: " +
            resourceItems.Count
        );
    }

    // function: GetResourceItemByName
    // purpose: Retrieves a ResourceItem from the resourceItems list by its name.
    public ResourceItem GetResourceItemByName(string itemName)
    {
        return resourceItems.Find(item => item.itemName == itemName);
    }
}

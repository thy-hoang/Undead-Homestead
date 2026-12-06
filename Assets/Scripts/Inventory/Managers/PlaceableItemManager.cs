/***************************************************************
*file: PlaceableItemManager.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Manages the loading and storage of placeable items.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

public class PlaceableItemManager : MonoBehaviour
{
    public List<PlaceableItem> placeableItems =
        new List<PlaceableItem>();

    // function: Awake
    // purpose: Loads all PlaceableItem assets from the Resources folder into the placeableItems list when the game starts.
    private void Awake()
    {
        PlaceableItem[] loadedItems =
            Resources.LoadAll<PlaceableItem>("");

        placeableItems.AddRange(loadedItems);
    }
}
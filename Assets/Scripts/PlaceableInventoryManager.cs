/***************************************************************
*file: PlaceableInventoryManager.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program manages the quantities of placeable items
*available to the player. It allows items to be added, consumed,
*and checked while notifying the UI when the inventory changes.
*
****************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlaceableItemQuantity
{
    public PlaceableItem item;
    public int quantity;
}

public class PlaceableInventoryManager : MonoBehaviour
{
    [SerializeField]
    private List<PlaceableItemQuantity> startingItems =
        new List<PlaceableItemQuantity>();

    public event Action InventoryChanged;

    //function: GetQuantity
    //purpose: this function returns the quantity of a specified placeable item
    public int GetQuantity(PlaceableItem item)
    {
        PlaceableItemQuantity entry = FindEntry(item);

        if (entry == null)
        {
            return 0;
        }

        return entry.quantity;
    }

    //function: TryConsume
    //purpose: this function removes one item from the inventory if the item is available
    public bool TryConsume(PlaceableItem item)
    {
        PlaceableItemQuantity entry = FindEntry(item);

        if (entry == null || entry.quantity <= 0)
        {
            return false;
        }

        entry.quantity--;

        InventoryChanged?.Invoke();
        return true;
    }

    //function: AddItem
    //purpose: this function adds one placeable item to the inventory
    public void AddItem(PlaceableItem item)
    {
        if (item == null)
        {
            return;
        }

        PlaceableItemQuantity entry = FindEntry(item);

        if (entry == null)
        {
            entry = new PlaceableItemQuantity
            {
                item = item,
                quantity = 0
            };

            startingItems.Add(entry);
        }

        entry.quantity++;

        InventoryChanged?.Invoke();
    }

    //function: FindEntry
    //purpose: this function searches the inventory and returns the entry matching the specified item
    private PlaceableItemQuantity FindEntry(
        PlaceableItem item)
    {
        foreach (PlaceableItemQuantity entry in startingItems)
        {
            if (entry.item == item)
            {
                return entry;
            }
        }

        return null;
    }

    //function: addQuantity
    //purpose: this function adds a specified quantity of a placeable item to the inventory
    public void addQuantity(
        PlaceableItem item,
        int quantity)
    {
        if (item == null || quantity <= 0)
        {
            return;
        }

        PlaceableItemQuantity entry = FindEntry(item);

        if (entry == null)
        {
            entry = new PlaceableItemQuantity
            {
                item = item,
                quantity = 0
            };

            startingItems.Add(entry);
        }

        entry.quantity += quantity;

        InventoryChanged?.Invoke();
    }
}
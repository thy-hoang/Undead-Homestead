/***************************************************************
*file: ConsumableItem.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Represents a consumable item
*that can be used to restore health.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Consumable Item",
                 menuName = "Inventory/Consumable Item")]
public class ConsumableItem : HotbarItem
{
    [Header("Consumable Properties")]
    public List<RecipeIngredient> recipe = new List<RecipeIngredient>();
    public float healthRestored;
}
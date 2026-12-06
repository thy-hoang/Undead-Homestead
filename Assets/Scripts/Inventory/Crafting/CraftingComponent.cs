/***************************************************************
*file: CraftingComponent.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of crafting logic. Represents a component needed 
for crafting items.
****************************************************************/
using UnityEngine;

[System.Serializable]
public class CraftingComponent
{
    public ResourceItem item;
    public int quantity;
}

/***************************************************************
*file: CraftableItem.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of crafting logic. Represents a component needed 
for crafting items.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "New Craftable Item",
    menuName = "Inventory/Craftable Item"
)]
public class CraftableItem : HotbarItem
{
    [Header("Craftable Properties")]
    public List<CraftingComponent> components = new List<CraftingComponent>();

}

/***************************************************************
*file: ResourceItem.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Represents an item that 
is a resource that can be collected and used for crafting or cooking.
****************************************************************/
using UnityEngine;

[CreateAssetMenu(fileName = "New Resource Item",
                 menuName = "Inventory/Resource Item")]
public class ResourceItem : Item
{
    [Header("Resource Properties")]
    public int quantity;
    
    [Header("Location Properties")]
    public int row;

    public int column;
}
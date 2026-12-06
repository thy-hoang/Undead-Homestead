/***************************************************************
*file: PlaceableItem.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Represents an item that 
can be placed in the world.
****************************************************************/
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Placeable Item",
    menuName = "Inventory/Placeable Item"
)]
public class PlaceableItem : CraftableItem
{
    [Header("Placeable Properties")]
    public GameObject prefab;

    public Vector2Int gridSize = Vector2Int.one;

    public bool canStore = true;

    public float placementRange;

    public bool canCraft = false;
}
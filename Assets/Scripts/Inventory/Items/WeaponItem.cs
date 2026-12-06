/***************************************************************
*file: WeaponItem.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of inventory logic. Represents an item that 
can be placed in the hotbar and can be used to attack enemies or chop trees or mine rocks.
****************************************************************/
using UnityEngine;
using System.Collections.Generic;

public enum WeaponType { Sword, Axe, Scythe, Pickaxe }

[CreateAssetMenu(
    fileName = "Weapon",
    menuName = "Inventory/Weapon Item"
)]

public class WeaponItem : CraftableItem
{
    [Header("Weapon Type")]
    public WeaponType weaponType;

    [Header("Weapon Stats")]
    public float damage;
    public float attackSpeed;
    public float range;

    [Header("Tool Properties")]
    public bool canChopTrees;

    [Header("Tool Properties")]
    public bool canMineRocks;
}

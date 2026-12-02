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

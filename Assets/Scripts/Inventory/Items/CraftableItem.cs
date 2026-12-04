using UnityEngine;
using System.Collections.Generic;

public enum ItemType {Item, Pickaxe}

[CreateAssetMenu(
    fileName = "New Craftable Item",
    menuName = "Inventory/Craftable Item"
)]
public class CraftableItem : HotbarItem
{
    [Header("Craftable Properties")]
    public List<CraftingComponent> components = new List<CraftingComponent>();

    [Header("Item Type")]
    public ItemType itemType;
}

/***************************************************************
*file: RecipeIngredient.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of cooking logic. Represents ingredient in a cooking recipe,
****************************************************************/
using UnityEngine;

[System.Serializable]
public class RecipeIngredient
{
    public ResourceItem item;
    public int quantity;
}
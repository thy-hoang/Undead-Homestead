/***************************************************************
*file: Objective.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of objectives logic. Represents an objective 
that the player can complete in the game.
****************************************************************/
using UnityEngine;

[CreateAssetMenu(menuName = "Objectives/Objective")]
public class Objective : ScriptableObject
{
    public string objectiveID;
    public string objectiveName;
    [TextArea] public string description;

    public Objective parent;

    [Header("Requirements")]
    public string statistic;
    public int targetAmount = 1;
}

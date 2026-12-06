/***************************************************************
*file: ObjectiveInstance.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of objectives logic. Represents an 
objective instance in the game that tracks the player's progress and 
state for a specific objective.
****************************************************************/
using UnityEngine;

public class ObjectiveInstance
{
    public Objective objective;
    public ObjectiveState state;

    public int progress;

    public ObjectiveInstance(Objective objective)
    {
        this.objective = objective;
        state = ObjectiveState.Locked;
        progress = 0;
    }
}

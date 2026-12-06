/***************************************************************
*file: ZombieHouse.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program stores information about a zombie house,
*including its identification number, home point, exit point, and
*waypoints. It also tracks whether the house is currently occupied.
*
****************************************************************/
using UnityEngine;

public class ZombieHouse : MonoBehaviour
{
    public string HouseID;
    public Transform HomePoint;
    public Transform ExitPoint;
    public Transform[] Waypoints;

    //property: IsOccupied
    //purpose: this property returns whether a zombie has been assigned to the house
    public bool IsOccupied { get; private set; }

    //function: AssignZombie
    //purpose: this function marks the zombie house as occupied
    public void AssignZombie()
    {
        IsOccupied = true;
    }
}
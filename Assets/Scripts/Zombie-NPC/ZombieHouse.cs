using UnityEngine;

public class ZombieHouse : MonoBehaviour
{
    public string HouseID;
    public Transform HomePoint;
    public Transform ExitPoint;
    public Transform[] Waypoints;

    public bool IsOccupied { get; private set; }

    public void AssignZombie()
    {
        IsOccupied = true;
    }
}
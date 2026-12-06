using UnityEngine;

public class ZombieHouse : MonoBehaviour
{
    private static int nextHouseNumber = 1;

    [SerializeField] private string houseID;

    public string HouseID => houseID;

    public Transform HomePoint;
    public Transform ExitPoint;
    public Transform[] Waypoints;

    public bool IsOccupied { get; private set; }

    private void Awake()
    {
        if (string.IsNullOrEmpty(houseID))
        {
            houseID =
                "House_" +
                nextHouseNumber++;

            Debug.Log(
                $"{name} assigned ID: {houseID}"
            );
        }
    }

    public void AssignZombie()
    {
        IsOccupied = true;
    }
}
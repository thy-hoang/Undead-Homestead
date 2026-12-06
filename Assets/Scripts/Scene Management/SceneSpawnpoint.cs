/***************************************************************
*file: SceneSpawnpoint.cs
*author: Carina Huang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the spawn point for the player 
when entering a new scene, allowing for the player to be placed at 
a specific location based on the spawnID.
****************************************************************/
using UnityEngine;

public class SceneSpawnPoint : MonoBehaviour
{
    [SerializeField] private string spawnID;

    public string SpawnID
    {
        get { return spawnID; }
    }
}
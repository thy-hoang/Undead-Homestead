/***************************************************************
*file: PlayerSpawner.cs
*author: Thy Hoang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the player's spawn mechanics, 
including spawn point management and player respawning.
****************************************************************/
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    // Remembers the spawn point name across different scenes
    public static string nextSpawnPoint;

    // function: Start
    // purpose: Checks if a spawn point is set and moves the player to that position if it exists.
    void Start()
    {
        if (!string.IsNullOrEmpty(nextSpawnPoint))
        {
            // Find the empty GameObject by name
            GameObject spawnPoint = GameObject.Find(nextSpawnPoint);
            
            if (spawnPoint != null)
            {
                // Move the player to that position
                transform.position = spawnPoint.transform.position;
            }

            // Clear it so normal game starts don't use it by mistake
            nextSpawnPoint = "";
        }
    }
}

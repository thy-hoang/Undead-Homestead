/***************************************************************
*file: PlayerDeath.cs
*author: Thy Hoang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the player's death mechanics, 
including respawning and resetting the player's hotbar, returning the player to the lab.
****************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    private static PlayerDeath instance;

    [Header("References")]
    [SerializeField] private HotbarManager hotbarManager;

    [Header("Scene Settings")]
    [SerializeField] private string labSceneName = "LabScene";

    private bool isDying;

    // function: Awake
    // purpose: Initializes the instance of PlayerDeath and ensures it persists across scenes.
    private void Awake()
    {
        if (instance != null &&
            instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // function: Die
    // purpose: Handles the player's death, clearing the hotbar and loading the lab scene.
    public void Die()
    {
        if (isDying)
            return;

        isDying = true;

        Debug.Log("Player died.");

        if (hotbarManager != null)
            hotbarManager.clearHotbar();

        SceneManager.sceneLoaded += OnLabSceneLoaded;

        SceneManager.LoadScene(
            labSceneName
        );
    }

    // function: OnLabSceneLoaded
    // purpose: Called when the lab scene is loaded. Respawns the player at the bed point and resets health.
    private void OnLabSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        if (scene.name != labSceneName)
            return;

        SceneManager.sceneLoaded -=
            OnLabSceneLoaded;

        GameObject bedPoint =
            GameObject.FindGameObjectWithTag(
                "BedPoint"
            );

        if (bedPoint == null)
        {
            Debug.LogError(
                "No object tagged BedPoint " +
                "was found in LabScene."
            );

            return;
        }

        transform.position =
            bedPoint.transform.position;

        Rigidbody2D rb =
            GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position =
                bedPoint.transform.position;

            rb.linearVelocity =
                Vector2.zero;

            rb.angularVelocity =
                0f;
        }

        PlayerHealth playerHealth =
            GetComponent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.ResetHealth();

        DeathScreenUI deathScreen =
            FindFirstObjectByType<DeathScreenUI>();

        if (deathScreen != null)
            deathScreen.ShowDeathScreen();

        HotbarManager newHotbar =
            FindFirstObjectByType<HotbarManager>();

        if (newHotbar != null)
            hotbarManager = newHotbar;

        Debug.Log(
            "Player respawned at the lab bed."
        );

        isDying = false;
    }

    // function: OnDestroy
    // purpose: Cleans up the instance and unsubscribes from the sceneLoaded event when the object is destroyed.
    private void OnDestroy()
    {
        if (instance == this)
            instance = null;

        SceneManager.sceneLoaded -=
            OnLabSceneLoaded;
    }
}
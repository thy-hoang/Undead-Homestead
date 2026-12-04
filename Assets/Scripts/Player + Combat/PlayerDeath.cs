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

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;

        SceneManager.sceneLoaded -=
            OnLabSceneLoaded;
    }
}
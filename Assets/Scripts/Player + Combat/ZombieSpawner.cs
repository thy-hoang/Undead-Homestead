/***************************************************************
*file: ZombieSpawner.cs and ZombieSpawnEntry.cs
*author: Thy Hoang, TJ Vasquez, Carina Huang
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the spawning of zombies in the game,
including spawn rate calculations and zombie selection.
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class ZombieSpawnEntry
{
    public GameObject prefab;

    [Min(0)]
    public float startingWeight = 1f;

    [Min(0)]
    public float weightIncreasePerDay = 0f;

    [Min(1)]
    public int minimumDay = 1;

    // function: GetWeight
    // purpose: Calculates the zombie's spawn weight based on the current day.
    public float GetWeight(int currentDay)
    {
        if (currentDay < minimumDay)
            return 0f;

        return startingWeight +
               (currentDay - minimumDay) * weightIncreasePerDay;
    }
}

public class ZombieSpawner : MonoBehaviour
{
    [Header("Scenes Where Zombies Can Spawn")]
    [SerializeField] private string[] zombieScenes =
    {
        "LabScene",
        "ZombieScene"
    };

    [Header("Zombie Settings")]
    [SerializeField] private ZombieSpawnEntry[] zombieTypes;
    [SerializeField] private int maxZombies = 10;

    [Header("Spawn Rate")]
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private float dayZombiesSpawnRate = 2f;
    [SerializeField] private float nightZombiesSpawnRate = 10f;
    [SerializeField] private float distanceOutsideCamera = 1f;

    [Header("References")]
    [SerializeField] private Camera spawnCamera;

    private float spawnTimer;
    private bool canSpawnInCurrentScene;

    public static int ActiveZombieCount { get; private set; }

    private readonly List<GameObject> spawnedZombies =
        new List<GameObject>();

    // function: Awake
    // purpose: Keeps the spawner alive between scene changes and
    // subscribes to the scene-loaded event.
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // function: Start
    // purpose: Initializes the camera, day-night cycle, and
    // scene spawning settings when the game begins.
    private void Start()
    {
        RefreshSceneReferences();
    }

    // function: OnDestroy
    // purpose: Unsubscribes from the scene-loaded event when
    // the spawner is destroyed.
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // function: OnSceneLoaded
    // purpose: Refreshes the spawner's references whenever
    // a new scene finishes loading.
    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        RefreshSceneReferences();
    }

    // function: RefreshSceneReferences
    // purpose: Determines whether zombies can spawn in the
    // current scene and finds the current scene's camera
    // and day-night cycle.
    private void RefreshSceneReferences()
    {
        string currentScene =
            SceneManager.GetActiveScene().name;

        canSpawnInCurrentScene =
            System.Array.Exists(
                zombieScenes,
                sceneName => sceneName == currentScene
            );

        spawnCamera = Camera.main;

        dayNightCycle =
            FindFirstObjectByType<DayNightCycle>();

        spawnTimer = 0f;

        Debug.Log(
            "ZombieSpawner scene: " +
            currentScene +
            " | Can spawn: " +
            canSpawnInCurrentScene
        );
    }

    // function: Update
    // purpose: Controls the zombie spawn timer and creates
    // zombies at the appropriate day or night rate.
    private void Update()
    {
        if (!canSpawnInCurrentScene)
            return;

        if (spawnCamera == null)
        {
            spawnCamera = Camera.main;

            if (spawnCamera == null)
                return;
        }

        PruneDeadZombies();

        if (zombieTypes == null ||
            zombieTypes.Length == 0)
        {
            return;
        }

        float currentSpawnRate;

        if (dayNightCycle != null &&
            dayNightCycle.IsNight)
        {
            currentSpawnRate =
                nightZombiesSpawnRate;
        }
        else
        {
            currentSpawnRate =
                dayZombiesSpawnRate;
        }

        if (currentSpawnRate <= 0f)
            return;

        float spawnInterval =
            60f / currentSpawnRate;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer -= spawnInterval;
            SpawnZombie();
        }
    }

    // function: SpawnZombie
    // purpose: Selects a zombie prefab, calculates a random
    // position outside the camera, creates the zombie, and
    // assigns the player as its target.
    private void SpawnZombie()
    {
        if (spawnedZombies.Count >= maxZombies)
            return;

        GameObject selectedZombie =
            GetRandomZombiePrefab();

        if (selectedZombie == null)
        {
            Debug.LogWarning(
                "ZombieSpawner found no valid zombie prefab."
            );

            return;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError(
                "ZombieSpawner could not find an object tagged Player."
            );

            return;
        }

        Vector3 cameraPosition =
            spawnCamera.transform.position;

        float halfHeight =
            spawnCamera.orthographicSize;

        float halfWidth =
            halfHeight * spawnCamera.aspect;

        float leftEdge =
            cameraPosition.x - halfWidth;

        float rightEdge =
            cameraPosition.x + halfWidth;

        float bottomEdge =
            cameraPosition.y - halfHeight;

        float topEdge =
            cameraPosition.y + halfHeight;

        float spawnX;
        float spawnY;

        int randomSide =
            Random.Range(0, 4);

        switch (randomSide)
        {
            case 0:
                spawnX =
                    leftEdge - distanceOutsideCamera;

                spawnY =
                    Random.Range(
                        bottomEdge,
                        topEdge
                    );

                break;

            case 1:
                spawnX =
                    rightEdge + distanceOutsideCamera;

                spawnY =
                    Random.Range(
                        bottomEdge,
                        topEdge
                    );

                break;

            case 2:
                spawnX =
                    Random.Range(
                        leftEdge,
                        rightEdge
                    );

                spawnY =
                    bottomEdge - distanceOutsideCamera;

                break;

            default:
                spawnX =
                    Random.Range(
                        leftEdge,
                        rightEdge
                    );

                spawnY =
                    topEdge + distanceOutsideCamera;

                break;
        }

        Vector3 spawnPosition =
            new Vector3(
                spawnX,
                spawnY,
                selectedZombie.transform.position.z
            );

        GameObject spawnedZombie =
            Instantiate(
                selectedZombie,
                spawnPosition,
                Quaternion.identity
            );

        ZombieFollow zombieFollow =
            spawnedZombie.GetComponent<ZombieFollow>();

        if (zombieFollow == null)
        {
            Debug.LogError(
                spawnedZombie.name +
                " does not have a ZombieFollow component."
            );

            Destroy(spawnedZombie);
            return;
        }

        zombieFollow.SetTarget(player.transform);

        spawnedZombies.Add(spawnedZombie);

        ActiveZombieCount =
            spawnedZombies.Count;

        Debug.Log(
            spawnedZombie.name +
            " spawned in " +
            SceneManager.GetActiveScene().name
        );
    }

    // function: GetRandomZombiePrefab
    // purpose: Selects a zombie prefab using its spawn weight
    // and the current in-game day.
    private GameObject GetRandomZombiePrefab()
    {
        int currentDay = 1;

        if (dayNightCycle != null)
        {
            currentDay =
                dayNightCycle.CurrentDay;
        }

        float totalWeight = 0f;

        foreach (ZombieSpawnEntry entry in zombieTypes)
        {
            if (entry.prefab != null)
            {
                totalWeight +=
                    entry.GetWeight(currentDay);
            }
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue =
            Random.Range(0f, totalWeight);

        foreach (ZombieSpawnEntry entry in zombieTypes)
        {
            if (entry.prefab == null)
                continue;

            randomValue -=
                entry.GetWeight(currentDay);

            if (randomValue <= 0f)
                return entry.prefab;
        }

        return null;
    }

    // function: PruneDeadZombies
    // purpose: Removes destroyed or inactive zombies from the
    // tracking list and updates the active zombie count.
    private void PruneDeadZombies()
    {
        for (
            int i = spawnedZombies.Count - 1;
            i >= 0;
            i--
        )
        {
            GameObject zombie =
                spawnedZombies[i];

            if (
                zombie == null ||
                !zombie.activeInHierarchy
            )
            {
                spawnedZombies.RemoveAt(i);
            }
        }

        ActiveZombieCount =
            spawnedZombies.Count;
    }
}
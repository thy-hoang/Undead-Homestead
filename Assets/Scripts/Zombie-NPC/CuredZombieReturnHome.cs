using UnityEngine;
using UnityEngine.SceneManagement;

public class CuredZombieReturnHome : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float arrivalDistance = 0.15f;
    [SerializeField] private float houseEntryDistance = 0.7f;

    [Header("Scene Return")]
    [SerializeField] private string homeExitTag = "HomeBaseExit";
    [SerializeField] private string baseSpawnID = "BaseEntrance";
    [SerializeField] private string homeBasePointTag = "HomeBasePoint";

    [Header("House Return")]
    [SerializeField] private string homeBaseSceneName = "BaseScene";

    private Rigidbody2D rb;

    private Transform exitTarget;
    private Collider2D exitCollider;
    private Transform homeBaseTarget;
    private Transform houseTarget;
    private Transform[] houseWaypoints;

    private int waypointIndex;

    private bool returningToBase;
    private bool walkingToBase;
    private ZombieHouse assignedHouse;
    private bool returningToHouse;
    private bool insideHouse;
    private bool waitingForBaseScene;

    public bool IsReturningHome => returningToBase;

    public bool IsReturningToHouse => returningToHouse;

    public bool IsInsideHouse => insideHouse;

    public bool HasArrivedHome
    {
        get
        {
            return !returningToBase &&
                !walkingToBase &&
                !returningToHouse &&
                !insideHouse;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name != homeBaseSceneName)
            return;

        DayNightCycle cycle =
            FindAnyObjectByType<DayNightCycle>();

        if (cycle == null)
            return;

        if (cycle.IsNight &&
            !returningToHouse &&
            !insideHouse &&
            !returningToBase &&
            !walkingToBase)
        {
            ReturnToHouse();
        }
        else if (!cycle.IsNight && insideHouse)
        {
            LeaveHouse();
        }
    }

    private void FixedUpdate()
    {
        if (returningToBase && exitCollider != null)
        {
            Vector2 colliderPoint =
                exitCollider.ClosestPoint(transform.position);

            MoveToward(colliderPoint);
            return;
        }

        if (walkingToBase && homeBaseTarget != null)
        {
            MoveToward(homeBaseTarget);

            if (Reached(homeBaseTarget))
            {
                walkingToBase = false;

                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                }

                Debug.Log(
                    $"{name} reached HomeBasePoint and is waiting."
                );
            }

            return;
        }

        if (returningToHouse)
            MoveAlongHouseRoute();
    }

    public void beginReturnHome()
    {
        if (returningToBase)
            return;

        returningToBase = true;

        DontDestroyOnLoad(gameObject);

        ZombieFollow follow =
            GetComponent<ZombieFollow>();

        if (follow != null)
            follow.enabled = false;

        ZombieAttack attack =
            GetComponent<ZombieAttack>();

        if (attack != null)
            attack.enabled = false;

        GameObject exit =
            GameObject.FindGameObjectWithTag(homeExitTag);

        if (exit == null)
        {
            Debug.LogError(
                $"No object tagged '{homeExitTag}' was found."
            );

            returningToBase = false;
            return;
        }

        exitTarget = exit.transform;
        exitCollider = exit.GetComponent<Collider2D>();

        Debug.Log(
            $"{name} is returning to the home base."
        );
    }

    public void prepareForHomeBase()
    {
        if (waitingForBaseScene)
            return;

        waitingForBaseScene = true;
        SceneManager.sceneLoaded += PlaceAtHomeBase;
    }

    private void PlaceAtHomeBase(
        Scene scene,
        LoadSceneMode mode
    )
    {
        SceneManager.sceneLoaded -= PlaceAtHomeBase;
        waitingForBaseScene = false;

        SceneSpawnPoint[] spawnPoints =
            FindObjectsByType<SceneSpawnPoint>(
                FindObjectsSortMode.None
            );

        SceneSpawnPoint matchingSpawn = null;

        foreach (SceneSpawnPoint point in spawnPoints)
        {
            if (point.SpawnID == baseSpawnID)
            {
                matchingSpawn = point;
                break;
            }
        }

        if (matchingSpawn == null)
        {
            Debug.LogError(
                $"No spawn point with ID '{baseSpawnID}' was found."
            );

            return;
        }

        GameObject basePoint =
            GameObject.FindGameObjectWithTag(homeBasePointTag);

        if (basePoint == null)
        {
            Debug.LogError(
                $"No object tagged '{homeBasePointTag}' was found."
            );

            return;
        }

        SceneManager.MoveGameObjectToScene(gameObject, scene);

        Vector3 position =
            matchingSpawn.transform.position;

        transform.position = position;

        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        AssignHouse();
        if (assignedHouse == null)
            return;

        exitTarget = null;
        exitCollider = null;
        returningToBase = false;
        walkingToBase = true;
        homeBaseTarget = basePoint.transform;

        Debug.Log(
            $"{name} spawned at {baseSpawnID} and is walking to base."
        );
    }

    public void ReturnToHouse()
    {
        if (SceneManager.GetActiveScene().name != homeBaseSceneName)
            return;

        if (assignedHouse == null ||
            returningToHouse ||
            insideHouse)
        {
            return;
        }

        if (assignedHouse.HomePoint == null ||
            assignedHouse.Waypoints == null)
        {
            Debug.LogError(
                $"{assignedHouse.HouseID} has no home point or waypoints."
            );

            return;
        }

        houseTarget = assignedHouse.HomePoint;
        houseWaypoints = assignedHouse.Waypoints;
        waypointIndex = 0;
        returningToHouse = true;

        Debug.Log(
            $"{name} is returning to house " +
            $"{assignedHouse.HouseID}."
        );
    }


    private void MoveAlongHouseRoute()
    {
        bool atHouse =
            waypointIndex >= houseWaypoints.Length;

        Transform target =
            atHouse
                ? houseTarget
                : houseWaypoints[waypointIndex];

        if (target == null)
            return;

        if (atHouse)
        {
            float distance = Vector2.Distance(
                rb != null
                    ? rb.position
                    : (Vector2)transform.position,
                houseTarget.position
            );

            if (distance <= houseEntryDistance)
            {
                EnterHouse();
                return;
            }

            MoveToward(houseTarget);
            return;
        }

        MoveToward(target);

        if (Reached(target))
            waypointIndex++;
    }

    private void MoveToward(Transform target)
    {
        MoveToward(target.position);
    }

    private void MoveToward(Vector2 targetPosition)
    {
        Vector2 position = Vector2.MoveTowards(
            rb != null
                ? rb.position
                : (Vector2)transform.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        if (rb != null)
            rb.MovePosition(position);
        else
            transform.position = position;
    }

    private bool Reached(Transform target)
    {
        return Vector2.Distance(
            transform.position,
            target.position
        ) <= arrivalDistance;
    }

    private void AssignHouse()
    {
        ZombieHouse[] houses =
            FindObjectsByType<ZombieHouse>(
                FindObjectsSortMode.None
            );

        ZombieHouse closestHouse = null;
        float closestDistance = Mathf.Infinity;

        foreach (ZombieHouse house in houses)
        {
            if (house.IsOccupied)
                continue;

            float distance =
                Vector2.Distance(
                    transform.position,
                    house.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestHouse = house;
            }
        }

        if (closestHouse == null)
        {
            Debug.LogWarning(
                "No available zombie houses were found."
            );

            return;
        }

        assignedHouse = closestHouse;
        assignedHouse.AssignZombie();

        Debug.Log(
            $"{name} was assigned to {assignedHouse.HouseID}."
        );
    }

    private void EnterHouse()
    {
        returningToHouse = false;
        insideHouse = true;

        foreach (
            SpriteRenderer renderer
            in GetComponentsInChildren<SpriteRenderer>(true)
        )
        {
            renderer.enabled = false;
        }

        foreach (
            Collider2D collider
            in GetComponentsInChildren<Collider2D>(true)
        )
        {
            collider.enabled = false;
        }

        Debug.Log($"{name} entered the house.");
    }

    private void LeaveHouse()
    {
        if (assignedHouse == null ||
            assignedHouse.ExitPoint == null)
        {
            Debug.LogError(
                "Assigned house has no ExitPoint."
            );

            return;
        }

        Vector2 exitPosition =
            assignedHouse.ExitPoint.position;

        // Move while the zombie collider is still disabled.
        transform.position = exitPosition;

        if (rb != null)
        {
            rb.position = exitPosition;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.WakeUp();
        }

        foreach (
            SpriteRenderer renderer
            in GetComponentsInChildren<SpriteRenderer>(true)
        )
        {
            renderer.enabled = true;
        }

        foreach (
            Collider2D collider
            in GetComponentsInChildren<Collider2D>(true)
        )
        {
            collider.enabled = true;
        }

        insideHouse = false;

        Debug.Log(
            $"{name} left {assignedHouse.HouseID}."
        );

        ZombieWorker worker =
            GetComponent<ZombieWorker>();

        if (worker != null)
        {
            worker.ResumeWorkAfterLeavingHouse();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= PlaceAtHomeBase;
    }
}
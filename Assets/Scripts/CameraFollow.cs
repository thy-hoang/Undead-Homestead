/***************************************************************
*file: CameraFollow.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program makes the camera follow the player while
*keeping the camera inside the boundaries of the Tilemap.
*It also finds the correct player and map after a scene loads.
*
****************************************************************/

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private string mapTag = "CameraMap";
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private string playerTag = "Player";

    private Camera cam;
    private Tilemap map;

    //function: Awake
    //purpose: this function gets the camera component and subscribes to the scene loaded event
    private void Awake()
    {
        cam = GetComponent<Camera>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    //function: Start
    //purpose: this function searches for the Tilemap used to define the camera boundaries
    private void Start()
    {
        FindMap();
    }

    //function: OnSceneLoaded
    //purpose: this function resets the target and map references and finds the objects in the newly loaded scene
    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        map = null;
        target = null;

        FindMap();
        FindPlayer();
    }

    //function: FindMap
    //purpose: this function searches for the Tilemap marked with the configured map tag
    private void FindMap()
    {
        GameObject mapObject =
            GameObject.FindGameObjectWithTag(mapTag);

        if (mapObject != null)
        {
            map = mapObject.GetComponent<Tilemap>();
        }
    }

    //function: FindPlayer
    //purpose: this function searches for the player and assigns the player's Transform as the camera target
    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag(playerTag);

        if (player != null)
        {
            target = player.transform;

            Debug.Log(
                $"Camera found player in " +
                $"{SceneManager.GetActiveScene().name}"
            );
        }
    }

    //function: LateUpdate
    //purpose: this function moves the camera toward the player while keeping it within the Tilemap boundaries
    private void LateUpdate()
    {
        if (target == null)
        {
            FindPlayer();
            return;
        }

        if (target == null || map == null)
        {
            return;
        }

        TilemapRenderer renderer =
            map.GetComponent<TilemapRenderer>();

        if (renderer == null)
        {
            return;
        }

        Bounds bounds = renderer.bounds;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;
        float minY = bounds.min.y + halfHeight;
        float maxY = bounds.max.y - halfHeight;

        Vector3 desiredPosition = target.position;

        desiredPosition.x =
            minX > maxX
                ? bounds.center.x
                : Mathf.Clamp(desiredPosition.x, minX, maxX);

        desiredPosition.y =
            minY > maxY
                ? bounds.center.y
                : Mathf.Clamp(desiredPosition.y, minY, maxY);

        desiredPosition.z = transform.position.z;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );
    }

    //function: OnDestroy
    //purpose: this function unsubscribes from the scene loaded event when the camera is destroyed
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
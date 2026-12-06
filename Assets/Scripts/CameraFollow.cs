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

    private void Awake()
    {
        cam = GetComponent<Camera>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        FindMap();
    }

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

    private void FindMap()
    {
        GameObject mapObject =
            GameObject.FindGameObjectWithTag(mapTag);

        if (mapObject != null)
            map = mapObject.GetComponent<Tilemap>();
    }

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

    private void LateUpdate()
    {
        if (target == null)
        {
            FindPlayer();
            return;
        }
        
        if (target == null || map == null)
            return;

        TilemapRenderer renderer =
            map.GetComponent<TilemapRenderer>();

        if (renderer == null)
            return;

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

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
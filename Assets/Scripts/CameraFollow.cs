using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset =
        new Vector3(0f, 0f, -10f);

    [SerializeField] private float smoothSpeed = 8f;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        StartCoroutine(FindPlayerAfterSceneLoad());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        target = null;
        StartCoroutine(FindPlayerAfterSceneLoad());
    }

    private IEnumerator FindPlayerAfterSceneLoad()
    {
        // Wait for duplicate Players to destroy themselves.
        yield return null;
        yield return null;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError(
                "CameraFollow could not find the Player."
            );
            yield break;
        }

        target = player.transform;

        // Immediately move the camera to the Player.
        transform.position =
            target.position + offset;

        Debug.Log(
            "Camera is now following " +
            player.name
        );
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition =
            target.position + offset;

        transform.position =
            Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );
    }
}
/***************************************************************
*file: ObjectShaker.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script provides a shaking effect for a GameObject. 
****************************************************************/
using System.Collections;
using UnityEngine;

public class ObjectShaker : MonoBehaviour
{
    private Vector3 originalLocalPos;
    private Coroutine shakeCoroutine;
    
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private float magnitude = 0.15f;

    // function: Shake
    // purpose: Initiates the shaking effect on the GameObject.
    public void Shake()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originalLocalPos;
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    // function: ShakeRoutine
    // purpose: Coroutine that handles the shaking effect over time.
    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        originalLocalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector3 randomOffset = Random.insideUnitSphere * magnitude;
            transform.localPosition = originalLocalPos + randomOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
        shakeCoroutine = null;
    }
}

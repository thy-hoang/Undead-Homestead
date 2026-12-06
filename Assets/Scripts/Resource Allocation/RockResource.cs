/***************************************************************
*file: RockResource.cs
*author: Thy Hoang, Carina Huang, TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the behavior of rock resources in the game, 
including hit detection, health management, and stone drop mechanics.
****************************************************************/
using UnityEngine;

public class RockResource : MonoBehaviour
{
    [Header("Rock Health")]
    [SerializeField] private int hitsRequired = 3;

    [Header("Stone Drop")]
    [SerializeField] private GameObject stoneDropPrefab;
    [SerializeField] private int stoneDropAmount = 1;
    [SerializeField] private float dropRadius = 0.25f;

    [Header("Audio")]
    [SerializeField] private AudioClip rockHitSound;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;

    [Header("Visual Effects")]
    [SerializeField] private SimpleFlash flashEffect;
    [SerializeField] private ObjectShaker objectShaker;

    private int currentHits;

    // function: HitWithPickaxe
    // purpose: Handles the logic when the rock is hit with a pickaxe, including health reduction, visual/audio feedback, and stone drop upon destruction.
    public void HitWithPickaxe()
    {
        currentHits++;

        PlayHitSound();

        if (flashEffect != null)
        {
            flashEffect.Flash();
        }

        if (objectShaker != null)
        {
            objectShaker.Shake();
        }
        
        Debug.Log(
            "Rock hit: " +
            currentHits +
            "/" +
            hitsRequired
        );

        if (currentHits >= hitsRequired)
        {
            DropStone();
            Destroy(gameObject);
        }
    }

    // function: PlayHitSound
    // purpose: Plays the hit sound effect when the rock is struck, ensuring the sound is audible from the camera's position.
    private void PlayHitSound()
    {
        if (rockHitSound == null)
        {
            Debug.LogWarning(
                "Rock has no hit sound assigned."
            );
            return;
        }

        Camera cam = Camera.main;

        Vector3 soundPosition =
            cam != null
                ? cam.transform.position
                : transform.position;

        AudioSource.PlayClipAtPoint(
            rockHitSound,
            soundPosition,
            hitVolume
        );
    }

    // function: DropStone
    // purpose: Instantiates the stone drop prefab at a random position around the rock when it is destroyed, and sets the amount of stone to be collected.
    private void DropStone()
    {
        if (stoneDropPrefab == null)
        {
            Debug.LogError(
                "Rock has no stone drop prefab assigned."
            );
            return;
        }

        Vector2 offset =
            Random.insideUnitCircle * dropRadius;

        Vector3 dropPosition =
            transform.position +
            new Vector3(offset.x, offset.y, 0f);

        GameObject stoneDrop =
            Instantiate(
                stoneDropPrefab,
                dropPosition,
                Quaternion.identity
            );

        ResourcePickup pickup =
            stoneDrop.GetComponent<ResourcePickup>();

        if (pickup != null)
        {
            pickup.SetAmount(stoneDropAmount);
        }

        Debug.Log("Rock dropped stone.");
    }
}
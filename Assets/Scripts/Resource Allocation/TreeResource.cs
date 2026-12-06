/***************************************************************
*file: TreeResource.cs
*author: Thy Hoang, Carina Huang, TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles the behavior of tree resources in the game, 
including hit detection, health management, and wood drop mechanics.
****************************************************************/
using UnityEngine;

public class TreeResource : MonoBehaviour
{
    [Header("Tree Health")]
    [SerializeField] private int hitsRequired = 3;

    [Header("Wood Drop")]
    [SerializeField] private GameObject woodDropPrefab;
    [SerializeField] private int woodDropAmount = 1;
    [SerializeField] private float dropRadius = 0.25f;

    [Header("Audio")]
    [SerializeField] private AudioClip axeChopSound;
    [SerializeField, Range(0f, 1f)] private float chopVolume = 1f;

    [Header("Visual Effects")]
    [SerializeField] private SimpleFlash flashEffect;

    [SerializeField] private ObjectShaker objectShaker;

    private int currentHits;

    // function: Awake
    // purpose: Initializes the tree's hit count to zero when the game starts.
    private void Awake()
    {
        currentHits = 0;
    }

    // function: HitWithAxe
    // purpose: Handles the logic when the tree is hit with an axe, including health reduction, visual/audio feedback, and wood drop upon destruction.
    public void HitWithAxe()
    {
        currentHits++;

        PlayChopSound();

        if (flashEffect != null)
        {
            flashEffect.Flash();
        }

        if (objectShaker != null)
        {
            objectShaker.Shake();
        }

        Debug.Log(
            "Tree hit: " +
            currentHits +
            "/" +
            hitsRequired
        );

        if (currentHits >= hitsRequired)
        {
            DropWood();
            Destroy(gameObject);
        }
    }

    // function: PlayChopSound
    // purpose: Plays the axe chop sound effect when the tree is struck, ensuring the sound is audible from the camera's position.
    private void PlayChopSound()
    {
        if (axeChopSound == null)
        {
            Debug.LogWarning(
                "Tree has no axe chop sound assigned."
            );
            return;
        }

        Camera cam = Camera.main;

        Vector3 soundPosition =
            cam != null
                ? cam.transform.position
                : transform.position;

        AudioSource.PlayClipAtPoint(
            axeChopSound,
            soundPosition,
            chopVolume
        );
    }

    // function: DropWood
    // purpose: Instantiates the wood drop prefab at a random position around the tree when it is destroyed, and sets the amount of wood to be collected.
    private void DropWood()
    {
        if (woodDropPrefab == null)
        {
            Debug.LogError(
                "Tree has no wood drop prefab assigned."
            );
            return;
        }

        Vector2 offset =
            Random.insideUnitCircle * dropRadius;

        Vector3 dropPosition =
            transform.position +
            new Vector3(offset.x, offset.y, 0f);

        GameObject woodDrop =
            Instantiate(
                woodDropPrefab,
                dropPosition,
                Quaternion.identity
            );

        ResourcePickup pickup =
            woodDrop.GetComponent<ResourcePickup>();

        if (pickup != null)
        {
            pickup.SetAmount(woodDropAmount);
        }

        Debug.Log("Tree dropped wood.");
    }
}
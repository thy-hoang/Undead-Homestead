using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class FarmPlotInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceItemManager resourceManager;

    [Header("Farm Plot Detection")]
    [SerializeField] private float detectionRadius = 1f;

    [Header("Seed Selection Menu")]
    [SerializeField] private Vector2 menuSize = new Vector2(280f, 0f);
    private const int SeedMenuWindowId = 1001;

    private FarmPlot menuFarmPlot;
    private List<FarmCropRecipe> availableRecipes =
        new List<FarmCropRecipe>();

    private void Awake()
    {
        if (resourceManager == null)
        {
            resourceManager =
                FindAnyObjectByType<ResourceItemManager>();
        }
    }

    private void Update()
    {
        if (CraftingMenuToggle.PlayerIsNearTable)
        {
            return; // E belongs to the crafting table right now
        }

        bool interactPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        if (Gamepad.current != null &&
            Gamepad.current.buttonNorth.wasPressedThisFrame)
        {
            interactPressed = true;
        }

        if (!interactPressed)
            return;

        if (menuFarmPlot != null)
        {
            CloseSeedMenu();
            return;
        }

        Debug.Log(
            "FarmPlotInteraction received Interact."
        );

        HandleFarmInteraction();
    }

    private void HandleFarmInteraction()
    {
        FarmPlot farmPlot =
            FindFarmPlotUnderPlayer();

        if (farmPlot == null)
        {
            Debug.Log(
                "Interact pressed, but no FarmPlot was detected."
            );

            return;
        }

        // Harvest first if the crop is mature.
        if (farmPlot.TryHarvest(resourceManager))
            return;

        // Otherwise, let the player choose from available seeds.
        OpenSeedMenu(farmPlot);
    }

    private void OpenSeedMenu(FarmPlot farmPlot)
    {
        availableRecipes = farmPlot.GetAvailableCropRecipes();

        if (availableRecipes.Count == 0)
        {
            Debug.Log("No available seeds to plant.");
            return;
        }

        menuFarmPlot = farmPlot;
    }

    private void CloseSeedMenu()
    {
        menuFarmPlot = null;
        availableRecipes.Clear();
    }

    private void SelectSeed(FarmCropRecipe recipe)
    {
        if (menuFarmPlot != null)
            menuFarmPlot.TryPlant(recipe, resourceManager);

        CloseSeedMenu();
    }

    private void OnGUI()
    {
        if (menuFarmPlot == null ||
            availableRecipes.Count == 0)
        {
            return;
        }

        float menuHeight = 70f + availableRecipes.Count * 42f;
        Rect menuRect = new Rect(
            (Screen.width - menuSize.x) / 2f,
            (Screen.height - menuHeight) / 2f,
            menuSize.x,
            menuHeight
        );

        GUI.Window(
            SeedMenuWindowId,
            menuRect,
            DrawSeedMenu,
            "Choose a seed"
        );
    }

    private void DrawSeedMenu(int windowId)
    {
        GUI.Label(
            new Rect(15f, 30f, menuSize.x - 30f, 25f),
            "Select a seed to plant:"
        );

        float buttonY = 58f;

        foreach (FarmCropRecipe recipe in availableRecipes)
        {
            if (GUI.Button(
                new Rect(15f, buttonY, menuSize.x - 30f, 32f),
                $"{recipe.cropName} Seeds ({recipe.seedItem.quantity})"
            ))
            {
                SelectSeed(recipe);
                return;
            }

            buttonY += 38f;
        }

        GUI.DragWindow();
    }

    public bool IsStandingOnFarmPlot()
    {
        return FindFarmPlotUnderPlayer() != null;
    }

    private FarmPlot FindFarmPlotUnderPlayer()
    {
        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(
                transform.position,
                detectionRadius
            );

        foreach (Collider2D collider in colliders)
        {
            FarmPlot farmPlot =
                collider.GetComponentInParent<FarmPlot>();

            if (farmPlot != null)
                return farmPlot;
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );
    }
}

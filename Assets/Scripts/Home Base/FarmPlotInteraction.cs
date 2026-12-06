/***************************************************************
*file: FarmPlotInteraction.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script handles player interactions with farm plots 
in the game. It detects when the player is near a farm plot, displays 
appropriate prompts for planting or harvesting, and manages the seed 
selection menu for planting crops.
****************************************************************/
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

    [Header("Prompts")]
    [SerializeField] private string plantMessage = "Press E to plant";
    [SerializeField] private string harvestMessage = "Press E to harvest";

    private FarmPlot menuFarmPlot;
    private List<FarmCropRecipe> availableRecipes =
        new List<FarmCropRecipe>();

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        if (resourceManager == null)
        {
            resourceManager =
                FindAnyObjectByType<ResourceItemManager>();
        }
    }

    //function: Update
    //purpose: This function is called every frame
    private void Update()
    {
        updatePrompt();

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

        // E belongs to the crafting table while the player is near it
        if (CraftingMenuToggle.PlayerIsNearTable)
            return;

        Debug.Log(
            "FarmPlotInteraction received Interact."
        );

        HandleFarmInteraction();
    }

    //function: updatePrompt
    //purpose: This function updates the on-screen prompt based on the player's proximity to a farm plot
    private void updatePrompt()
    {
        FarmPromptDisplay prompt = FarmPromptDisplay.Instance;

        if (prompt == null)
            return;

        string message = GetPromptMessage();

        if (message == null)
        {
            prompt.Hide();
        }
        else
        {
            prompt.Show(message);
        }
    }
    
    //function: GetPromptMessage
    //purpose: This function returns the appropriate prompt message based on the player's proximity to a farm
    // Returns null when pressing E would do nothing
    private string GetPromptMessage()
    {
        if (menuFarmPlot != null ||
            CraftingMenuToggle.PlayerIsNearTable)
        {
            return null;
        }

        FarmPlot farmPlot = FindFarmPlotUnderPlayer();

        if (farmPlot == null)
            return null;

        if (farmPlot.IsGrown)
            return harvestMessage;

        if (!farmPlot.IsPlanted &&
            farmPlot.getAvailableCropRecipes().Count > 0)
        {
            return plantMessage;
        }

        return null; // growing, or no seeds
    }

    //function: HandleFarmInteraction
    //purpose: This function handles the interaction with a farm plot when the player presses the interact button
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
        if (farmPlot.tryHarvest(resourceManager))
            return;

        // Otherwise, let the player choose from available seeds.
        OpenSeedMenu(farmPlot);
    }

    //function: OpenSeedMenu
    //purpose: This function opens the seed selection menu for the given farm plot
    private void OpenSeedMenu(FarmPlot farmPlot)
    {
        // Nothing to plant on a plot that is already growing
        if (farmPlot.IsPlanted)
            return;

        availableRecipes = farmPlot.getAvailableCropRecipes();

        if (availableRecipes.Count == 0)
        {
            Debug.Log("No available seeds to plant.");
            return;
        }

        menuFarmPlot = farmPlot;
    }

    //function: CloseSeedMenu
    //purpose: This function closes the seed selection menu
    private void CloseSeedMenu()
    {
        menuFarmPlot = null;
        availableRecipes.Clear();
    }

    //function: SelectSeed
    //purpose: This function is called when the player selects a seed from the seed selection menu
    private void SelectSeed(FarmCropRecipe recipe)
    {
        if (menuFarmPlot != null)
            menuFarmPlot.tryPlant(recipe, resourceManager);

        CloseSeedMenu();
    }

    //function: OnGUI
    //purpose: This function is called for rendering and handling GUI events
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

    //function: DrawSeedMenu
    //purpose: This function draws the seed selection menu GUI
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

    //function: IsStandingOnFarmPlot
    //purpose: This function checks if the player is currently standing on a farm plot
    public bool IsStandingOnFarmPlot()
    {
        return FindFarmPlotUnderPlayer() != null;
    }

    //function: FindFarmPlotUnderPlayer
    //purpose: This function finds the farm plot that the player is currently standing on, if any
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

    //function: OnDrawGizmosSelected
    //purpose: This function draws gizmos in the editor to visualize the detection radius
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );
    }
}
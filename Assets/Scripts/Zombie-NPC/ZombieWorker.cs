/***************************************************************
*file: ZombieWorker.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls the behavior of cured zombie
*workers. It assigns worker tasks, moves workers to stations or
*farm plots, performs assigned jobs, stores completed items, and
*returns workers home when their storage is full.
*
****************************************************************/
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ZombieWorker : MonoBehaviour
{
    public enum WorkerTask { None, Crafting, Cooking, Farming }

    [Header("Scene")]
    [SerializeField] private string homeBaseSceneName = "BaseScene";

    [Header("Worker")]
    [SerializeField] private int storageCapacity = 3;
    [SerializeField] private float workInterval = 5f;
    [SerializeField] private float arrivalDistance = .3f;
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Tags")]
    [SerializeField] private string craftingStationTag = "CraftingStation";
    [SerializeField] private string cookingStationTag = "CookingStation";
    [SerializeField] private string farmPlotTag = "FarmPlot";

    private Collider2D workArea;
    private WorkerTask currentTask;
    private readonly List<HotbarItem> storedItems = new();

    
    private Rigidbody2D rb;
    private ResourceItemManager resourceManager;
    private Transform workTarget;
    private FarmPlot targetFarmPlot;

    private float nextWorkTime;
    private bool movingToWork;

    public WorkerTask CurrentTask => currentTask;
    public int StoredItemCount => storedItems.Count;
    public bool HasStoredItems => storedItems.Count > 0;

    private bool AtHomeBase =>
        SceneManager.GetActiveScene().name == homeBaseSceneName;

    private CuredZombieReturnHome returnHome;

    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        resourceManager = FindAnyObjectByType<ResourceItemManager>();
        returnHome = GetComponent<CuredZombieReturnHome>();
    }

    private void Update()
    {
        if (!AtHomeBase)
            return;

        if (returnHome != null &&
            (returnHome.IsReturningToHouse ||
            returnHome.IsInsideHouse))
        {
            return;
        }

        if (currentTask == WorkerTask.None)
            return;

        if (storedItems.Count >= storageCapacity)
        {
            FinishTaskAndReturnHome();
            return;
        }

        if (workTarget == null)
        {
            if (TryFindWorkTarget())
                movingToWork = true;

            return;
        }

        if (movingToWork ||
            Time.time < nextWorkTime)
        {
            return;
        }

        nextWorkTime =
            Time.time + workInterval;

        PerformAssignedTask();
    }

    private void FixedUpdate()
    {
        if (movingToWork &&
            workTarget != null)
        {
            MoveToWork();
        }
    }

    private void MoveToWork()
    {
        MoveTo(workTarget.position);

        bool insideWorkArea =
            workArea != null &&
            workArea.OverlapPoint(transform.position);

        bool closeEnough =
            Vector2.Distance(
                transform.position,
                workTarget.position
            ) <= arrivalDistance;

        if (insideWorkArea || closeEnough)
        {
            movingToWork = false;
            nextWorkTime = Time.time;
            PerformAssignedTask();
        }
    }

    private void MoveTo(Vector2 destination)
    {
        Vector2 position = Vector2.MoveTowards(
            rb != null ? rb.position : (Vector2)transform.position,
            destination,
            moveSpeed * Time.fixedDeltaTime
        );

        if (rb != null)
            rb.MovePosition(position);
        else
            transform.position = position;
    }

    public void SetTask(WorkerTask task)
    {
        if (!AtHomeBase)
            return;

        currentTask = task;
        workTarget = null;
        targetFarmPlot = null;
        movingToWork = false;
        nextWorkTime = Time.time;

        Debug.Log($"{name} received task: {task}");

        if (TryFindWorkTarget())
            movingToWork = true;
    }

    public void StopWorking()
    {
        currentTask = WorkerTask.None;
        workTarget = null;
        movingToWork = false;
    }

    private void PerformAssignedTask()
    {
        switch (currentTask)
        {
            case WorkerTask.Crafting:
                TryCraftOneItem();
                break;

            case WorkerTask.Cooking:
                TryCookOneItem();
                break;

            case WorkerTask.Farming:
                TryFarmOnePlot();
                break;
        }
    }

    private void FinishTaskAndReturnHome()
    {
        if (returnHome == null)
            return;

        currentTask = WorkerTask.None;
        workTarget = null;
        movingToWork = false;

        returnHome.ReturnToHouse();
    }

    public void ResumeWorkAfterLeavingHouse()
    {
        if (currentTask == WorkerTask.None)
            return;

        workTarget = null;
        targetFarmPlot = null;
        movingToWork = false;
        nextWorkTime = Time.time;

        Debug.Log(
            $"{name} is resuming work."
        );
    }

    private bool TryCraftOneItem()
    {
        foreach (BlueprintButton blueprint in FindObjectsByType<BlueprintButton>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (blueprint == null || blueprint.craftableItem == null)
                continue;

            CraftableItem item = blueprint.craftableItem;

            if (!HasCraftingComponents(item))
                continue;

            foreach (CraftingComponent component in item.components)
            {
                ResourceItem resource =
                    resourceManager.GetResourceItemByName(
                        component.item.itemName);

                resource.quantity -= component.quantity;
            }

            resourceManager.doUpdateDisplay = true;
            storedItems.Add(item);

            Debug.Log($"{name} crafted {item.itemName}.");

            return true;
        }

        Debug.Log($"{name} could not find a craftable item.");
        return false;
    }

    private bool HasCraftingComponents(CraftableItem item)
    {
        if (resourceManager == null)
            return false;

        foreach (CraftingComponent component in item.components)
        {
            if (component.item == null)
                return false;

            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    component.item.itemName);

            if (resource == null ||
                resource.quantity < component.quantity)
                return false;
        }

        return true;
    }

    private bool TryCookOneItem()
    {
        foreach (RecipeButton recipe in FindObjectsByType<RecipeButton>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (recipe == null || recipe.consumableItem == null)
                continue;

            ConsumableItem item = recipe.consumableItem;

            if (!HasRecipeIngredients(item))
                continue;

            foreach (RecipeIngredient ingredient in item.recipe)
            {
                ResourceItem resource =
                    resourceManager.GetResourceItemByName(
                        ingredient.item.itemName);

                resource.quantity -= ingredient.quantity;
            }

            resourceManager.doUpdateDisplay = true;
            storedItems.Add(item);

            Debug.Log($"{name} cooked {item.itemName}.");

            return true;
        }

        Debug.Log($"{name} could not find a cookable recipe.");
        return false;
    }

    private bool HasRecipeIngredients(ConsumableItem item)
    {
        if (resourceManager == null)
            return false;

        foreach (RecipeIngredient ingredient in item.recipe)
        {
            if (ingredient.item == null)
                return false;

            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    ingredient.item.itemName);

            if (resource == null ||
                resource.quantity < ingredient.quantity)
                return false;
        }

        return true;
    }

    private bool TryFarmOnePlot()
    {
        if (resourceManager == null)
            return false;

        foreach (FarmPlot plot in FindObjectsByType<FarmPlot>(
            FindObjectsSortMode.None))
        {
            if (plot.IsGrown &&
                plot.TryHarvest(resourceManager))
            {
                Debug.Log($"{name} harvested a farm plot.");
                return true;
            }

            if (!plot.IsPlanted)
            {
                List<FarmCropRecipe> recipes =
                    plot.GetAvailableCropRecipes();

                if (recipes.Count > 0 &&
                    plot.TryPlant(recipes[0], resourceManager))
                {
                    Debug.Log($"{name} planted {recipes[0].cropName}.");
                    return true;
                }
            }
        }

        Debug.Log($"{name} could not find a farming task.");
        return false;
    }

    private bool TryFindWorkTarget()
    {
        workTarget = null;
        targetFarmPlot = null;
        workArea = null;

        if (currentTask == WorkerTask.Crafting)
            workTarget = FindClosestObject(craftingStationTag);

        if (currentTask == WorkerTask.Cooking)
            workTarget = FindClosestObject(cookingStationTag);

        if (currentTask == WorkerTask.Farming)
        {
            targetFarmPlot = FindClosestFarmPlot();

            if (targetFarmPlot != null)
                workTarget = targetFarmPlot.transform;
        }

        if (workTarget == null)
        {
            Debug.Log($"{name} could not find a {currentTask} location.");
            return false;
        }

        Debug.Log($"{name} found work target: {workTarget.name}");
        return true;
    }

    private Transform FindClosestObject(string tag)
    {
        GameObject[] objects =
            GameObject.FindGameObjectsWithTag(tag);

        Transform closest = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject obj in objects)
        {
            float distance =
                Vector2.Distance(
                    transform.position,
                    obj.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = obj.transform;

                workArea =
                    obj.GetComponentInChildren<Collider2D>();
            }
        }

        return closest;
    }

    private FarmPlot FindClosestFarmPlot()
    {
        GameObject[] objects =
            GameObject.FindGameObjectsWithTag(farmPlotTag);

        FarmPlot closest = null;
        float distance = Mathf.Infinity;

        foreach (GameObject obj in objects)
        {
            FarmPlot plot = obj.GetComponentInParent<FarmPlot>();

            if (plot == null)
                continue;

            float currentDistance =
                Vector2.Distance(transform.position, plot.transform.position);

            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = plot;
            }
        }

        return closest;
    }

    public bool RetrieveStoredItems(HotbarManager playerHotbar)
    {
        if (playerHotbar == null || storedItems.Count == 0)
            return false;

        PlaceableInventoryManager placeableInventory =
            FindAnyObjectByType<PlaceableInventoryManager>();

        List<HotbarItem> retrieved = new();

        foreach (HotbarItem item in storedItems)
        {
            if (item is PlaceableItem placeable)
            {
                if (placeableInventory == null)
                    continue;

                placeableInventory.addQuantity(placeable, 1);
                retrieved.Add(item);
            }
            else if (HasEmptyHotbarSlot(playerHotbar))
            {
                playerHotbar.addItemInNextAvailableSlot(item);
                retrieved.Add(item);
            }
        }

        foreach (HotbarItem item in retrieved)
            storedItems.Remove(item);

        if (storedItems.Count == 0)
            StopWorking();

        Debug.Log($"Player retrieved {retrieved.Count} item(s) from {name}.");
        return retrieved.Count > 0;
    }

    private bool HasEmptyHotbarSlot(HotbarManager hotbar)
    {
        foreach (HotbarItem item in hotbar.hotbarItems)
            if (item == null)
                return true;

        return false;
    }
}
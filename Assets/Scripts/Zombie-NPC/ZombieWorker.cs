/***************************************************************
*file: ZombieWorker.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls cured zombie workers. It assigns
*work tasks, moves workers to crafting, cooking, or farming areas,
*stores completed items, and allows the player to retrieve those
*items from the worker.
*
****************************************************************/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ZombieWorker : MonoBehaviour
{
    public enum WorkerTask
    {
        None,
        Crafting,
        Cooking,
        Farming
    }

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
    private readonly List<HotbarItem> storedItems =
        new();

    private Rigidbody2D rb;
    private ResourceItemManager resourceManager;
    private Transform workTarget;
    private FarmPlot targetFarmPlot;

    private float nextWorkTime;
    private bool movingToWork;

    //property: CurrentTask
    //purpose: this property returns the task currently assigned to the zombie worker
    public WorkerTask CurrentTask => currentTask;

    //property: StoredItemCount
    //purpose: this property returns the number of items currently stored by the zombie worker
    public int StoredItemCount => storedItems.Count;

    //property: HasStoredItems
    //purpose: this property returns true when the zombie worker has stored items
    public bool HasStoredItems => storedItems.Count > 0;

    //property: AtHomeBase
    //purpose: this property returns true when the active scene is the configured home base scene
    private bool AtHomeBase =>
        SceneManager.GetActiveScene().name == homeBaseSceneName;

    private CuredZombieReturnHome returnHome;

    //function: Awake
    //purpose: this function finds and stores references to the worker's Rigidbody2D,
    //resource manager, and cured zombie return-home component
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        resourceManager =
            FindAnyObjectByType<ResourceItemManager>();
        returnHome =
            GetComponent<CuredZombieReturnHome>();
    }

    //function: Update
    //purpose: this function manages the worker's assigned task while the worker is at the home base
    private void Update()
    {
        if (!AtHomeBase)
        {
            return;
        }

        if (returnHome != null &&
            (returnHome.IsReturningToHouse ||
             returnHome.IsInsideHouse))
        {
            return;
        }

        if (currentTask == WorkerTask.None)
        {
            return;
        }

        if (storedItems.Count >= storageCapacity)
        {
            FinishTaskAndReturnHome();
            return;
        }

        if (workTarget == null)
        {
            if (TryFindWorkTarget())
            {
                movingToWork = true;
            }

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

    //function: FixedUpdate
    //purpose: this function moves the worker toward the assigned work target during the physics update
    private void FixedUpdate()
    {
        if (movingToWork &&
            workTarget != null)
        {
            MoveToWork();
        }
    }

    //function: MoveToWork
    //purpose: this function moves the worker toward the work target and starts the assigned task
    //when the worker reaches the destination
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

        if (insideWorkArea ||
            closeEnough)
        {
            movingToWork = false;
            nextWorkTime = Time.time;
            PerformAssignedTask();
        }
    }

    //function: MoveTo
    //purpose: this function moves the worker toward a specified destination using the Rigidbody2D
    //or Transform component
    private void MoveTo(Vector2 destination)
    {
        Vector2 position =
            Vector2.MoveTowards(
                rb != null
                    ? rb.position
                    : (Vector2)transform.position,
                destination,
                moveSpeed * Time.fixedDeltaTime
            );

        if (rb != null)
        {
            rb.MovePosition(position);
        }
        else
        {
            transform.position = position;
        }
    }

    //function: SetTask
    //purpose: this function assigns a task to the zombie worker and searches for an appropriate work target
    public void SetTask(WorkerTask task)
    {
        if (!AtHomeBase)
        {
            return;
        }

        currentTask = task;
        workTarget = null;
        targetFarmPlot = null;
        movingToWork = false;
        nextWorkTime = Time.time;

        Debug.Log(
            $"{name} received task: {task}"
        );

        if (TryFindWorkTarget())
        {
            movingToWork = true;
        }
    }

    //function: StopWorking
    //purpose: this function stops the zombie worker's current task and clears its work target
    public void StopWorking()
    {
        currentTask = WorkerTask.None;
        workTarget = null;
        movingToWork = false;
    }

    //function: PerformAssignedTask
    //purpose: this function performs the task currently assigned to the zombie worker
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

    //function: FinishTaskAndReturnHome
    //purpose: this function stops the worker's task and sends the zombie worker back to its house
    private void FinishTaskAndReturnHome()
    {
        if (returnHome == null)
        {
            return;
        }

        currentTask = WorkerTask.None;
        workTarget = null;
        movingToWork = false;

        returnHome.ReturnToHouse();
    }

    //function: ResumeWorkAfterLeavingHouse
    //purpose: this function resets the worker's work target and allows the zombie worker to resume its assigned task
    public void ResumeWorkAfterLeavingHouse()
    {
        if (currentTask == WorkerTask.None)
        {
            return;
        }

        workTarget = null;
        targetFarmPlot = null;
        movingToWork = false;
        nextWorkTime = Time.time;

        Debug.Log(
            $"{name} is resuming work."
        );
    }

    //function: TryCraftOneItem
    //purpose: this function searches for a craftable item, consumes the required resources,
    //and stores the crafted item
    private bool TryCraftOneItem()
    {
        foreach (BlueprintButton blueprint in
            FindObjectsByType<BlueprintButton>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
        {
            if (blueprint == null ||
                blueprint.craftableItem == null)
            {
                continue;
            }

            CraftableItem item =
                blueprint.craftableItem;

            if (!HasCraftingComponents(item))
            {
                continue;
            }

            foreach (CraftingComponent component in item.components)
            {
                ResourceItem resource =
                    resourceManager.GetResourceItemByName(
                        component.item.itemName
                    );

                resource.quantity -=
                    component.quantity;
            }

            resourceManager.doUpdateDisplay = true;
            storedItems.Add(item);

            Debug.Log(
                $"{name} crafted {item.itemName}."
            );

            return true;
        }

        Debug.Log(
            $"{name} could not find a craftable item."
        );

        return false;
    }

    //function: HasCraftingComponents
    //purpose: this function checks whether the resource manager contains enough resources
    //to craft the specified item
    private bool HasCraftingComponents(
        CraftableItem item)
    {
        if (resourceManager == null)
        {
            return false;
        }

        foreach (CraftingComponent component in item.components)
        {
            if (component.item == null)
            {
                return false;
            }

            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    component.item.itemName
                );

            if (resource == null ||
                resource.quantity < component.quantity)
            {
                return false;
            }
        }

        return true;
    }

    //function: TryCookOneItem
    //purpose: this function searches for a cookable recipe, consumes the required ingredients,
    //and stores the cooked item
    private bool TryCookOneItem()
    {
        foreach (RecipeButton recipe in
            FindObjectsByType<RecipeButton>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None))
        {
            if (recipe == null ||
                recipe.consumableItem == null)
            {
                continue;
            }

            ConsumableItem item =
                recipe.consumableItem;

            if (!HasRecipeIngredients(item))
            {
                continue;
            }

            foreach (RecipeIngredient ingredient in item.recipe)
            {
                ResourceItem resource =
                    resourceManager.GetResourceItemByName(
                        ingredient.item.itemName
                    );

                resource.quantity -=
                    ingredient.quantity;
            }

            resourceManager.doUpdateDisplay = true;
            storedItems.Add(item);

            Debug.Log(
                $"{name} cooked {item.itemName}."
            );

            return true;
        }

        Debug.Log(
            $"{name} could not find a cookable recipe."
        );

        return false;
    }

    //function: HasRecipeIngredients
    //purpose: this function checks whether the resource manager contains enough ingredients
    //to prepare the specified consumable item
    private bool HasRecipeIngredients(
        ConsumableItem item)
    {
        if (resourceManager == null)
        {
            return false;
        }

        foreach (RecipeIngredient ingredient in item.recipe)
        {
            if (ingredient.item == null)
            {
                return false;
            }

            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    ingredient.item.itemName
                );

            if (resource == null ||
                resource.quantity < ingredient.quantity)
            {
                return false;
            }
        }

        return true;
    }

    //function: TryFarmOnePlot
    //purpose: this function searches for a grown farm plot to harvest or an empty plot to plant
    private bool TryFarmOnePlot()
    {
        if (resourceManager == null)
        {
            return false;
        }

        foreach (FarmPlot plot in
            FindObjectsByType<FarmPlot>(
                FindObjectsSortMode.None))
        {
            if (plot.IsGrown &&
                plot.TryHarvest(resourceManager))
            {
                Debug.Log(
                    $"{name} harvested a farm plot."
                );

                return true;
            }

            if (!plot.IsPlanted)
            {
                List<FarmCropRecipe> recipes =
                    plot.GetAvailableCropRecipes();

                if (recipes.Count > 0 &&
                    plot.TryPlant(
                        recipes[0],
                        resourceManager))
                {
                    Debug.Log(
                        $"{name} planted {recipes[0].cropName}."
                    );

                    return true;
                }
            }
        }

        Debug.Log(
            $"{name} could not find a farming task."
        );

        return false;
    }

    //function: TryFindWorkTarget
    //purpose: this function searches for the closest work location that matches the worker's assigned task
    private bool TryFindWorkTarget()
    {
        workTarget = null;
        targetFarmPlot = null;
        workArea = null;

        if (currentTask == WorkerTask.Crafting)
        {
            workTarget =
                FindClosestObject(
                    craftingStationTag
                );
        }

        if (currentTask == WorkerTask.Cooking)
        {
            workTarget =
                FindClosestObject(
                    cookingStationTag
                );
        }

        if (currentTask == WorkerTask.Farming)
        {
            targetFarmPlot =
                FindClosestFarmPlot();

            if (targetFarmPlot != null)
            {
                workTarget =
                    targetFarmPlot.transform;
            }
        }

        if (workTarget == null)
        {
            Debug.Log(
                $"{name} could not find a {currentTask} location."
            );

            return false;
        }

        Debug.Log(
            $"{name} found work target: {workTarget.name}"
        );

        return true;
    }

    //function: FindClosestObject
    //purpose: this function searches for the closest GameObject with the specified tag
    //and stores its work area collider
    private Transform FindClosestObject(
        string tag)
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

    //function: FindClosestFarmPlot
    //purpose: this function searches for the closest farm plot assigned to the configured farm plot tag
    private FarmPlot FindClosestFarmPlot()
    {
        GameObject[] objects =
            GameObject.FindGameObjectsWithTag(
                farmPlotTag
            );

        FarmPlot closest = null;
        float distance = Mathf.Infinity;

        foreach (GameObject obj in objects)
        {
            FarmPlot plot =
                obj.GetComponentInParent<FarmPlot>();

            if (plot == null)
            {
                continue;
            }

            float currentDistance =
                Vector2.Distance(
                    transform.position,
                    plot.transform.position
                );

            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = plot;
            }
        }

        return closest;
    }

    //function: RetrieveStoredItems
    //purpose: this function transfers the zombie worker's stored items to the player's placeable inventory
    //or the next available hotbar slot
    public bool RetrieveStoredItems(
        HotbarManager playerHotbar)
    {
        if (playerHotbar == null ||
            storedItems.Count == 0)
        {
            return false;
        }

        PlaceableInventoryManager placeableInventory =
            FindAnyObjectByType<PlaceableInventoryManager>();

        List<HotbarItem> retrieved =
            new();

        foreach (HotbarItem item in storedItems)
        {
            if (item is PlaceableItem placeable)
            {
                if (placeableInventory == null)
                {
                    continue;
                }

                placeableInventory.addQuantity(
                    placeable,
                    1
                );

                retrieved.Add(item);
            }
            else if (HasEmptyHotbarSlot(playerHotbar))
            {
                playerHotbar.addItemInNextAvailableSlot(item);
                retrieved.Add(item);
            }
        }

        foreach (HotbarItem item in retrieved)
        {
            storedItems.Remove(item);
        }

        if (storedItems.Count == 0)
        {
            StopWorking();
        }

        Debug.Log(
            $"Player retrieved {retrieved.Count} item(s) from {name}."
        );

        return retrieved.Count > 0;
    }

    //function: HasEmptyHotbarSlot
    //purpose: this function checks whether the player's hotbar contains an empty slot
    private bool HasEmptyHotbarSlot(
        HotbarManager hotbar)
    {
        foreach (HotbarItem item in hotbar.hotbarItems)
        {
            if (item == null)
            {
                return true;
            }
        }

        return false;
    }
}
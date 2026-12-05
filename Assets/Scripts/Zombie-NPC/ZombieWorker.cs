using System.Collections.Generic;
using UnityEngine;

public class ZombieWorker : MonoBehaviour
{
    public enum WorkerTask
    {
        None,
        Crafting,
        Cooking,
        Farming
    }

    [Header("Worker Settings")]
    [SerializeField] private int storageCapacity = 3;
    [SerializeField] private float workInterval = 5f;
    [SerializeField] private float arrivalDistance = 0.3f;
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Work Tags")]
    [SerializeField] private string craftingStationTag =
        "CraftingStation";

    [SerializeField] private string cookingStationTag =
        "CookingStation";

    [SerializeField] private string farmPlotTag =
        "FarmPlot";

    [Header("Zombie Home")]
    [SerializeField] private string homePointTag =
        "ZombieHome";

    [SerializeField] private float homeArrivalDistance =
        0.3f;

    private Transform homeTarget;
    private bool returningHome;
    private bool insideHome;

    private Rigidbody2D rb;
    private Transform workTarget;
    private FarmPlot targetFarmPlot;
    private bool movingToWork;


    private WorkerTask currentTask =
        WorkerTask.None;

    private readonly List<HotbarItem> storedItems =
        new List<HotbarItem>();

    private ResourceItemManager resourceManager;
    private float nextWorkTime;

    public WorkerTask CurrentTask
    {
        get { return currentTask; }
    }

    public int StoredItemCount
    {
        get { return storedItems.Count; }
    }

    public bool HasStoredItems
    {
        get { return storedItems.Count > 0; }
    }

    private void Awake()
    {
        resourceManager =
            FindAnyObjectByType<ResourceItemManager>();

        rb = GetComponent<Rigidbody2D>();

    }

    private void Update()
    {
        DayNightCycle dayNight =
            FindAnyObjectByType<DayNightCycle>();

        if (dayNight != null)
        {
            if (dayNight.IsNight)
            {
                if (!returningHome && !insideHome)
                {
                    ReturnHomeForNight();
                }

                return;
            }

            if (insideHome)
            {
                LeaveHome();
            }
        }

        if (returningHome || insideHome)
            return;

        if (currentTask == WorkerTask.None)
            return;

        if (storedItems.Count >= storageCapacity)
        {
            FinishTaskAndReturnHome();
            return;
        }

        if (workTarget == null)
        {
            if (!TryFindWorkTarget())
                return;

            movingToWork = true;
            return;
        }

        if (movingToWork)
            return;

        if (Time.time < nextWorkTime)
            return;

        nextWorkTime =
            Time.time + workInterval;

        PerformAssignedTask();
    }

    private void FixedUpdate()
    {
        if (returningHome &&
            homeTarget != null)
        {
            Vector2 homePosition =
                Vector2.MoveTowards(
                    transform.position,
                    homeTarget.position,
                    moveSpeed * Time.fixedDeltaTime
                );

            if (rb != null)
            {
                rb.MovePosition(homePosition);
            }
            else
            {
                transform.position = homePosition;
            }

            float homeDistance =
                Vector2.Distance(
                    transform.position,
                    homeTarget.position
                );

            if (homeDistance <= homeArrivalDistance)
            {
                GoInsideHouse();
            }

            return;
        }

        if (!movingToWork ||
            workTarget == null)
        {
            return;
        }

        Vector2 currentPosition =
            transform.position;

        Vector2 targetPosition =
            workTarget.position;

        Vector2 workPosition =
            Vector2.MoveTowards(
                currentPosition,
                targetPosition,
                moveSpeed * Time.fixedDeltaTime
            );

        if (rb != null)
        {
            rb.MovePosition(workPosition);
        }
        else
        {
            transform.position = workPosition;
        }

        float workDistance =
            Vector2.Distance(
                transform.position,
                targetPosition
            );

        if (workDistance <= arrivalDistance)
        {
            movingToWork = false;
            nextWorkTime = Time.time;

            PerformAssignedTask();
        }
    }

    public void SetTask(WorkerTask task)
    {
        currentTask = task;
        nextWorkTime = Time.time;

        workTarget = null;
        targetFarmPlot = null;
        movingToWork = false;

        Debug.Log(
            gameObject.name +
            " received task: " +
            currentTask
        );

        TryFindWorkTarget();

        if (workTarget != null)
        {
            movingToWork = true;
        }
    }

    public void StopWorking()
    {
        currentTask = WorkerTask.None;

        Debug.Log(
            gameObject.name +
            " stopped working."
        );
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

    private bool TryCraftOneItem()
    {
        BlueprintButton[] blueprints =
            FindObjectsByType<BlueprintButton>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (
            BlueprintButton blueprint
            in blueprints
        )
        {
            if (blueprint == null ||
                blueprint.craftableItem == null)
            {
                continue;
            }

            CraftableItem item =
                blueprint.craftableItem;

            if (!HasCraftingComponents(item))
                continue;

            ConsumeCraftingComponents(item);

            storedItems.Add(item);

            Debug.Log(
                gameObject.name +
                " crafted and stored: " +
                item.itemName +
                " (" +
                storedItems.Count +
                "/" +
                storageCapacity +
                ")"
            );

            if (storedItems.Count >= storageCapacity)
            {
                Debug.Log(
                    gameObject.name +
                    " has finished storing three items."
                );
            }

            return true;
        }

        Debug.Log(
            gameObject.name +
            " could not find a craftable item."
        );

        return false;
    }

    private bool HasCraftingComponents(
        CraftableItem item
    )
    {
        if (resourceManager == null)
            return false;

        foreach (
            CraftingComponent component
            in item.components
        )
        {
            if (component.item == null)
                return false;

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

    private void ConsumeCraftingComponents(
        CraftableItem item
    )
    {
        foreach (
            CraftingComponent component
            in item.components
        )
        {
            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    component.item.itemName
                );

            resource.quantity -= component.quantity;
        }

        resourceManager.doUpdateDisplay = true;
    }

    private bool TryCookOneItem()
    {
        RecipeButton[] recipes =
            FindObjectsByType<RecipeButton>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (
            RecipeButton recipeButton
            in recipes
        )
        {
            if (recipeButton == null ||
                recipeButton.consumableItem == null)
            {
                continue;
            }

            ConsumableItem item =
                recipeButton.consumableItem;

            if (!HasRecipeIngredients(item))
                continue;

            ConsumeRecipeIngredients(item);

            storedItems.Add(item);

            Debug.Log(
                gameObject.name +
                " cooked and stored: " +
                item.itemName +
                " (" +
                storedItems.Count +
                "/" +
                storageCapacity +
                ")"
            );

            if (storedItems.Count >= storageCapacity)
            {
                Debug.Log(
                    gameObject.name +
                    " has finished storing three items."
                );
            }

            return true;
        }

        Debug.Log(
            gameObject.name +
            " could not find a cookable recipe."
        );

        return false;
    }

    private bool HasRecipeIngredients(
        ConsumableItem item
    )
    {
        if (resourceManager == null)
            return false;

        foreach (
            RecipeIngredient ingredient
            in item.recipe
        )
        {
            if (ingredient.item == null)
                return false;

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

    private void ConsumeRecipeIngredients(
        ConsumableItem item
    )
    {
        foreach (
            RecipeIngredient ingredient
            in item.recipe
        )
        {
            ResourceItem resource =
                resourceManager.GetResourceItemByName(
                    ingredient.item.itemName
                );

            resource.quantity -= ingredient.quantity;
        }

        resourceManager.doUpdateDisplay = true;
    }

    private bool TryFarmOnePlot()
    {
        if (resourceManager == null)
            return false;

        FarmPlot[] plots =
            FindObjectsByType<FarmPlot>(
                FindObjectsSortMode.None
            );

        foreach (FarmPlot plot in plots)
        {
            if (plot.IsGrown)
            {
                // The current FarmPlot script deposits
                // harvested crops directly into resources.
                if (plot.TryHarvest(resourceManager))
                {
                    Debug.Log(
                        gameObject.name +
                        " harvested a farm plot."
                    );

                    return true;
                }
            }

            if (!plot.IsPlanted)
            {
                List<FarmCropRecipe> recipes =
                    plot.GetAvailableCropRecipes();

                if (recipes.Count > 0)
                {
                    if (plot.TryPlant(
                        recipes[0],
                        resourceManager
                    ))
                    {
                        Debug.Log(
                            gameObject.name +
                            " planted " +
                            recipes[0].cropName +
                            "."
                        );

                        return true;
                    }
                }
            }
        }

        Debug.Log(
            gameObject.name +
            " could not find a farming task."
        );

        return false;
    }

    public bool RetrieveStoredItems(
        HotbarManager playerHotbar
    )
    {
        if (playerHotbar == null)
        {
            Debug.LogError(
                "ZombieWorker could not find the player's HotbarManager."
            );

            return false;
        }

        if (storedItems.Count == 0)
        {
            Debug.Log(
                gameObject.name +
                " has no stored items."
            );

            return false;
        }

        PlaceableInventoryManager placeableInventory =
            FindAnyObjectByType<
                PlaceableInventoryManager
            >();

        List<HotbarItem> retrievedItems =
            new List<HotbarItem>();

        foreach (HotbarItem item in storedItems)
        {
            if (item is PlaceableItem placeableItem)
            {
                if (placeableInventory == null)
                {
                    Debug.LogError(
                        "PlaceableInventoryManager was not found."
                    );

                    continue;
                }

                placeableInventory.addQuantity(
                    placeableItem,
                    1
                );

                retrievedItems.Add(item);
            }
            else
            {
                if (!HasEmptyHotbarSlot(playerHotbar))
                {
                    Debug.LogWarning(
                        "The player's hotbar is full."
                    );

                    break;
                }

                playerHotbar.addItemInNextAvailableSlot(
                    item
                );

                retrievedItems.Add(item);
            }
        }

        foreach (HotbarItem item in retrievedItems)
        {
            storedItems.Remove(item);
        }

        Debug.Log(
            "Player retrieved " +
            retrievedItems.Count +
            " item(s) from " +
            gameObject.name
        );

        if (storedItems.Count == 0)
        {
            StopWorking();
        }

        return retrievedItems.Count > 0;
    }

    private bool HasEmptyHotbarSlot(
        HotbarManager playerHotbar
    )
    {
        foreach (
            HotbarItem item
            in playerHotbar.hotbarItems
        )
        {
            if (item == null)
                return true;
        }

        return false;
    }

    private FarmPlot FindClosestFarmPlot()
    {
        GameObject[] plotObjects =
            GameObject.FindGameObjectsWithTag(
                farmPlotTag
            );

        FarmPlot closestPlot = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject plotObject in plotObjects)
        {
            FarmPlot plot =
                plotObject.GetComponentInParent<FarmPlot>();

            if (plot == null)
                continue;

            float distance =
                Vector2.Distance(
                    transform.position,
                    plot.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlot = plot;
            }
        }

        return closestPlot;
    }

    private Transform FindStation(string tag)
    {
        GameObject[] stations =
            GameObject.FindGameObjectsWithTag(tag);

        if (stations.Length == 0)
        {
            Debug.LogWarning(
                "No station with tag '" +
                tag +
                "' was found."
            );

            return null;
        }

        Transform closestStation = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject station in stations)
        {
            float distance =
                Vector2.Distance(
                    transform.position,
                    station.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestStation = station.transform;
            }
        }

        return closestStation;
    }

    private bool TryFindWorkTarget()
    {
        workTarget = null;
        targetFarmPlot = null;

        if (currentTask == WorkerTask.Crafting)
        {
            workTarget =
                FindStation(craftingStationTag);
        }
        else if (currentTask == WorkerTask.Cooking)
        {
            workTarget =
                FindStation(cookingStationTag);
        }
        else if (currentTask == WorkerTask.Farming)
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
                gameObject.name +
                " is still looking for a " +
                currentTask +
                " location."
            );

            return false;
        }

        Debug.Log(
            gameObject.name +
            " found work target: " +
            workTarget.name
        );

        return true;
    }

    private void FinishTaskAndReturnHome()
    {
        if (returningHome || insideHome)
            return;

        Debug.Log(
            gameObject.name +
            " finished the task and is returning home."
        );

        ReturnHomeForNight();
    }

    private void GoInsideHouse()
    {
        returningHome = false;
        insideHome = true;

        SpriteRenderer[] renderers =
            GetComponentsInChildren<SpriteRenderer>(
                true
            );

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = false;
        }

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>(
                true
            );

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }

        Debug.Log(
            gameObject.name +
            " went inside the house."
        );
    }

    public void ReturnHomeForNight()
    {
        currentTask = WorkerTask.None;
        movingToWork = false;
        workTarget = null;

        GameObject homePoint =
            GameObject.FindGameObjectWithTag(
                homePointTag
            );

        if (homePoint == null)
        {
            Debug.LogError(
                "No object tagged '" +
                homePointTag +
                "' was found."
            );

            return;
        }

        homeTarget = homePoint.transform;
        returningHome = true;

        Debug.Log(
            gameObject.name +
            " is returning home for the night."
        );
    }

    private void LeaveHome()
    {
        if (homeTarget == null)
        {
            GameObject homePoint =
                GameObject.FindGameObjectWithTag(
                    homePointTag
                );

            if (homePoint == null)
                return;

            homeTarget = homePoint.transform;
        }

        transform.position =
            homeTarget.position;

        if (rb != null)
        {
            rb.position =
                homeTarget.position;

            rb.linearVelocity =
                Vector2.zero;
        }

        SpriteRenderer[] renderers =
            GetComponentsInChildren<SpriteRenderer>(
                true
            );

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = true;
        }

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>(
                true
            );

        foreach (Collider2D collider in colliders)
        {
            collider.enabled = true;
        }

        insideHome = false;

        Debug.Log(
            gameObject.name +
            " left the house."
        );
    }
}
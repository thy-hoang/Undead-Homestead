/***************************************************************
*file: ResourceDisplay.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program generates and displays the player's resource
*entries in a dynamically sized UI panel. It positions entries by
*row and column and refreshes the display when the inventory changes.
*
****************************************************************/
using UnityEngine;
using System.Linq;

public class ResourceDisplay : MonoBehaviour
{
    [SerializeField] private ResourceItemManager itemManager;
    [SerializeField] private ResourceEntryUI entryPrefab;

    [SerializeField] private bool rightAligned = true;

    private const float ENTRY_WIDTH = 128f;
    private const float ENTRY_HEIGHT = 64f;

    private const float ROW_SPACING = 10f;

    //function: Start
    //purpose: this function generates the initial resource display when the game begins

    void Start()
    {
        GenerateDisplay();
    }

    //function: GenerateDisplay
    //purpose: this function validates the required references, calculates the display size,
    //creates resource entry UI objects, and positions them according to their rows and columns

    void GenerateDisplay()
    {
        if (itemManager == null)
        {
            Debug.LogError(
                "ResourceDisplay has no Item Manager assigned."
            );
            return;
        }

        if (entryPrefab == null)
        {
            Debug.LogError(
                "ResourceDisplay has no Entry Prefab assigned."
            );
            return;
        }

        var items = itemManager.resourceItems;

        Debug.Log(
            "Generating " +
            itemManager.resourceItems.Count +
            " resource entries."
        );

        if (items.Count == 0)
            return;

        int maxColumn = items.Max(item => item.column);
        int maxRow = items.Max(item => item.row);
        int maxItemsInRow = items
            .GroupBy(item => item.row)
            .Max(group => group.Count());

        // Size the display to fit its contents
        RectTransform displayRect = GetComponent<RectTransform>();

        displayRect.sizeDelta = new Vector2(
            (maxColumn + 1) * ENTRY_WIDTH,
            (maxRow + 1) * ENTRY_HEIGHT + maxRow * ROW_SPACING
        );

        // Generate entries
        foreach (var item in items)
        {
            ResourceEntryUI entry = Instantiate(entryPrefab, transform);

            RectTransform entryRect = entry.GetComponent<RectTransform>();

            if (rightAligned)
            {
                entryRect.anchorMin = new Vector2(1, 1);
                entryRect.anchorMax = new Vector2(1, 1);
                entryRect.pivot = new Vector2(1, 1);

                entryRect.anchoredPosition = new Vector2(
                    -item.column * ENTRY_WIDTH,
                    -item.row * (ENTRY_HEIGHT + ROW_SPACING)
                );
            }
            else
            {
                entryRect.anchorMin = new Vector2(0, 1);
                entryRect.anchorMax = new Vector2(0, 1);
                entryRect.pivot = new Vector2(0, 1);

                entryRect.anchoredPosition = new Vector2(
                    item.column * ENTRY_WIDTH,
                    -item.row * (ENTRY_HEIGHT + ROW_SPACING)
                );
            }

            // count how many items precede this one in its row
            var rowItems = items
                .Where(x => x.row == item.row)
                .ToList();

            int index = rowItems.IndexOf(item);

            entry.Initialize(item);
        }
    }

    //function: refreshDisplay
    //purpose: this function removes the existing resource entries and generates the display again
    public void refreshDisplay()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        GenerateDisplay();
    }

    //function: Update
    //purpose: this function checks whether the resource display needs to be refreshed
    //and resets the display update request after refreshing
    void Update()
    {
        if (itemManager.doUpdateDisplay)
        {
            refreshDisplay();
            itemManager.doUpdateDisplay = false;
        }
    }
}
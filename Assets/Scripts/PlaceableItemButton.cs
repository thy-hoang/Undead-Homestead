using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlaceableItemButton :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [SerializeField] private PlaceableItem placeableItem;
    [SerializeField] private PlaceablePlacementController placementController;
    [SerializeField] private PlaceableInventoryManager inventoryManager;
    [SerializeField] private TMP_Text quantityText;

    [Header("Hover Outline")]
    [SerializeField] private Outline hoverOutline;
    [SerializeField] private Color hoverColor = Color.white;
    [SerializeField] private Vector2 outlineSize = new Vector2(2f, 2f);

    private bool canPlace;

   private void Awake()
    {
        if (hoverOutline == null)
            hoverOutline = GetComponent<Outline>();

        if (hoverOutline == null)
            hoverOutline = gameObject.AddComponent<Outline>();

        hoverOutline.effectColor = hoverColor;
        hoverOutline.effectDistance = new Vector2(5f, 5f);
        hoverOutline.useGraphicAlpha = false;
        hoverOutline.enabled = false;
    }

    private void Start()
    {
        if (inventoryManager == null)
            inventoryManager =
                FindAnyObjectByType<PlaceableInventoryManager>();

        if (inventoryManager != null)
            inventoryManager.InventoryChanged += RefreshDisplay;

        RefreshDisplay();

        Debug.Log(
            $"{name} started | " +
            $"Item: {placeableItem} | " +
            $"Can Place: {canPlace} | " +
            $"Controller: {placementController}"
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log(
            $"Hovered {name} | " +
            $"Can Place: {canPlace} | " +
            $"Outline: {hoverOutline}"
        );

        if (hoverOutline != null && canPlace)
            hoverOutline.enabled = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"Clicked {name}");

        if (!canPlace)
            return;

        if (placementController == null)
        {
            Debug.LogError($"{name} has no Placement Controller.");
            return;
        }

        placementController.PlaceItem(placeableItem);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverOutline != null)
            hoverOutline.enabled = false;
    }

    private void RefreshDisplay()
    {
        if (inventoryManager == null || placeableItem == null)
            return;

        int quantity =
            inventoryManager.GetQuantity(placeableItem);

        canPlace = quantity > 0;

        if (quantityText != null)
            quantityText.text = quantity.ToString();

        if (!canPlace && hoverOutline != null)
            hoverOutline.enabled = false;
    }

    private void OnDestroy()
    {
        if (inventoryManager != null)
            inventoryManager.InventoryChanged -= RefreshDisplay;
    }
}
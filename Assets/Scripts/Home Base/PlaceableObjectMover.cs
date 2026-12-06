/***************************************************************
*file: PlaceableObjectMover.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script manages the movement and placement of placeable 
objects in the game.
****************************************************************/
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlaceableObjectMover : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private Grid baseGrid;
    [SerializeField] private BaseGridManager gridManager;
    [SerializeField] private Camera mainCamera;

    [Header("Placement Settings")]
    [SerializeField] private Vector2Int gridSize = Vector2Int.one;
    [SerializeField] private bool canStore = true;
    [SerializeField] private GameObject selectionHighlight;
    [SerializeField] private PlaceableItem itemDefinition;
    [SerializeField]
    private PlaceableInventoryManager inventoryManager;

    private Collider2D objectCollider;
    private bool isSelected;

    private static PlaceableObjectMover currentlySelected;

    public bool IsSelected => isSelected;
    public static PlaceableObjectMover CurrentSelection =>
        currentlySelected;
    public PlaceableItem ItemDefinition =>
    itemDefinition;

    private Vector3Int bottomLeftCell;
    private bool isMoving;
    private bool hasReservation;

    public Vector2Int GridSize => gridSize;
    public bool CanStore => canStore;
    public bool IsMoving => isMoving;
    public Vector3Int BottomLeftCell => bottomLeftCell;

    // function: Awake
    // purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        objectCollider = GetComponent<Collider2D>();
        FindSceneReferences();
    }

    // function: OnEnable
    // purpose: This function is called when the script instance is enabled
    private void OnEnable()
    {
        FindSceneReferences();

        if (editMode != null)
            editMode.EditModeChanged += OnEditModeChanged;
    }

    // function: Start
    // purpose: This function is called before the first frame update
    private void Start()
    {
        FindSceneReferences();

        if (baseGrid == null || gridManager == null)
        {
            Debug.LogError(
                $"{gameObject.name} is missing grid references."
            );

            return;
        }

        bottomLeftCell = CalculateBottomLeftCell();

        hasReservation =
            gridManager.tryOccupyArea(
                bottomLeftCell,
                gridSize
            );
    }

    // function: OnDisable
    // purpose: This function is called when the script instance is disabled
    private void OnDisable()
    {
        if (editMode != null)
            editMode.EditModeChanged -= OnEditModeChanged;
    }

    // function: OnEditModeChanged
    // purpose: This function is called when the edit mode state changes
    private void OnEditModeChanged(bool editing)
    {
        if (!editing && isMoving)
        {
            if (!hasReservation)
            {
                hasReservation =
                    gridManager.tryOccupyArea(
                        bottomLeftCell,
                        gridSize
                    );
            }

            isMoving = false;
        }
    }

    // function: Update
    // purpose: This function is called every frame
    private void Update()
    {
        if (editMode == null ||
            !editMode.IsEditing ||
            mainCamera == null ||
            baseGrid == null ||
            gridManager == null)
        {
            return;
        }

        if (Mouse.current == null)
            return;

        Vector2 mouseScreenPosition =
            Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(
                new Vector3(
                    mouseScreenPosition.x,
                    mouseScreenPosition.y,
                    -mainCamera.transform.position.z
                )
            );

        mouseWorldPosition.z = 0f;

        if (isMoving)
        {
            MoveToMouse(mouseWorldPosition);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !IsPointerOverUI())
        {
            HandleClick(mouseWorldPosition);
        }
    }

    // function: MoveToMouse
    // purpose: This function moves the object to the mouse position if it is available
    private void MoveToMouse(Vector3 mouseWorldPosition)
    {
        Vector3Int candidateCell =
            CalculateBottomLeftCell(mouseWorldPosition);

        if (candidateCell == bottomLeftCell)
            return;

        if (!gridManager.IsAreaAvailable(
                candidateCell,
                gridSize))
        {
            return;
        }

        bottomLeftCell = candidateCell;

        transform.position =
            gridManager.AreaToWorld(
                bottomLeftCell,
                gridSize
            );
    }

    // function: HandleClick
    // purpose: This function handles mouse click events for selecting and moving the object
    private void HandleClick(Vector3 mouseWorldPosition)
    {
        if (!isMoving)
        {
            if (objectCollider != null &&
                objectCollider.OverlapPoint(mouseWorldPosition))
            {
                if (!isSelected)
                {
                    SelectObject();
                }
                else
                {
                    BeginMoving();
                }
            }

            return;
        }

        bool placed =
            gridManager.tryOccupyArea(
                bottomLeftCell,
                gridSize
            );

        if (placed)
        {
            hasReservation = true;
            isMoving = false;
        }
    }

    // function: CalculateBottomLeftCell
    // purpose: This function calculates the bottom-left cell of the object based on its position
    private Vector3Int CalculateBottomLeftCell()
    {
        Vector3 centerOffset =
            GetCenterOffset();

        return baseGrid.WorldToCell(
            transform.position - centerOffset
        );
    }

    // function: GetCenterOffset
    // purpose: This function calculates the center offset of the object based on its grid size
    private Vector3Int CalculateBottomLeftCell(
        Vector3 worldPosition)
    {
        Vector3 centerOffset =
            GetCenterOffset();

        return baseGrid.WorldToCell(
            worldPosition - centerOffset
        );
    }

    // function: GetCenterOffset
    // purpose: This function calculates the center offset of the object based on its grid size
    private Vector3 GetCenterOffset()
    {
        Vector3 cellSize = baseGrid.cellSize;

        return new Vector3(
            (gridSize.x - 1) * cellSize.x * 0.5f,
            (gridSize.y - 1) * cellSize.y * 0.5f,
            0f
        );
    }

    // function: IsPointerOverUI
    // purpose: This function checks if the mouse pointer is currently over a UI element
    private bool IsPointerOverUI()
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject();
    }

    // function: FindSceneReferences
    // purpose: This function finds and assigns references to necessary scene objects
    private void FindSceneReferences()
    {
        if (editMode == null)
            editMode = FindAnyObjectByType<BaseEditMode>();

        if (baseGrid == null)
            baseGrid = FindAnyObjectByType<Grid>();

        if (gridManager == null)
            gridManager = FindAnyObjectByType<BaseGridManager>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (inventoryManager == null)
        {
            inventoryManager =
                FindAnyObjectByType<PlaceableInventoryManager>();
        }
    }

    // function: SelectObject
    // purpose: This function selects the object and highlights it
    private void SelectObject()
    {
        if (currentlySelected != null &&
            currentlySelected != this)
        {
            currentlySelected.DeselectObject();
        }

        currentlySelected = this;
        isSelected = true;

        if (selectionHighlight != null)
            selectionHighlight.SetActive(true);
    }

    // function: DeselectObject
    // purpose: This function deselects the object and removes the highlight
    public void DeselectObject()
    {
        isSelected = false;

        if (currentlySelected == this)
            currentlySelected = null;

        if (selectionHighlight != null)
            selectionHighlight.SetActive(false);
    }

    // function: BeginMoving
    // purpose: This function initiates the moving state for the object
    private void BeginMoving()
    {
        if (hasReservation)
        {
            gridManager.releaseArea(
                bottomLeftCell,
                gridSize
            );

            hasReservation = false;
        }

        isMoving = true;
    }

    //function: StoreForTesting
    //purpose: This function stores the object back into the inventory for testing purposes
    public void StoreForTesting()
    {
        if (!canStore)
            return;

        if (hasReservation)
        {
            gridManager.releaseArea(
                bottomLeftCell,
                gridSize
            );

            hasReservation = false;
        }

        if (inventoryManager != null &&
            itemDefinition != null)
        {
            inventoryManager.AddItem(itemDefinition);
        }

        DeselectObject();
        Destroy(gameObject);
    }

    //function: ResetEditState
    //purpose: This function resets the edit state of the object, stopping any movement and deselecting it
    public void ResetEditState()
    {
        isMoving = false;

        if (currentlySelected == this)
        {
            DeselectObject();
            currentlySelected = null;
        }

        if (selectionHighlight != null)
            selectionHighlight.SetActive(false);
    }

    //function: SetItemDefinition
    //purpose: This function sets the definition for the placeable item
    public void SetItemDefinition(PlaceableItem item)
    {
        itemDefinition = item;
    }
}
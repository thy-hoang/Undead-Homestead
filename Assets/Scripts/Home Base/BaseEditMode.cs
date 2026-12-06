/***************************************************************
*file: BaseEditMode.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script manages the edit mode for the base building 
* feature in the game. It handles toggling between edit mode 
* and normal gameplay, enabling/disabling relevant components, 
* and adjusting camera settings accordingly.
****************************************************************/
using UnityEngine;

public class BaseEditMode : MonoBehaviour
{
    [SerializeField] private GameObject gridOverlay;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float editCameraSize = 8f;

    private float normalCameraSize;
    private bool editMode = false;

    public bool IsEditing => editMode;

    public event System.Action<bool> EditModeChanged;

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        editMode = false;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null && mainCamera.orthographic)
        {
            normalCameraSize = mainCamera.orthographicSize;
        }
    }

    //function: Start
    //purpose: This function is called before the first frame update
    private void Start()
    {
        applyEditModeState(false);
    }

    //function: toggleEditMode
    //purpose: This function toggles the edit mode state and applies the corresponding changes
    public void toggleEditMode()
    {
        editMode = !editMode;

        applyEditModeState(editMode);

        EditModeChanged?.Invoke(editMode);
    }

    //function: applyEditModeState
    //purpose: This function applies the edit mode state to the relevant components
    private void applyEditModeState(bool editing)
    {
        if (gridOverlay != null)
        {
            gridOverlay.SetActive(editing);
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = !editing;
        }

        if (playerObject != null)
        {
            playerObject.SetActive(!editing);
        }

        if (mainCamera != null && mainCamera.orthographic)
        {
            if (editing)
            {
                mainCamera.orthographicSize = editCameraSize;
            }
            else
            {
                mainCamera.orthographicSize = normalCameraSize;
            }
        }

        if (!editing)
        {
            resetAllPlaceableObjects();
        }
    }

    // function: resetAllPlaceableObjects
    // purpose: This function resets the edit state of all placeable objects in the scene
    private void resetAllPlaceableObjects()
    {
        PlaceableObjectMover[] movers =
            FindObjectsByType<PlaceableObjectMover>();

        foreach (PlaceableObjectMover mover in movers)
        {
            mover.ResetEditState();
        }
    }
}
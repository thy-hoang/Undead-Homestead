/***************************************************************
*file: SelectedObjectUI.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program displays a UI panel for the currently
*selected placeable object and allows the object to be stored
*while the player is in edit mode.
*
****************************************************************/

using UnityEngine;
using UnityEngine.UI;

public class SelectedObjectUI : MonoBehaviour
{
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private GameObject selectedObjectPanel;
    [SerializeField] private Button storeButton;
    [SerializeField] private Camera mainCamera;

    private PlaceableObjectMover currentObject;

    //function: Awake
    //purpose: this function hides the selected object panel when the game begins
    private void Awake()
    {
        selectedObjectPanel.SetActive(false);
    }

    //function: Update
    //purpose: this function checks for selection changes, updates the panel, and positions it above the selected object
    private void Update()
    {
        PlaceableObjectMover selectedObject =
            PlaceableObjectMover.CurrentSelection;

        if (selectedObject != currentObject)
        {
            currentObject = selectedObject;
            UpdatePanel();
        }

        if (currentObject == null ||
            editMode == null ||
            !editMode.IsEditing)
        {
            selectedObjectPanel.SetActive(false);
            return;
        }

        Collider2D objectCollider =
            currentObject.GetComponent<Collider2D>();

        if (objectCollider != null)
        {
            Vector3 worldPosition =
                objectCollider.bounds.max;

            selectedObjectPanel.transform.position =
                mainCamera.WorldToScreenPoint(worldPosition);
        }
    }

    //function: UpdatePanel
    //purpose: this function shows or hides the selected object panel and connects the store button to the selected object
    private void UpdatePanel()
    {
        if (currentObject == null)
        {
            selectedObjectPanel.SetActive(false);
            return;
        }

        selectedObjectPanel.SetActive(true);

        storeButton.gameObject.SetActive(
            currentObject.CanStore
        );

        storeButton.onClick.RemoveAllListeners();

        storeButton.onClick.AddListener(
            currentObject.StoreForTesting
        );
    }
}
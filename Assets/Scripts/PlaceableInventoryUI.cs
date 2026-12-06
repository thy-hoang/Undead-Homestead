using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlaceableInventoryUI : MonoBehaviour
{
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private ScrollRect scrollView;

    private void Awake()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (editMode != null)
            editMode.EditModeChanged += OnEditModeChanged;
    }

    private void OnDisable()
    {
        if (editMode != null)
            editMode.EditModeChanged -= OnEditModeChanged;
    }

    private void Start()
    {
        if (editMode != null)
            OnEditModeChanged(editMode.IsEditing);
    }

    private void OnEditModeChanged(bool editing)
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(editing);

        if (editing && scrollView != null)
            StartCoroutine(ResetScrollPosition());
    }

    private IEnumerator ResetScrollPosition()
    {
        yield return null;

        Canvas.ForceUpdateCanvases();

        scrollView.StopMovement();
        scrollView.verticalNormalizedPosition = 1f;
        scrollView.horizontalNormalizedPosition = 0f;
    }
}
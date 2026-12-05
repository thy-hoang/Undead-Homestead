using UnityEngine;

public class GUIOpener : MonoBehaviour
{
    [SerializeField] private BaseEditMode editMode;
    [SerializeField] private GameObject guiPrefab;

    private GameObject instantiatedGUI;

    public bool IsOpen => instantiatedGUI != null && instantiatedGUI.activeSelf;

    private void Awake()
    {
        if (editMode == null)
        {
            editMode = FindAnyObjectByType<BaseEditMode>();
        }

        if (guiPrefab != null)
        {
            instantiatedGUI = Instantiate(guiPrefab);
            instantiatedGUI.SetActive(false);
        }
    }

    public void Open()
    {
        if (instantiatedGUI == null || (editMode != null && editMode.IsEditing))
        {
            return;
        }

        instantiatedGUI.SetActive(true);
    }

    public void Close()
    {
        if (instantiatedGUI != null)
        {
            instantiatedGUI.SetActive(false);
        }
    }

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }
}
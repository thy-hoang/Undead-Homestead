/***************************************************************
*file: ObjectiveUIEntry.cs
*author: TJ Vasquez
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: OOP implementation of objectives logic. Represents a UI entry 
for displaying objective information.
****************************************************************/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectiveUIEntry : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text objectiveName;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text progress;

    [Header("State Sprites")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite completedSprite;

    [Header("Objective References")]
    [SerializeField] private string objectiveID;
    [SerializeField] private ObjectiveManager objectiveManager;

    // function: Start
    // purpose: Initializes the UI entry with the objective information a
    // and sets up event listeners.
    private void Start()
    {
        objectiveManager = FindFirstObjectByType<ObjectiveManager>();

        if (objectiveManager == null)
        {
            Debug.LogError("ObjectiveManager not found in scene!");
            return;
        }
        
        ObjectiveInstance instance = objectiveManager.GetObjective(objectiveID);

        if (instance == null)
        {
            Debug.LogError($"Objective not found: {objectiveID}");
            return;
        }

        objectiveName.text = instance.objective.objectiveName;
        description.text = instance.objective.description;

        objectiveManager.OnObjectiveUpdated += OnObjectiveUpdated;

        UpdateAppearance(instance);
    }

    // function: OnObjectiveUpdated
    // purpose: Event handler for when an objective is updated. Updates the UI entry
    // appearance based on the new state of the objective.
    private void OnObjectiveUpdated(ObjectiveInstance instance)
    {
        if (instance.objective.objectiveID != objectiveID)
            return;

        UpdateAppearance(instance);
    }

    // function: UpdateAppearance
    // purpose: Updates the UI entry appearance based on the state of the objective.
    private void UpdateAppearance(ObjectiveInstance instance)
    {
        switch (instance.state)
        {
            case ObjectiveState.Locked:
                background.sprite = lockedSprite;
                break;

            case ObjectiveState.Active:
                background.sprite = activeSprite;
                break;

            case ObjectiveState.Completed:
                background.sprite = completedSprite;
                break;
        }

        if (progress != null)
        {
            progress.text =
                $"{instance.progress} / {instance.objective.targetAmount}";
        }
    }

    // function: OnDestroy
    // purpose: Cleans up event listeners when the UI entry is destroyed.
    private void OnDestroy()
    {
        if (objectiveManager != null)
            objectiveManager.OnObjectiveUpdated -= OnObjectiveUpdated;
    }
}

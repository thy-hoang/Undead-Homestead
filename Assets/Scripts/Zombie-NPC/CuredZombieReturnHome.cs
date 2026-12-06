/***************************************************************
*file: CuredZombieDialogue.cs
*author: T. Hoang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program manages dialogue with cured zombie workers.
*It allows the player to assign crafting, cooking, and farming tasks,
*retrieve stored items, navigate dialogue options, and lock player
*movement while the dialogue window is open.
*
****************************************************************/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CuredZombieDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Task Buttons")]
    [SerializeField] private Button craftingButton;
    [SerializeField] private Button cookingButton;
    [SerializeField] private Button farmingButton;

    [Header("Storage Button")]
    [SerializeField] private Button retrieveButton;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    private ZombieWorker worker;
    private CuredZombieReturnHome returnHome;
    private MonoBehaviour playerMovement;

    private readonly List<Button> options =
        new List<Button>();

    private int selectedOption;
    private bool playerNearby;
    private bool dialogueOpen;

    //function: Start
    //purpose: this function finds the zombie worker and return-home components,
    //connects the dialogue buttons, and hides the dialogue panel when the game begins
    private void Start()
    {
        worker =
            GetComponentInParent<ZombieWorker>();

        returnHome =
            GetComponentInParent<CuredZombieReturnHome>();

        if (worker == null)
        {
            Debug.LogError(
                "CuredZombieDialogue could not find ZombieWorker in its parent."
            );
        }
        else
        {
            Debug.Log(
                "CuredZombieDialogue found ZombieWorker."
            );
        }

        if (returnHome == null)
        {
            Debug.LogError(
                "CuredZombieReturnHome was not found."
            );
        }

        craftingButton.onClick.AddListener(
            ChooseCrafting
        );

        cookingButton.onClick.AddListener(
            ChooseCooking
        );

        farmingButton.onClick.AddListener(
            ChooseFarming
        );

        if (retrieveButton != null)
        {
            retrieveButton.onClick.AddListener(
                RetrieveItems
            );
        }

        dialoguePanel.SetActive(false);
    }

    //function: Update
    //purpose: this function checks for player interaction and handles dialogue input,
    //including opening, closing, navigating, and selecting dialogue options
    private void Update()
    {
        if (!CanTalk())
        {
            return;
        }

        if (!playerNearby)
        {
            return;
        }

        if (!dialogueOpen &&
            Input.GetKeyDown(interactionKey))
        {
            OpenDialogue();
            return;
        }

        if (!dialogueOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            MoveSelection(-1);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            MoveSelection(1);
        }

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (options.Count > 0)
            {
                options[selectedOption]
                    .onClick
                    .Invoke();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseDialogue();
        }
    }

    //function: OnTriggerEnter2D
    //purpose: this function detects when the player enters the zombie's interaction area
    private void OnTriggerEnter2D(
        Collider2D other
    )
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    //function: OnTriggerExit2D
    //purpose: this function detects when the player leaves the interaction area and closes
    //the dialogue if it is currently open
    private void OnTriggerExit2D(
        Collider2D other
    )
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerNearby = false;

            if (dialogueOpen)
            {
                CloseDialogue();
            }
        }
    }

    //function: CanTalk
    //purpose: this function returns true when the cured zombie has arrived at the home base
    private bool CanTalk()
    {
        return returnHome != null &&
            returnHome.HasArrivedHome;
    }

    //function: OpenDialogue
    //purpose: this function opens the dialogue panel, displays the correct message,
    //builds the available task options, and disables player movement
    private void OpenDialogue()
    {
        if (!CanTalk())
        {
            return;
        }

        dialogueOpen = true;
        selectedOption = 0;

        dialoguePanel.SetActive(true);

        BuildAvailableOptions();

        if (worker != null &&
            worker.HasStoredItems)
        {
            dialogueText.text =
                "I have finished some work.\n" +
                "What would you like to do?";
        }
        else
        {
            dialogueText.text =
                "I want to help around the base.\n" +
                "What should I do?";
        }

        LockPlayerMovement();
        HighlightSelectedOption();
    }

    //function: BuildAvailableOptions
    //purpose: this function clears and rebuilds the list of dialogue options available to the player
    private void BuildAvailableOptions()
    {
        options.Clear();

        AddOption(craftingButton);
        AddOption(cookingButton);
        AddOption(farmingButton);

        if (retrieveButton != null)
        {
            bool canRetrieve =
                worker != null &&
                worker.HasStoredItems;

            retrieveButton.gameObject.SetActive(
                canRetrieve
            );

            if (canRetrieve)
            {
                AddOption(retrieveButton);
            }
        }
    }

    //function: AddOption
    //purpose: this function adds an active dialogue button to the list of available options
    private void AddOption(Button button)
    {
        if (button != null &&
            button.gameObject.activeSelf)
        {
            options.Add(button);
        }
    }

    //function: MoveSelection
    //purpose: this function moves the player's current dialogue selection up or down through the available options
    private void MoveSelection(int direction)
    {
        if (options.Count == 0)
        {
            return;
        }

        selectedOption += direction;

        if (selectedOption < 0)
        {
            selectedOption =
                options.Count - 1;
        }

        if (selectedOption >= options.Count)
        {
            selectedOption = 0;
        }

        HighlightSelectedOption();
    }

    //function: HighlightSelectedOption
    //purpose: this function highlights the currently selected dialogue button
    private void HighlightSelectedOption()
    {
        if (options.Count == 0)
        {
            return;
        }

        EventSystem.current.SetSelectedGameObject(
            options[selectedOption].gameObject
        );
    }

    //function: ChooseCrafting
    //purpose: this function assigns the crafting task to the zombie worker and displays a confirmation message
    private void ChooseCrafting()
    {
        Debug.Log(
            "Crafting dialogue option selected."
        );

        if (worker == null)
        {
            return;
        }

        worker.SetTask(
            ZombieWorker.WorkerTask.Crafting
        );

        ShowMessage(
            "I will help with crafting!"
        );
    }

    //function: ChooseCooking
    //purpose: this function assigns the cooking task to the zombie worker and displays a confirmation message
    private void ChooseCooking()
    {
        Debug.Log(
            "Cooking dialogue option selected."
        );

        if (worker == null)
        {
            return;
        }

        worker.SetTask(
            ZombieWorker.WorkerTask.Cooking
        );

        ShowMessage(
            "I will help with cooking!"
        );
    }

    //function: ChooseFarming
    //purpose: this function assigns the farming task to the zombie worker and displays a confirmation message
    private void ChooseFarming()
    {
        Debug.Log(
            "Farming dialogue option selected."
        );

        if (worker == null)
        {
            return;
        }

        worker.SetTask(
            ZombieWorker.WorkerTask.Farming
        );

        ShowMessage(
            "I will help with farming!"
        );
    }

    //function: RetrieveItems
    //purpose: this function finds the player's hotbar and attempts to retrieve the zombie worker's stored items
    private void RetrieveItems()
    {
        if (worker == null)
        {
            return;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player"
            );

        if (player == null)
        {
            Debug.LogError(
                "Player could not be found."
            );

            return;
        }

        HotbarManager hotbar =
            player.GetComponentInChildren<HotbarManager>();

        bool retrieved =
            worker.RetrieveStoredItems(hotbar);

        if (retrieved)
        {
            ShowMessage(
                "Here are the items I made."
            );
        }
        else
        {
            ShowMessage(
                "I could not give you the items."
            );
        }
    }

    //function: ShowMessage
    //purpose: this function displays a temporary dialogue message and schedules the dialogue to close
    private void ShowMessage(string message)
    {
        dialogueText.text = message;

        options.Clear();

        Invoke(
            nameof(CloseDialogue),
            1.5f
        );
    }

    //function: LockPlayerMovement
    //purpose: this function finds the player's movement component and disables it while dialogue is open
    private void LockPlayerMovement()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player"
            );

        if (player == null)
        {
            return;
        }

        playerMovement =
            player.GetComponent("PlayerMovement")
            as MonoBehaviour;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }
    }

    //function: UnlockPlayerMovement
    //purpose: this function re-enables the player's movement component after dialogue closes
    private void UnlockPlayerMovement()
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
            playerMovement = null;
        }
    }

    //function: CloseDialogue
    //purpose: this function closes the dialogue panel, restores player movement,
    //and clears the selected UI object
    private void CloseDialogue()
    {
        CancelInvoke(
            nameof(CloseDialogue)
        );

        dialogueOpen = false;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        UnlockPlayerMovement();

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    //function: OnDestroy
    //purpose: this function cancels pending dialogue closing calls and restores player movement when the object is destroyed
    private void OnDestroy()
    {
        CancelInvoke(
            nameof(CloseDialogue)
        );

        UnlockPlayerMovement();
    }
}
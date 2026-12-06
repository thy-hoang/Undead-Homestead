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

    private void Update()
    {
        if (!CanTalk())
            return;

        if (!playerNearby)
            return;

        if (!dialogueOpen &&
            Input.GetKeyDown(interactionKey))
        {
            OpenDialogue();
            return;
        }

        if (!dialogueOpen)
            return;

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

    private void OnTriggerEnter2D(
        Collider2D other
    )
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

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

    private bool CanTalk()
    {
        return returnHome != null &&
            returnHome.HasArrivedHome;
    }

    private void OpenDialogue()
    {
        if (!CanTalk())
            return;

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

    private void AddOption(Button button)
    {
        if (button != null &&
            button.gameObject.activeSelf)
        {
            SetDialogueButtonColors(button);
            options.Add(button);
        }
    }

    private void SetDialogueButtonColors(Button button)
    {
        ColorBlock colors = button.colors;

        colors.normalColor = Color.white;
        Color skyAqua = new Color32(37, 197, 233, 255);

        colors.highlightedColor = skyAqua;
        colors.selectedColor = skyAqua;
        colors.pressedColor = new Color32(25, 160, 200, 255);
        colors.disabledColor = Color.gray;
        colors.colorMultiplier = 1f;

        button.colors = colors;
    }

    private void MoveSelection(int direction)
    {
        if (options.Count == 0)
            return;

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

    private void HighlightSelectedOption()
    {
        if (options.Count == 0)
            return;

        EventSystem.current.SetSelectedGameObject(
            options[selectedOption].gameObject
        );
    }

    private void ChooseCrafting()
    {
        Debug.Log("Crafting dialogue option selected.");

        if (worker == null)
            return;

        worker.SetTask(
            ZombieWorker.WorkerTask.Crafting
        );

        ShowMessage(
            "I will help with crafting!"
        );
    }

    private void ChooseCooking()
    {
        Debug.Log("Cooking dialogue option selected.");

        if (worker == null)
            return;

        worker.SetTask(
            ZombieWorker.WorkerTask.Cooking
        );

        ShowMessage(
            "I will help with cooking!"
        );
    }

    private void ChooseFarming()
    {
        Debug.Log("Farming dialogue option selected.");

        if (worker == null)
            return;

        worker.SetTask(
            ZombieWorker.WorkerTask.Farming
        );

        ShowMessage(
            "I will help with farming!"
        );
    }

    private void RetrieveItems()
    {
        if (worker == null)
            return;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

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

    private void ShowMessage(string message)
    {
        dialogueText.text = message;

        options.Clear();

        Invoke(
            nameof(CloseDialogue),
            1.5f
        );
    }

    private void LockPlayerMovement()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        playerMovement =
            player.GetComponent("PlayerMovement")
            as MonoBehaviour;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }
    }

    private void UnlockPlayerMovement()
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
            playerMovement = null;
        }
    }

    private void CloseDialogue()
    {
        CancelInvoke(nameof(CloseDialogue));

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

    private void OnDestroy()
    {
        CancelInvoke(nameof(CloseDialogue));
        UnlockPlayerMovement();
    }
}
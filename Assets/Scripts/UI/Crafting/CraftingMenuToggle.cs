using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(GUIOpener))]
public class CraftingMenuToggle : MonoBehaviour
{
    [Tooltip("The 'Press E to craft' prompt. Keep it a child of the table or a separate object that is active in the scene.")]
    [SerializeField] private GameObject interactionPrompt;

    // Number of tables the player is currently in range of
    private static int tablesInRange;

    // Your farming script can check this to ignore E near a table
    public static bool PlayerIsNearTable => tablesInRange > 0;

    private GUIOpener guiOpener;
    private bool playerInRange;

    private void Awake()
    {
        guiOpener = GetComponent<GUIOpener>();
    }

    private void Start()
    {
        SetPrompt(false);
    }

    private void Update()
    {
        if (!playerInRange)
        {
            return;
        }

        // Prompt hides while the menu is open, however it was opened or closed
        SetPrompt(!guiOpener.IsOpen);

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            guiOpener.Toggle();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || playerInRange)
        {
            return;
        }

        playerInRange = true;
        tablesInRange++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !playerInRange)
        {
            return;
        }

        LeaveRange();
        guiOpener.Close(); // close the menu when walking away
    }

    private void OnDisable()
    {
        if (playerInRange)
        {
            LeaveRange();
        }
    }

    private void LeaveRange()
    {
        playerInRange = false;
        tablesInRange = Mathf.Max(0, tablesInRange - 1);
        SetPrompt(false);
    }

    private void SetPrompt(bool show)
    {
        if (interactionPrompt != null && interactionPrompt.activeSelf != show)
        {
            interactionPrompt.SetActive(show);
        }
    }
}
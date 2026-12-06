using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GuidebookManager : MonoBehaviour
{
    public static GuidebookManager Instance { get; private set; }

    [SerializeField] private GameObject guidebookPanel;
    [SerializeField] private TMP_Text guidebookText;

    [TextArea(8, 20)]
    [SerializeField] private string guidebookContent =
        "WELCOME TO UNDEAD HOMESTEAD\n\n" +
        "The world has been overrun by zombies. " +
        "Your goal is to survive, rebuild your home, " +
        "and discover what caused the outbreak.\n\n" +
        "OBJECTIVES\n\n" +
        "1. Explore the surrounding areas.\n" +
        "2. Gather food, water, and supplies.\n" +
        "3. Grow crops at your home base.\n" +
        "4. Craft tools and improve your buildings.\n" +
        "5. Find and cure zombies using antidotes.\n" +
        "6. Recruit cured zombies to help your homestead.";

    public bool IsOpen => guidebookPanel != null && guidebookPanel.activeSelf;

    private void Awake()
    {
        // Only one guidebook may exist, even if a scene has its own copy
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (guidebookText != null)
        {
            guidebookText.text = guidebookContent;
        }

        if (guidebookPanel != null)
        {
            guidebookPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
        {
            Toggle();
        }
    }

    public void Open()
    {
        if (guidebookPanel != null) guidebookPanel.SetActive(true);
    }

    public void Close()
    {
        if (guidebookPanel != null) guidebookPanel.SetActive(false);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }
}
/***************************************************************
*file: GuidebookManager.cs
*author: C. Huang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program manages the guidebook UI. It displays the
*tutorial instructions, allows the guidebook to be opened or closed,
*and ensures that only one guidebook manager exists between scenes.
*
****************************************************************/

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

    //property: IsOpen
    //purpose: this property returns true when the guidebook panel is currently visible
    public bool IsOpen =>
        guidebookPanel != null &&
        guidebookPanel.activeSelf;

    //function: Awake
    //purpose: this function creates the single guidebook manager, preserves it between scenes,
    //loads the guidebook text, and hides the guidebook panel when the game begins
    private void Awake()
    {
        // Only one guidebook may exist, even if a scene has its own copy.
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

    //function: OnDestroy
    //purpose: this function clears the guidebook manager instance when the object is destroyed
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    //function: Update
    //purpose: this function checks whether the player pressed G and toggles the guidebook panel
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.gKey.wasPressedThisFrame)
        {
            Toggle();
        }
    }

    //function: Open
    //purpose: this function displays the guidebook panel
    public void Open()
    {
        if (guidebookPanel != null)
        {
            guidebookPanel.SetActive(true);
        }
    }

    //function: Close
    //purpose: this function hides the guidebook panel
    public void Close()
    {
        if (guidebookPanel != null)
        {
            guidebookPanel.SetActive(false);
        }
    }

    //function: Toggle
    //purpose: this function opens the guidebook if it is closed or closes it if it is open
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
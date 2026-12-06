/***************************************************************
*file: FarmPromptDisplay.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script manages the display of prompts related to farm plots in the game.
****************************************************************/
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class FarmPromptDisplay : MonoBehaviour
{
    public static FarmPromptDisplay Instance { get; private set; }

    private TMP_Text text;

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        Instance = this;
        text = GetComponent<TMP_Text>();
        Hide();
    }

    //function: OnDestroy
    //purpose: This function is called when the script instance is destroyed
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    //function: Show
    //purpose: This function displays the given message on the prompt
    public void Show(string message)
    {
        if (text.text != message)
        {
            text.text = message;
        }

        text.enabled = true;
    }

    //function: Hide
    //purpose: This function hides the prompt display
    public void Hide()
    {
        text.enabled = false;
    }
}
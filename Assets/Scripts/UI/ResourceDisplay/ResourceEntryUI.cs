/***************************************************************
*file: ResourceEntryUI.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program initializes a resource entry UI element by
*displaying the resource icon and current quantity.
*
****************************************************************/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResourceEntryUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text quantityText;

    //function: Initialize
    //purpose: this function assigns the resource icon and quantity to the UI entry
    public void Initialize(ResourceItem item)
    {
        icon.sprite = item.icon;
        quantityText.text = item.quantity.ToString();
    }
}
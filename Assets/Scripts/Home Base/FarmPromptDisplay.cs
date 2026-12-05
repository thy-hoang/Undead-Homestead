using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class FarmPromptDisplay : MonoBehaviour
{
    public static FarmPromptDisplay Instance { get; private set; }

    private TMP_Text text;

    private void Awake()
    {
        Instance = this;
        text = GetComponent<TMP_Text>();
        Hide();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Show(string message)
    {
        if (text.text != message)
        {
            text.text = message;
        }

        text.enabled = true;
    }

    public void Hide()
    {
        text.enabled = false;
    }
}
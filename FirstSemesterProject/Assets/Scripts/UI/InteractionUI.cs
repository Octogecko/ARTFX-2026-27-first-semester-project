using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;
    public TextMeshProUGUI interactibleText;
    public Image image;

    void Awake()
    {
        Instance = this;
        SetVisible(false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void VisibleInteraction(string text)
    {
        Debug.Log("Show prompt: " + text);
        interactibleText.text = text;
        SetVisible(true);
    }

    public void HideInteraction()
    {
        Debug.Log("Hide prompt");
        SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        if (image != null) image.gameObject.SetActive(visible);
        if (interactibleText != null) interactibleText.gameObject.SetActive(visible);
    }
}
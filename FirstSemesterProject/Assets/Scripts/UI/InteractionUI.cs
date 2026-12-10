using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;
    [SerializeField] private GameObject UIInteractionMessage;

    void Start()
    {
        Instance = this;
    }


    public void VisibleInteraction(string text)
    {
        UIInteractionMessage.GetComponentInChildren<TMP_Text>().text = text;
        UIInteractionMessage.SetActive(true);
    }


    public void HideInteraction()
    {
        UIInteractionMessage.SetActive(false);
    }
}

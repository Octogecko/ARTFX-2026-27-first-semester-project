using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SC_UI_Dialogue : MonoBehaviour,IInteraction
{
    public Canvas dialogue;
    [SerializeField] private string interactionName;
    [SerializeField] private List<string> Dialogues;
    private int currentDialogue;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            InteractionUI.Instance.VisibleInteraction(interactionName);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            InteractionUI.Instance.HideInteraction();
        }
    }

    void IInteraction.Interact()
    {
        currentDialogue = 0;
        Time.timeScale = 0;
        dialogue.gameObject.SetActive(true);
        Debug.Log("Q");


    }
}

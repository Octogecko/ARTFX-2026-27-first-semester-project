using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class SC_UI_Dialogue : MonoBehaviour,IInteraction
{
    [SerializeField] private Canvas DialoguePrefab;
    private Canvas dialogue;
    [SerializeField] private string interactionName;
    [SerializeField] private List<string> Dialogues;
    private int currentDialogue;
    private bool inInteraction;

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
        if (!inInteraction)
        {
            currentDialogue = 0;
            //Time.timeScale = 0;
            dialogue = Instantiate(DialoguePrefab);
            dialogue.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = Dialogues[currentDialogue];
            inInteraction = true;
        }
        else
        {
            if (Dialogues.Count -1 != currentDialogue)
            {
                currentDialogue ++;
                dialogue.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = Dialogues[currentDialogue];
            }
            else
            {
                dialogue.GetComponent<Animator>().SetTrigger("Close");
                Time.timeScale = 1;
                inInteraction = false;
            }
        }
    }
}

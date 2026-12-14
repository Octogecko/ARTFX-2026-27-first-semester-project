using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class SC_UI_Dialogue : MonoBehaviour, IInteraction
{
    private GameObject DialoguePrefab;
    private GameObject dialogue;
    [SerializeField] private string interactionName;
    [SerializeField] private List<string> Dialogues;
    private int currentDialogue;
    private bool inInteraction;


    private void Start()
    {
        DialoguePrefab = Resources.Load<GameObject>("P_Dialogue");
    }
    void IInteraction.EnterInteraction()
    {
            InteractionUI.Instance.VisibleInteraction(interactionName);
    }

    void IInteraction.ExitInteraction()
    {
        InteractionUI.Instance.HideInteraction();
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
            if (Dialogues.Count - 1 != currentDialogue)
            {
                currentDialogue++;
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
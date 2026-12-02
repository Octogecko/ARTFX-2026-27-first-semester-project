using UnityEngine;

public class MockNPCInteraction : MonoBehaviour, IInteraction
{
    [SerializeField] string text;

    void IInteraction.Interact()
    {
        if (!DialogueUI.Instance.gameObject.activeInHierarchy)
        {
            DialogueUI.Instance.SetDialogueText(text);
            DialogueUI.Instance.DisplayDialogue(true);
        }
        else
        {
            DialogueUI.Instance.DisplayDialogue(false);
        }
    }
}

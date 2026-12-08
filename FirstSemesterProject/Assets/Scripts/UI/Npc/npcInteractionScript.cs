using UnityEngine;

public class npcInteractionScript : MonoBehaviour,IInteraction
{
    public Canvas dialogue;
    void IInteraction.Interact()
    {
        Time.timeScale = 0;
        dialogue.gameObject.SetActive(true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            InteractionUI.Instance.VisibleInteraction("Press");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            InteractionUI.Instance.HideInteraction();
        }
    }
}

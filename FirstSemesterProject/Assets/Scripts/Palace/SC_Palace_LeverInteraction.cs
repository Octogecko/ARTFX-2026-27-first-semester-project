using UnityEngine;
using UnityEngine.InputSystem;

public class SC_Palace_LeverInteraction : MonoBehaviour, IInteraction
{
    public bool inZoneLever = false;


    void IInteraction.Interact()
    {
        Time.timeScale = 0;
        InteractionUI.Instance.HideInteraction();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es dans la zone");
            inZoneLever = true;
            InteractionUI.Instance.VisibleInteraction("Activate lever with");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es plus dans la zone");
            inZoneLever = false;
            InteractionUI.Instance.HideInteraction();
        }
    }
}

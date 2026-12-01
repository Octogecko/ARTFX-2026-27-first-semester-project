using UnityEngine;
using UnityEngine.InputSystem;

public class StatueInteraction : MonoBehaviour
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    public void StatueInteract()
    {
        if (inZoneStatue)
        {
            Debug.Log("You interacted with the fountain");
            canvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es dans la zone");
            inZoneStatue = true;
            InteractionUI.Instance.VisibleInteraction("Press");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es plus dans la zone");
            inZoneStatue = false;
            InteractionUI.Instance.HideInteraction();
        }
    }
}

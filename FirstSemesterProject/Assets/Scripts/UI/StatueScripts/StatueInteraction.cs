using UnityEngine;
using UnityEngine.InputSystem;

public class StatueInteraction : MonoBehaviour, IInteraction
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    void IInteraction.Interact()
    {
        Time.timeScale = 0;
        canvas.GetComponent<eventSystemScript>().OpenCanva();
        InteractionUI.Instance.HideInteraction();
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

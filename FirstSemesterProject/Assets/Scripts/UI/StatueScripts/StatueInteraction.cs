using UnityEngine;
using UnityEngine.InputSystem;

public class StatueInteraction : MonoBehaviour, IInteraction
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    [SerializeField] private Animator animator;

    private bool hasLaunched = false;

    void IInteraction.Interact()
    {
        Debug.Log("Interact");
        if (hasLaunched)
        {
            Invoke("Interaction", 2f);
        }
        else
        {
            hasLaunched = true;
            animator.SetTrigger("Launch");
            animator.SetBool("Enabled", true);
            Invoke("Interaction", 2f);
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

    public void Interaction()
    {
        Debug.Log("UIopen");
        Time.timeScale = 0;
        canvas.GetComponent<eventSystemScript>().OpenCanva();
        InteractionUI.Instance.HideInteraction();
    }
}

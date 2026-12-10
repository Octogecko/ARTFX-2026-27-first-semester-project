using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class StatueInteraction : MonoBehaviour, IInteraction
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    [SerializeField] private Animator animator;
    [SerializeField] private float reopenCooldown = 0.5f;

    private bool hasLaunched = false;
    private bool isOpening = false;

    void IInteraction.Interact()
    {
        // Ignore input while the UI is open, while an opening is pending,
        // or right after the UI was closed (same key press can trigger both)
        if (eventSystemScript.IsOpen) return;
        if (isOpening) return;
        if (Time.unscaledTime - eventSystemScript.LastCloseTime < reopenCooldown) return;

        Debug.Log("Interact");
        isOpening = true;

        if (!hasLaunched)
        {
            hasLaunched = true;
            animator.SetTrigger("Launch");
            animator.SetBool("Enabled", true);
        }

        StartCoroutine(OpenAfterDelay(2f));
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

    private IEnumerator OpenAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        isOpening = false;

        if (eventSystemScript.IsOpen) yield break;
        Interaction();
    }

    public void Interaction()
    {
        Debug.Log("UIopen");

        if (canvas == null)
        {
            Debug.LogError("'canvas' is not assigned on the statue.", this);
            return;
        }

        if (!canvas.TryGetComponent(out eventSystemScript ui))
        {
            Debug.LogError("The canvas has no eventSystemScript component.", canvas);
            return;
        }

        ui.OpenCanva();
        InteractionUI.Instance.HideInteraction();
    }
}
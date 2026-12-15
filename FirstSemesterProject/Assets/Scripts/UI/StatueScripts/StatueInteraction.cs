using System.Collections;
using UnityEngine;

public class StatueInteraction : MonoBehaviour, IInteraction
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    [SerializeField] private Animator animator;
    [SerializeField] private float reopenCooldown = 0.5f;
    [SerializeField] private string promptText = "Interact";

    private bool hasLaunched = false;
    private bool isOpening = false;
    private bool promptVisible = false;

    private void Update()
    {
        if (!inZoneStatue) return;

        // Prompt should be visible only when in range and nothing is opening/open
        bool shouldShow = !eventSystemScript.IsOpen && !isOpening;

        if (shouldShow && !promptVisible) ShowPrompt();
        else if (!shouldShow && promptVisible) HidePrompt();
    }

    private void OnDisable()
    {
        isOpening = false;
        inZoneStatue = false;
        HidePrompt();
    }

    public void Interact()
    {
        if (eventSystemScript.IsOpen) return;
        if (isOpening) return;
        if (Time.unscaledTime - eventSystemScript.LastCloseTime < reopenCooldown) return;

        Debug.Log("Interact");
        isOpening = true;

        if (!hasLaunched)
        {
            hasLaunched = true;
            if (animator != null)
            {
                animator.SetTrigger("Launch");
                animator.SetBool("Enabled", true);
            }
            else
            {
                Debug.LogWarning("'animator' is not assigned on the statue.", this);
            }
        }

        StartCoroutine(OpenAfterDelay(2f));
    }

    public void EnterInteraction()
    {
        Debug.Log("t'es dans la zone");
        inZoneStatue = true;
        ShowPrompt();
    }

    public void ExitInteraction()
    {
        Debug.Log("t'es plus dans la zone");
        inZoneStatue = false;
        HidePrompt();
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
        HidePrompt();
    }

    private void ShowPrompt()
    {
        if (InteractionUI.Instance == null)
        {
            Debug.LogError("InteractionUI.Instance is null. Is it in the scene and active?", this);
            return;
        }
        InteractionUI.Instance.VisibleInteraction(promptText);
        promptVisible = true;
    }

    private void HidePrompt()
    {
        if (InteractionUI.Instance != null)
            InteractionUI.Instance.HideInteraction();
        promptVisible = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger enter : " + other.name);
        if (other.CompareTag("Player"))
            EnterInteraction();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            ExitInteraction();
    }
}
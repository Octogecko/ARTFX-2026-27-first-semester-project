using System.Collections;
using UnityEngine;

public class StatueInteraction : MonoBehaviour, IInteraction
{
    public Canvas canvas;
    public bool inZoneStatue = false;

    [SerializeField] private Animator animator;
    [SerializeField] private float reopenCooldown = 0.5f;
    public string promptText = "Interact";

    private bool hasLaunched = false;
    public bool isOpening = false;



    void IInteraction.Interact()
    {
        Launch();
    }

    public void Launch()
    {
        if (isOpening)
        {
            return;
        }
        else
        {
            if (!hasLaunched)
            {
                isOpening = true;
                hasLaunched = true;
                animator.SetTrigger("Launch");
                HidePrompt();
                StartCoroutine(OpenAfterDelay(2.5f));
            }
            else
            {
                Interaction();
            }
        }
    }

    void IInteraction.EnterInteraction()
    {
        ShowPrompt();
    }

    void IInteraction.ExitInteraction()
    {
        HidePrompt();
    }

    private IEnumerator OpenAfterDelay(float delay)
    {
        if (eventSystemScript.IsOpen) yield break;

        yield return new WaitForSecondsRealtime(delay);
        Interaction();
    }

    public void Interaction()
    {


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

    public void ShowPrompt()
    {
        InteractionUI.Instance.VisibleInteraction(promptText);
    }

    private void HidePrompt()
    {
         InteractionUI.Instance.HideInteraction();
    }
}
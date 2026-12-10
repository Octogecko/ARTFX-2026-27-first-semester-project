using UnityEngine;

public class TestEnemyMovement : MonoBehaviour, IEnemyMovement, IGrab, IInteraction
{
    void IEnemyMovement.SetMovementEnabled(bool enableMovement)
    {
        enabled = enabled;
    }

    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;
        grapplingHook.dragging = true;
    }

    void IInteraction.Interact()
    {
        Debug.Log("ALLO FRR");
    }

    void IInteraction.EnterInteraction()
    {
        
    }

    void IInteraction.ExitInteraction()
    {

    }
}

using UnityEngine;

public class TestEnemyMovement : MonoBehaviour, IEnemyMovement, IGrab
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
}

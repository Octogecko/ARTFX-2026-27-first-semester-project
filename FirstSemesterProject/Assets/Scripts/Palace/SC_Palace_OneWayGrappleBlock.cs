using UnityEngine;

public class SC_Palace_OneWayGrappleBlock : MonoBehaviour, IGrab, 
{
    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        grapplingHook.dragging = true;
        enabled = false;
    }

}

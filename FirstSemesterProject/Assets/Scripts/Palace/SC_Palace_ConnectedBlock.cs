using UnityEngine;

public class SC_Palace_ConnectedBlock : MonoBehaviour, IGrab
{

    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;
        grapplingHook.dragging = true;
    }
}

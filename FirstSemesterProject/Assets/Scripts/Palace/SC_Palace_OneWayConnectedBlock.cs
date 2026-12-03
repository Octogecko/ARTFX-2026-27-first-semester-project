using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SC_Palace_OneWayConnectedBlock : MonoBehaviour, IGrab
{

    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;
        grapplingHook.dragging = true;
    }
}

using UnityEngine;
using UnityEngine.UI;

public class SC_Palace_ConnectedBlock : MonoBehaviour, IGrab
{
    [SerializeField] private SC_Palace_ConnectedDoor DoorRef;
    [SerializeField] private GameObject ButtonRef;
    public bool IsEnable = false;
    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;
        grapplingHook.dragging = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == ButtonRef)
        {
            IsEnable = true;
            DoorRef.UpdateDoor();
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == ButtonRef)
        {
            IsEnable = false;
            DoorRef.UpdateDoor();
        }
    }
}

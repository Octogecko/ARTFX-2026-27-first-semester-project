using UnityEngine;

public class SC_Palace_RoomSwitcher_Trigger : MonoBehaviour
{

    public bool IsTrigger1;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            transform.parent.gameObject.GetComponent<SC_Palace_RoomSwitcher>().EnterTrigger(IsTrigger1);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            transform.parent.gameObject.GetComponent<SC_Palace_RoomSwitcher>().ExitTrigger(IsTrigger1);
        }
    }
}

using UnityEngine;

public class SC_Palace_RoomSwitcher_Trigger : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {

        transform.parent.gameObject.GetComponent<SC_Palace_RoomSwitcher>().EnterTrigger(gameObject);
    }
}

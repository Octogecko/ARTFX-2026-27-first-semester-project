using UnityEngine;

public class SC_Palace_OneWayDoor : MonoBehaviour, IInteraction
{



    void IInteraction.Interact()
    {
        GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<SpriteRenderer>().enabled = false;
    }

    void IInteraction.EnterInteraction()
    {
        InteractionUI.Instance.VisibleInteraction("Open");
    }

    void IInteraction.ExitInteraction()
    {
        InteractionUI.Instance.HideInteraction();
    }
}


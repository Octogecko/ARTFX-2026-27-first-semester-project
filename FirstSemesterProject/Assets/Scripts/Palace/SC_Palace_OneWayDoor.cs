using UnityEngine;

public class SC_Palace_OneWayDoor : MonoBehaviour, IInteraction
{
    [SerializeField] private Sprite OpenDoor;
    public void Interact()
    {
        GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<SpriteRenderer>().sprite = OpenDoor;
    }

    public void EnterInteraction()
    {
        InteractionUI.Instance.VisibleInteraction("Open");
    }

    public void ExitInteraction()
    {
        InteractionUI.Instance.HideInteraction();
    }
}
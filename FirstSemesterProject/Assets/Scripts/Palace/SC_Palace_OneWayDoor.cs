using UnityEngine;

public class SC_Palace_OneWayDoor : MonoBehaviour, IInteraction
{
    public void Interact()
    {
        GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<Collider2D>().enabled = false;
        transform.parent.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void EnterInteraction()
    {
        // Called when the player enters the interaction range (empty for now)
    }

    public void ExitInteraction()
    {
        // Called when the player leaves the interaction range (empty for now)
    }
}
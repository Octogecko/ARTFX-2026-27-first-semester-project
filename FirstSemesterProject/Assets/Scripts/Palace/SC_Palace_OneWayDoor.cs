using UnityEngine;

public class SC_Palace_OneWayDoor : MonoBehaviour, IInteraction
{


    void IInteraction.Interact()
    {
        foreach (Collider2D collider in GetComponents<Collider2D>())
        {
            collider.enabled = false;
        }
        GetComponent<SpriteRenderer>().enabled = false;
        }
    }


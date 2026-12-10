using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private List<GameObject>  interactableObjects = new List<GameObject>();
    private GameObject lockedObject;

    private void Update()
    {
        lockedObject = ClosestInteractableObject();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<IInteraction>() != null && collision.tag != "Player")
        {
            interactableObjects.Add(collision.gameObject);
            collision.gameObject.GetComponent<IInteraction>().EnterInteraction();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<IInteraction>() != null && interactableObjects.Find(a => a == collision.gameObject) != null && collision.tag != "Player")
        {
            interactableObjects.Remove(collision.gameObject);
            collision.gameObject.GetComponent<IInteraction>().ExitInteraction();
        }

        if (collision.gameObject == lockedObject)
        {
            lockedObject = null;
        }
    }

    public void OnInteraction(InputAction.CallbackContext context)
    {
        if (lockedObject && context.started)
        {
            lockedObject.GetComponent<IInteraction>().Interact();
        }
    }

    private GameObject ClosestInteractableObject()
    {
        if (interactableObjects.Count == 0) return null;

        GameObject closestObject = (lockedObject ? lockedObject : interactableObjects[0]);
        foreach (GameObject obj in interactableObjects)
        {
            if (Vector3.Distance(transform.position, obj.transform.position) < Vector3.Distance(transform.position, closestObject.transform.position))
            {
                closestObject = obj;
            }
        }
        return closestObject;
    }
}

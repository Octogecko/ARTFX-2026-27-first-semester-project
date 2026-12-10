using System.Collections.Generic;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    List<GameObject> grounds = new List<GameObject>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Djinn")
        {
            GetComponent<PlayerMovement>().grapplingHookUnlocked = true;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.tag == "Ground")
        {
            grounds.Add(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounds.Remove(collision.gameObject);
            if (grounds.Count == 0)
            {
                Debug.Log("FRR TU NOUS FAIS QUOI");
            }
        }
    }
}

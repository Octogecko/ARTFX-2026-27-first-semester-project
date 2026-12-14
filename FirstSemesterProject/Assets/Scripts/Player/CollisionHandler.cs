using System.Collections.Generic;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    private bool grounded = true;
    private List<GameObject> grounds = new List<GameObject>();
    private PlayerMovement movement;
    public Transform forceResetPosition;
    public Vector3 resetPosition;

    private void Start()
    {
        resetPosition = transform.position;
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (grounds.Count == 0 && movement.enabled && grounded)
        {
            grounded = false;
            GetComponent<PlayerLife>().Hurt(1);
            transform.position = forceResetPosition ? forceResetPosition.position : resetPosition;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Djinn")
        {
            movement.grapplingHookUnlocked = true;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
            grounds.Add(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounds.Remove(collision.gameObject);
        }
    }
}

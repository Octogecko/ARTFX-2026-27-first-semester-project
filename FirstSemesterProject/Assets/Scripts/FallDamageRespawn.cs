using UnityEngine;

public class FallDamageRespawn : MonoBehaviour
{
    [SerializeField] private bool resetsSpawnPosition = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<CollisionHandler>().forceResetPosition = resetsSpawnPosition ? null : transform;
        }
    }
}

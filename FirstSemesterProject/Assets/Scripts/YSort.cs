
using UnityEngine;

public class YSort : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private GameObject player;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void LateUpdate()
    {
        if (player.transform.position.y + 1.5 > transform.position.y)
        {
            spriteRenderer.sortingOrder = 2;
        }
        else
        {
            spriteRenderer.sortingOrder = 0;
        }
    }
}

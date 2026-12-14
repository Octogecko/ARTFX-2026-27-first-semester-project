using UnityEngine;

public class SC_Palace_TractablePlatform : MonoBehaviour
{
    public bool PlayerOnTop = false;
    private GameObject player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerOnTop = true;
            transform.SetParent(player.transform);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerOnTop = false;
            transform.SetParent(null);
        }
    }

}

using UnityEngine;

public class tpHouse : MonoBehaviour
{
    public GameObject TPpoint;
    public GameObject player;
    public Camera camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if( collision.gameObject.tag == "Player")
        {
            player.transform.position = TPpoint.transform.position;
            camera.transform.position = TPpoint.transform.position;
        }

    }
}

using Unity.Cinemachine;
using UnityEngine;

public class tpHouse : MonoBehaviour
{
    public GameObject TPpoint;
    public GameObject player;
    public Camera camera;
    [SerializeField] private CinemachineCamera cam;
    public bool interior;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (cam == null)
            cam = FindAnyObjectByType<CinemachineCamera>();
        if (camera == null)
            camera = FindAnyObjectByType<Camera>();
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
            Debug.Log(TPpoint.transform.position);
            camera.transform.position = TPpoint.transform.position;
            Debug.Log(TPpoint.transform.position);
            if (interior)
            {
                cam.Lens.OrthographicSize = 5f;
            }
            if (!interior)
            {
                cam.Lens.OrthographicSize = 10f;
            }
        }

    }
}

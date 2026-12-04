using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private Transform directionIndicator;
    private PlayerMovement playerMovement;

    public static CameraState state = CameraState.NORMAL;

    [SerializeField] private float distanceWhileMoving = 3f;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        switch (state)
        {
            case CameraState.NORMAL:
                transform.position = player.transform.position;
                break;
            case CameraState.MOVING:
<<<<<<< HEAD
                transform.position = player.transform.position + (Vector3)player.GetComponent<PlayerMovement>().movementDirection * distanceWhileMoving;
=======
                transform.position = player.transform.position +
                    (Vector3)playerMovement.MouvementDirection.normalized * distanceWhileMoving;
>>>>>>> Zone-3
                break;
            case CameraState.AIMING:
                transform.position = (player.transform.position + crosshair.transform.position) / 2;
                break;
        }
    }

    public enum CameraState
    {
        NORMAL,
        MOVING,
        AIMING
    }
}

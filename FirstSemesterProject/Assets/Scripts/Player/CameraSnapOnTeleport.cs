using UnityEngine;
using Unity.Cinemachine;

// Runs before CinemachineBrain (order 200) so the snap is applied before the camera updates
[DefaultExecutionOrder(-1000)]
public class CameraSnapOnTeleport : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private float teleportDistance = 10f;

    private Vector3 lastPos;

    void Start()
    {
        if (cam == null)
            cam = FindAnyObjectByType<CinemachineCamera>();
        lastPos = transform.position;
    }

    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPos;

        if (delta.magnitude > teleportDistance)
        {
            Debug.Log($"Teleport detected ({delta.magnitude:F1} units), snapping camera");
            SnapCamera(delta);
        }

        lastPos = transform.position;
    }

    void SnapCamera(Vector3 delta)
    {
        // Makes Cinemachine treat the next update as a fresh start, with no damping
        cam.PreviousStateIsValid = false;

        // Move the camera by the same amount as the player
        cam.ForceCameraPosition(cam.transform.position + delta, cam.transform.rotation);
    }
}
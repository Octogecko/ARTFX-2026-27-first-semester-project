    using Unity.Cinemachine;
    using UnityEngine;

    public class SC_Palace_RoomSwitcher : MonoBehaviour
    {

        public GameObject LockTarget1;
        public GameObject LockTarget2;


    public void EnterTrigger(GameObject gameObject)
    {

    }
    private void OnTriggerExit2D(Collider2D collision)
        {
            Transform TrackingTarget = SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget;


            SC_Palace_CameraLocker Target1 = LockTarget1.GetComponent<SC_Palace_CameraLocker>();
            SC_Palace_CameraLocker Target2 = LockTarget2.GetComponent<SC_Palace_CameraLocker>();

            if (TrackingTarget  == LockTarget1.transform) 
            {
                SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget = LockTarget2.transform;
                Target2.SetCamera();
                Target2.StartCoroutine(Target2.MoveCamera());
            }
            else
            {
                SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget = LockTarget1.transform;
                Target1.SetCamera();
                Target1.StartCoroutine(Target1.MoveCamera());
            }
        }
    }

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Sc_Palace_DoorCutscene : MonoBehaviour
{
    [SerializeField] private GameObject ButtonRef;
    [SerializeField] private List<SC_Palace_ConnectedBlock> Blocks;
    public GameObject LockTargetA;
    public GameObject LockTargetB;
    private void ChangeLocked()
    {
        Transform TrackingTarget = SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget;


        SC_Palace_CameraLocker Target1 = LockTargetA.GetComponent<SC_Palace_CameraLocker>();
        SC_Palace_CameraLocker Target2 = LockTargetB.GetComponent<SC_Palace_CameraLocker>();

        if (TrackingTarget == LockTargetA.transform)
        {
            SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget = LockTargetB.transform;
            Target2.SetCamera();
            Target2.StartCoroutine(Target2.MoveCamera());
        }
        else
        {
            SC_Palace_CameraManager.Instance.Cam.Target.TrackingTarget = LockTargetA.transform;
            Target1.SetCamera();
            Target1.StartCoroutine(Target1.MoveCamera());
        }
    }
    private IEnumerator OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.gameObject == ButtonRef)
        {
            ChangeLocked();
            yield return new WaitForSeconds(2f);
            ChangeLocked();
        }

    }
}

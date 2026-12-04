using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
    using UnityEngine;

    public class SC_Palace_RoomSwitcher : MonoBehaviour
    {

        public GameObject LockTarget1;
        public GameObject LockTarget2;

        public List<bool> EntrySens = new List<bool>();


    public void EnterTrigger(bool IsTrigger1)
    {
        if (EntrySens.Count <= 2)
        {
            EntrySens.Add(IsTrigger1);
        }
        else if (EntrySens[0] == IsTrigger1)
        {
            EntrySens.RemoveAt(2);
        }
    }
    public void ExitTrigger(bool IsTrigger1)
    {
        if (EntrySens.Count <= 1)
        {
            EntrySens.Clear();
        }
        else if (EntrySens[0] == IsTrigger1)
        {
            if (EntrySens.Count == 3)
            {
                EntrySens[2] = true;
            }
            else
            {
                EntrySens.Add(true);
            }
        }
        else if (EntrySens[1] == IsTrigger1)
        {
            if (EntrySens.Count == 3 && EntrySens[2] == true)
            {
                EntrySens.Clear();
                ChangeLocked();
            }
            else
            {
                if (EntrySens.Count == 3)
                {
                    EntrySens[2] = false;
                }
                else
                {
                    EntrySens.Add(false);
                }
            }
        }

    }

    private void ChangeLocked()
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

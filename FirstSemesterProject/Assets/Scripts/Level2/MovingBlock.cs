using System;
using UnityEngine;



public class MovableBlock : MonoBehaviour, IEnemyMovement, IGrab
{


    private GameObject targetObject;

    private bool dragging = false;


    public float CurrentSpeed { get; private set; }



    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;

        grapplingHook.dragging = true;

    }



    public void SetMovementEnabled(bool enableMovement)
    {
        throw new NotImplementedException();
    }
}
   

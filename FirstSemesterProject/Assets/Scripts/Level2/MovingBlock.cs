using System;
using UnityEngine;
using UnityEngine.Tilemaps;



public class MovableBlock : MonoBehaviour, IEnemyMovement, IGrab
{

    private GameObject targetObject;

    private bool dragging = false;

    [SerializeField] private bool Grabbed;

    [SerializeField] private float weight = 5f;

    [SerializeField] private float dragForce = 15f;

    public float CurrentSpeed { get; private set; }



    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;

        grapplingHook.dragging = true;

        if ( Grabbed = true )
        {
            weight = weight * dragForce;

            dragForce = CurrentSpeed * Time.deltaTime;
        }

    }



    public void SetMovementEnabled(bool enableMovement)
    {
        throw new NotImplementedException();
    }
}
   

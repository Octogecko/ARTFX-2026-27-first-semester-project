using System;
using System.Collections;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class MovableBlock : MonoBehaviour, IGrab
{
    [SerializeField] private float Distance = 4f;     

    [SerializeField] private float PullSpeed = 4f;    

    private bool moving;

    private Vector3 pos;

    private Vector3 directionalVector;




    void FixedUpdate()
    {
        if ( Vector3.Distance(pos, transform.position) >= Distance )
        {
            moving = false;
        }
        if ( moving )
        {
            transform.position  -= directionalVector * PullSpeed * Time.deltaTime;
        }
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if ( !collision.gameObject.GetComponent<GrapplingHook>() && !collision.CompareTag("Player") && (!collision.transform.parent || (collision.transform.parent && !collision.transform.parent.CompareTag("Player"))))
            {  
                moving = false;        
            }
    }





    void IGrab.Grabbed( GrapplingHook grapplingHook )
    {

        pos = transform.position;

        directionalVector = transform.position - FindAnyObjectByType<PlayerMovement>().transform.position ;

        directionalVector.Normalize();

         moving = true;

        grapplingHook.DestroyGrapple();
    }
}
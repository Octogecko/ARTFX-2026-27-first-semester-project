using System;
using System.Collections;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class MovableBlock : MonoBehaviour, IGrab
{
    [SerializeField] private float Distance = 4f;     

    [SerializeField] private float PullSpeed = 4f;    

    [SerializeField] private LayerMask WallLayers;

   [SerializeField] private LayerMask LockableLayers;


    


    private Collider2D collider;

    private ContactFilter2D filter;

    private readonly RaycastHit2D[] hits = new RaycastHit2D[8];

    private const float Skin = 0.01f;

    private bool moving;

    private Vector3 pos;

    private Vector3 directionalVector;





    void Start()
    {
        collider = GetComponent<Collider2D>();

        filter = new ContactFilter2D();

        filter.useTriggers = false;

        filter.useLayerMask = true;

        filter.SetLayerMask(WallLayers);

        filter.SetLayerMask(LockableLayers);

    
    }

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
        if  ( !collision.gameObject.GetComponent<GrapplingHook>() && !collision.CompareTag("Player") && collision.gameObject.CompareTag("Player") )
        {

         Debug.Log ( collision.name );

         moving = false;  
        }


        if ( !collision.gameObject.GetComponent<GrapplingHook>() && !collision.CompareTag("Player") && collision.gameObject.layer == 3 || collision.gameObject.layer == 6 )
            {
                Debug.Log ( collision.name );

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


    IEnumerator Pull( GrapplingHook grapplingHook )
    {
        Transform block = transform.parent;


        Vector3 dir = block.position - grapplingHook.transform.position ;

        dir.Normalize();


        float remaining = Distance;

        while ( remaining > 0f )
        {
            float step =  PullSpeed * Time.deltaTime;

            
            int count = collider.Cast( dir, filter,hits, step + Skin );

            float allowed = step;

            bool blocked = false;

            for ( int i = 0; i < count; i++ )
            {
                
                if ( hits[i].collider.transform.IsChildOf(block) ) continue;

                allowed = Mathf.Min( allowed, Mathf.Max(0f, hits[i].distance - Skin) );

                blocked = true;
            }

            block.position += dir * allowed;

           

            if ( blocked ) yield break;   

            remaining -= step;

            yield return null;
        }
    }





}
using System;
using System.Collections;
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




    void Start()
    {
        collider = GetComponent<Collider2D>();

        filter = new ContactFilter2D();

        filter.useTriggers = false;

        filter.useLayerMask = true;

        filter.SetLayerMask(WallLayers);

        filter.SetLayerMask(LockableLayers);

    
    }





    void IGrab.Grabbed( GrapplingHook grapplingHook )
    {
        StopAllCoroutines();

         //enabled = false;

        //grapplingHook.dragging = true;
        
        StartCoroutine( Pull (grapplingHook) );
    }

    IEnumerator Pull( GrapplingHook grapplingHook )
    {
        Transform block = transform.parent;


        Vector3 dir = grapplingHook.transform.position - block.position;

        dir.z = 0f;

        dir.Normalize();


        float remaining = Distance;

        while ( remaining > 0f )
        {
            float step = Mathf.Min( PullSpeed * Time.deltaTime, remaining );

            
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

            Physics2D.SyncTransforms();

            if ( blocked ) yield break;   

            remaining -= step;

            yield return null;
        }
    }





}
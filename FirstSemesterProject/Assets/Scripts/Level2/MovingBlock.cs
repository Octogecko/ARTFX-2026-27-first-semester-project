using System;
using UnityEngine;



public class MovableBlock : MonoBehaviour, IEnemyMovement, IGrab
{
   
    [SerializeField] private float speedMultiplier = 0.001f;
    
    [SerializeField] private float acceleration = 5f;

    [SerializeField] private float TargetSpeed = 5f;

    [SerializeField] private float weight = 5f;

    [SerializeField] private bool grabbed;


    private Rigidbody2D rb;

    private GameObject targetObject;

    private bool dragging = false;

   
    public float CurrentSpeed { get; private set; }



    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;

        grapplingHook.dragging = true;

       

    }



    private void DragEnemy ( GameObject targetObject )
    {
        if  ( grabbed = true )
        {
            acceleration = -55555f;

            Console.WriteLine(" its working ");
        }
    }
    

    private void Start()
    {
        GetComponent<Rigidbody2D>();

        CurrentSpeed = 0f;
    }

    public void Update()
    {
        if (targetObject != null && targetObject.CompareTag("Enemy") && !dragging)
        {
            DragEnemy(targetObject);

            Console.WriteLine(" its working ");
        }
    }

    public void Pull ( Vector2 direction, float hookSpeed)
    {
        float targetSpeed = hookSpeed * CurrentSpeed;

        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        rb.MovePosition(rb.position + direction.normalized * CurrentSpeed * Time.deltaTime);

        Console.WriteLine(" its working ");
    }



   


    public void SetMovementEnabled(bool enabled)
    {
        CurrentSpeed = 0f;
    }
}


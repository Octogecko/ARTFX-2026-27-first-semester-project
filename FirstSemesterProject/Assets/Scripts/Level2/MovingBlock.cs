using System.Reflection.Metadata;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Tilemaps;


public class MovableBlock : MonoBehaviour, IEnemyMovement
{
   
    [SerializeField] private float speedMultiplier = 0.001f;
    
    [SerializeField] private float acceleration = 0.0001f;

    [SerializeField] private float weight = 5f;


    [SerializeField] private bool grabbed;


    private Rigidbody2D rb;
    public float CurrentSpeed { get; private set; }

    private void Start()
    {
        GetComponent<Rigidbody2D>();

        CurrentSpeed = 0f;
    }

    public void Update()
    {
        
    }

    public void Pull ( Vector2 direction, float hookSpeed)
    {
        float targetSpeed = hookSpeed * CurrentSpeed;

        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        rb.MovePosition(rb.position + direction.normalized * CurrentSpeed * Time.deltaTime);
    }



   


    public void SetMovementEnabled(bool enabled)
    {
        CurrentSpeed = 0f;
    }
}


using UnityEditor.Experimental.GraphView;
using UnityEngine;


public class MovableBlock : MonoBehaviour, IEnemyMovement
{
   
    [SerializeField] private float speedMultiplier = 0.25f;
    
    [SerializeField] private float acceleration = 3f;

    [SerializeField] private float weight = -15f;

   [SerializeField] private GameObject grapplingHook;

    [SerializeField] private bool grabbed;


    private Rigidbody2D rb;
    public float CurrentSpeed { get; private set; }

    private void Start()
    {
        GetComponent<Rigidbody2D>();

        CurrentSpeed = 0f;
    }

    private void Update()
    {

    }

    public void Pull ( Vector2 direction, float hookSpeed)
    {
        float targetSpeed = hookSpeed * speedMultiplier;

        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        rb.MovePosition(rb.position + direction.normalized * CurrentSpeed * Time.deltaTime);
    }



   


    public void SetMovementEnabled(bool enabled)
    {
        CurrentSpeed = 0f;
    }
}


using System.Linq;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    public float range;
    public float expandSpeed;
    [SerializeField] float xOffset;
    [SerializeField] float boxHeight = 2;
    [SerializeField] float endingWallDistance = 1f;
    [SerializeField] LayerMask lockableObjects;
    [SerializeField] LayerMask walls;
    [SerializeField] GameObject RemoveVFX;
    [SerializeField] Sprite CloseHand;

    private SpriteRenderer spriteRenderer;
    private GameObject player;
    private PlayerMovement playerMouv;
    private Rigidbody2D _rb;

    private Vector3 target;
    private GameObject targetObject;
    private float distanceToTarget;
    private float distanceGrappleToTarget;
    public bool dragging = false;
    public bool approaching = false;
    private float opposite;
    private float adjacent;
    private float alpha;
    private bool reachedTarget = false;
    private bool endOfGrapple = false;

    private void Start()
    {

        _rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
                gameObject.layer = player.layer;
        playerMouv = player.GetComponent<PlayerMovement>();

        if (CameraMovement.state == CameraMovement.CameraState.AIMING && targetObject == null)
        {
            target = player.GetComponent<PlayerMovement>().crosshair.transform.position;
        }
        else if (targetObject == null || targetObject.CompareTag("Wall"))
        {
            if (player.GetComponent<PlayerMovement>().movementDirection == Vector2.zero)
            {

                target = transform.position + (Vector3)playerMouv.SpriteDirection.normalized * range;
            }
            else
            {

                target = transform.position + (Vector3)playerMouv.movementDirection.normalized * range;
            }
        }

        else
        {
            target = targetObject.transform.position;
        }

        //if (!targetObject) targetObject = ClosestLockableGameObject();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        transform.localPosition = new Vector3(xOffset, transform.localPosition.y);
        //Hand orientation
        alpha = Vector2.SignedAngle(Vector2.right, playerMouv.movementDirection.normalized);
        spriteRenderer.gameObject.transform.rotation = Quaternion.Euler(0, 0, alpha);
        if (Mathf.Abs(alpha) > 90)
        {
            spriteRenderer.flipY = true;
        }
    }
    void Update()
    {

        if (targetObject != null)
        {
            distanceToTarget = Vector3.Distance(targetObject.transform.position, transform.parent.position);
        }
        else
        {
            distanceToTarget = Vector3.Distance(target, transform.parent.position);
        }
        distanceGrappleToTarget = Vector3.Distance(transform.parent.position, transform.position);



        if (endOfGrapple)
        {
            DestroyGrapple();
        }
        else if (!reachedTarget)
        {
            transform.Translate(-(transform.position - (targetObject != null ? targetObject.transform.position : target)).normalized * expandSpeed * Time.deltaTime);
        }

        if (distanceGrappleToTarget >= distanceToTarget && (targetObject == null || !targetObject.CompareTag("Wall")))
        {
            endOfGrapple = true;
            transform.rotation = Quaternion.Euler(0, 0, transform.rotation.z + 180);
            if (targetObject != null && !targetObject.CompareTag("Wall"))
            {
                targetObject.GetComponent<IGrab>().Grabbed(this);
            }
        }



        
        if ( Vector3.Distance(transform.position, player.transform.position) <= endingWallDistance && reachedTarget)
        {
            if (targetObject != null) targetObject.transform.SetParent(null);
            DestroyGrapple();
        }
    }

    public void DestroyGrapple()
    {
        Instantiate(RemoveVFX, transform.position, transform.rotation);
        Destroy(gameObject);
    }
    private void FixedUpdate()
    {
        if (dragging)
        {
            targetObject.transform.SetParent(gameObject.transform);
            transform.Translate(-(transform.position - player.transform.position).normalized * expandSpeed * Time.deltaTime);
        }

        if (approaching)
        {

            if ( player.layer == 11 )
            {
            player.layer = 12;
            }
            player.transform.position += -(player.transform.position - transform.position).normalized * expandSpeed * Time.fixedDeltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ( !collision.gameObject.CompareTag ("Layer2 ( player collision )"))
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                spriteRenderer.sprite = CloseHand;
                reachedTarget = true;   
                collision.gameObject.GetComponent<IGrab>().Grabbed(this);
            }
            else if (collision.gameObject.layer == 3 ) // 3 => Lockabke
            {   


                spriteRenderer.sprite = CloseHand;
                reachedTarget = true; 
                targetObject = collision.gameObject;
                collision.gameObject.GetComponent<IGrab>().Grabbed(this);
                    
            }
            else if (collision.tag != "Player" && collision.gameObject.transform.parent != player.transform)
            {
        Debug.Log(collision.name);
                DestroyGrapple();
            } 
        }
    }

    private void OnDestroy()
    {
        if ( player.layer == 12 )
        {
            player.layer = 11;
        }
        player.GetComponent<PlayerMovement>().enabled = true;
        if (targetObject != null && targetObject.CompareTag("Enemy"))
        {
            targetObject.GetComponent<IEnemyMovement>().SetMovementEnabled(true);
        }
    }

    private GameObject ClosestLockableGameObject()
    {
        Collider2D[] objects = Physics2D.OverlapBoxAll(transform.position - (Vector3)playerMouv.movementDirection.normalized * (range / 2), new Vector2(range, boxHeight), transform.rotation.eulerAngles.z, lockableObjects).Concat(Physics2D.OverlapBoxAll(transform.position - (Vector3)playerMouv.movementDirection.normalized * (range / 2), new Vector2(range, 0.72f), transform.rotation.eulerAngles.z, walls)).ToArray();
        if (objects.Length == 0)
        {
            return null;
        }

        Collider2D closestObject = objects[0];
        float lowestDistance = (transform.position - objects[0].transform.position).magnitude;
        foreach (Collider2D collider in objects)
        {
            float currentDistance = (transform.position - collider.transform.position).magnitude;
            if (currentDistance < lowestDistance)
            {
                closestObject = collider;
                lowestDistance = currentDistance;
            }
        }

        return closestObject.gameObject;
    }

    public void SetTarget(GameObject newTarget)
    {
        targetObject = newTarget;
    }
}

using System.Linq;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    public float range;
    public float expandSpeed;
    [SerializeField] float xOffset;
    [SerializeField] float boxHeight = 2;
    [SerializeField] float endingEnemyDistance = 1f;
    [SerializeField] float endingWallDistance = 1f;
    [SerializeField] LayerMask lockableObjects;
    [SerializeField] LayerMask walls;

    private SpriteRenderer spriteRenderer;
    private GameObject player;
    private PlayerMovement playerMouv;

    private Vector3 target;
    private GameObject targetObject;
    private float distanceToTarget;
    public bool dragging = false;
    public bool approaching = false;
    private float opposite;
    private float adjacent;
    private float alpha;
    private bool reachedTarget = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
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
        spriteRenderer = GetComponent<SpriteRenderer>();
        transform.localPosition = new Vector3(xOffset, transform.localPosition.y);
    }

    void Update()
    {
        transform.position = player.transform.position;

        if (targetObject != null)
        {
            distanceToTarget = Vector3.Distance(targetObject.transform.position, transform.position);
        }
        else
        {
            distanceToTarget = Vector3.Distance(target, transform.position);
        }

        if (reachedTarget)
        {
            spriteRenderer.size = new Vector2(spriteRenderer.size.x + expandSpeed * Time.deltaTime, spriteRenderer.size.y);
        }
        else
        {
            spriteRenderer.size = new Vector2(spriteRenderer.size.x - expandSpeed * Time.deltaTime, spriteRenderer.size.y);
        }
        if (Mathf.Abs(spriteRenderer.size.x) >= distanceToTarget && (targetObject == null || !targetObject.CompareTag("Wall")))
        {
            reachedTarget = true;
            if (targetObject != null && !targetObject.CompareTag("Wall"))
            {
                targetObject.GetComponent<IGrab>().Grabbed(this);
            }
        }

        opposite = transform.position.y - target.y;
        adjacent = transform.position.x - target.x;
        alpha = Mathf.Atan2(opposite, adjacent) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, alpha);

        
        if (Mathf.Abs(spriteRenderer.size.x) < 1 && reachedTarget)
        {
            Destroy(transform.parent.gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (targetObject && dragging && distanceToTarget > endingEnemyDistance)
        {
            targetObject.transform.position += transform.right * expandSpeed * Time.fixedDeltaTime;
        }
        else if (dragging && distanceToTarget < endingEnemyDistance)
        {
            dragging = false;
        }

        if (approaching && distanceToTarget > endingWallDistance)
        {
            player.transform.position -= transform.right * expandSpeed * Time.fixedDeltaTime;
        }
        else if (approaching && distanceToTarget <= endingWallDistance)
        {
            approaching = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            reachedTarget = true;
            collision.gameObject.GetComponent<IGrab>().Grabbed(this);
        }
        else if (collision.gameObject.layer == 3 ) // 3 =< Lockabke
        {
            reachedTarget = true; 
            targetObject = collision.gameObject;
            collision.gameObject.GetComponent<IGrab>().Grabbed(this);
        }
    }

    private void OnDestroy()
    {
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

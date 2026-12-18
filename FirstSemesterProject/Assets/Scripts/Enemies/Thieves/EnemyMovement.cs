using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour, IEnemyMovement, IGrab
{
    public Vector3[] waypoints;
    public int startingWaypoint;
    [SerializeField] private float minDistanceFromWaypoint = 0.5f;
    [SerializeField] private float minDistanceFromPlayer = 5f;
    [SerializeField] private float speed = 3f;
    private int waypoint;
    private GameObject player;
    private Vector3 direction;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private int level = 1;
    [SerializeField] private static int[] damage = new int[] { 1, 2 };
    [SerializeField] private static int[] hp = new int[] { 2, 4 };
    [SerializeField] private bool isInvincible = false;
    [SerializeField] private float timeInvincible = 1.5f;
    [SerializeField] private float flashingSpeed = 0.2f;
    private int currentHp;


    private bool playerAggro = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        spriteRenderer = GetComponent<SpriteRenderer>();
        waypoint = startingWaypoint;
        currentHp = hp[level - 1];
    }

    void Update()
    {
        if (Vector3.Distance(waypoints[waypoint], transform.position) < minDistanceFromWaypoint)
        {
            waypoint = (waypoint == waypoints.Length - 1 ? 0 :  waypoint + 1);
        }

        if (!playerAggro && Vector3.Distance(player.transform.position, transform.position) < minDistanceFromPlayer)
        {
            playerAggro = true;
        }
        
        direction = ((playerAggro ? player.transform.position : waypoints[waypoint]) - transform.position).normalized;
    }

    private void FixedUpdate()
    {
        if (!isInvincible) transform.Translate(direction * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isInvincible)
        {
            collision.gameObject.GetComponent<PlayerLife>().Hurt(damage[level - 1]);
        }
        else if (collision.CompareTag("Scimitar"))
        {
            Hurt(1);
        }
    }
    
    private void Hurt(int damage)
    {
        if (!isInvincible)
        {
            StartCoroutine(DamageInvincibility());
            currentHp -= damage;

            if (currentHp == 0)
            {
                Destroy(gameObject);
            }
        }
    }

    void IEnemyMovement.SetMovementEnabled(bool enableMovement)
    {
        enabled = enableMovement;
    }

    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        enabled = false;
        grapplingHook.dragging = true;
    }

    private IEnumerator DamageInvincibility()
    {
        isInvincible = true;
        float invincibilityTime = 0;

        while (invincibilityTime < timeInvincible)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
            yield return new WaitForSeconds(flashingSpeed);
            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(flashingSpeed);
            invincibilityTime += flashingSpeed * 2f;
        }

        isInvincible = false;
    }
}

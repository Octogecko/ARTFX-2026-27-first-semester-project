using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour, IEnemyMovement, IGrab
{
    [Header("Patrouille")]
    [Tooltip("Rayon autour du point de départ dans lequel l'ennemi patrouille.")]
    [SerializeField] private float patrolRadius = 4f;
    [Tooltip("Temps d'arrêt (en secondes) à chaque point atteint.")]
    [SerializeField] private float waitAtPoint = 0.5f;
    [SerializeField] private float minDistanceFromWaypoint = 0.5f;
    [SerializeField] private float minDistanceFromPlayer = 5f;
    [SerializeField] private float speed = 3f;

    private Vector3 patrolCenter;
    private Vector3 patrolTarget;
    private float waitTimer;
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

    [Header("Animation")]
    [Tooltip("Cocher si le clip MOVE-side regarde vers la droite, décocher s'il regarde vers la gauche.")]
    [SerializeField] private bool sideSpriteFacesRight = true;
    [Tooltip("Évite que le perso change de direction à chaque frame en diagonale.")]
    [SerializeField] private float facingHysteresis = 1.25f;

    private Animator animator;
    private Vector2 facing = Vector2.down;
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    private bool playerAggro = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        currentHp = hp[level - 1];

        patrolCenter = transform.position;
        PickNewPatrolTarget();
    }

    void Update()
    {
        if (!playerAggro && Vector3.Distance(player.transform.position, transform.position) < minDistanceFromPlayer)
        {
            playerAggro = true;
        }

        if (playerAggro)
        {
            direction = (player.transform.position - transform.position).normalized;
        }
        else
        {
            Patrol();
        }

        UpdateAnimation();
    }

    private void Patrol()
    {
        // Pause à l'arrivée sur un point
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            direction = Vector3.zero;
            return;
        }

        if (Vector3.Distance(patrolTarget, transform.position) < minDistanceFromWaypoint)
        {
            waitTimer = waitAtPoint;
            PickNewPatrolTarget();
            direction = Vector3.zero;
            return;
        }

        direction = (patrolTarget - transform.position).normalized;
    }

    // Choisit un point au hasard dans un cercle autour du point de départ
    private void PickNewPatrolTarget()
    {
        Vector2 offset = Random.insideUnitCircle * patrolRadius;
        patrolTarget = patrolCenter + new Vector3(offset.x, offset.y, 0f);
    }

    private void UpdateAnimation()
    {
        bool isMoving = !isInvincible && direction.sqrMagnitude > 0.0001f;

        if (isMoving) UpdateFacing(direction);

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetFloat(MoveXHash, facing.x);
        animator.SetFloat(MoveYHash, facing.y);
        bool movingSideways = isMoving && facing.x != 0f;
        spriteRenderer.flipX = movingSideways && ((facing.x < 0f) == sideSpriteFacesRight);
    }

    private void UpdateFacing(Vector2 dir)
    {
        float ax = Mathf.Abs(dir.x);
        float ay = Mathf.Abs(dir.y);
        bool currentlyHorizontal = facing.x != 0f;
        bool horizontal = currentlyHorizontal ? ax * facingHysteresis >= ay : ax > ay * facingHysteresis;

        facing = horizontal ? new Vector2(Mathf.Sign(dir.x), 0f) : new Vector2(0f, Mathf.Sign(dir.y));
    }

    private void OnDisable()
    {
        if (animator != null) animator.SetBool(IsMovingHash, false);
        if (spriteRenderer != null) spriteRenderer.flipX = false;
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

    // Affiche la zone de patrouille dans la vue Scene quand l'ennemi est sélectionné
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? patrolCenter : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, patrolRadius);
    }
}
    
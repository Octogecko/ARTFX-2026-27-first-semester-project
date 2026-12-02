using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Scimitar : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Animator animator;
    [Header("Scimitar References")]
    [SerializeField] private Collider2D attackCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Attack Settings")]
    [SerializeField] private float attackDuration = 0.6f;
    [SerializeField] private float playerLockDuringAttack = 0.35f;
    [SerializeField] private float hitCooldown = 0.2f;
    [SerializeField] private float missCooldown = 0.5f;
    [SerializeField] private LayerMask ignoredAttackLayers;
    [Header("Combo System")]
    [SerializeField] private string attackAnimation = "swing";
    [SerializeField] private string backSwingAnimation = "backSwing";
    [SerializeField] private float comboDuration = 1.0f;
    private Coroutine comboCoroutine;
    public bool nextAttackIsBackSwing = false;
    private bool currentAttackIsBackSwing = false;
    
    private float nextAttackTime = 0f;
    private bool hasHitSomething = false;
    private bool _attacking = false;

    public bool attacking
    {
        get => _attacking;
        set
        {
            Debug.Log($"ATTACKING CHANGED TO {value}\n{Environment.StackTrace}");
            _attacking = value;
        }
    }
    public bool attackActive = false;
    private void Start()
    {
        attackCollider.enabled = false;
        spriteRenderer.enabled = false;
    }
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!attackActive) return;

        // Ignore player's own colliders
        if (other.transform.root == player.root) return;

        // Ignore selected layer
        if (((1 << other.gameObject.layer) & ignoredAttackLayers) != 0)
            return;

        hasHitSomething = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!attackActive) return;

        if (other.transform.root == player.root) return;

        if (((1 << other.gameObject.layer) & ignoredAttackLayers) != 0)
            return;

        hasHitSomething = true;
    }

    public void Attack()
    {
        if (comboCoroutine != null)
        {
            StopCoroutine(comboCoroutine);
            comboCoroutine = null;
        }
        if (attackActive || Time.time < nextAttackTime)
            return;

        if (player == null)
        {
            Debug.LogError("Player Transform is not assigned in Scimitar Inspector!", this);
            return;
        }

        if (animator == null)
        {
            Debug.LogError("Animator component not found on Scimitar!", this);
            return;
        }

        PlayerMovement movement = player.GetComponent<PlayerMovement>();

        if (movement == null)
        {
            Debug.LogError("PlayerMovement component not found!", this);
            return;
        }
        hasHitSomething = false;
        attackActive = true;

        Vector2 attackDirection = movement.SpriteDirection;
        transform.parent.transform.rotation = Quaternion.Euler(0, 0, attackDirection.y * -90 + (attackDirection.x > 0 ? 0 : 1) * 180);
        movement.ApplyAttackBoost(attackDirection);
        Debug.Log("Attack boost applied in " + attackDirection);
        movement.HandleAttackLock(playerLockDuringAttack);

        currentAttackIsBackSwing = nextAttackIsBackSwing;
        attackCollider.enabled = true;
        spriteRenderer.enabled = true;
        if (currentAttackIsBackSwing)
        {
            Debug.Log("Current Attack is BackSwing");
            animator.Play(backSwingAnimation, 0, 0f);
            nextAttackIsBackSwing = false;
        }
        else
        {
            Debug.Log("Current Attack is Swing");
            animator.Play(attackAnimation, 0, 0f);
            nextAttackIsBackSwing = true;
        }
        StartCoroutine(StopAttacking());
    }
    private IEnumerator StopAttacking()
    {
        yield return new WaitForSeconds(attackDuration);

        attackActive = false;

        Debug.Log("HasHitSomething: " + hasHitSomething);
        Debug.Log("CurrentAttackIsBackSwing: " + currentAttackIsBackSwing);

        if (hasHitSomething && !currentAttackIsBackSwing)
        {
            if (comboCoroutine != null)
            {
                StopCoroutine(comboCoroutine);
            }

            comboCoroutine = StartCoroutine(ResetCombo(comboDuration));
        }
        else if (!hasHitSomething)
        {
            nextAttackIsBackSwing = false;

            if (comboCoroutine != null)
            {
                StopCoroutine(comboCoroutine);
                comboCoroutine = null;
            }
        }

        float cooldown = hasHitSomething ? hitCooldown : missCooldown;
        nextAttackTime = Time.time + cooldown;

        attackCollider.enabled = false;
        spriteRenderer.enabled = false;
    }
    private IEnumerator ResetCombo(float comboDuration)
    {
        Debug.Log("ResetCombo STARTED!");
        yield return new WaitForSeconds(comboDuration);

        nextAttackIsBackSwing = false;
        comboCoroutine = null;

        Debug.Log("Combo expired!");
    }
}
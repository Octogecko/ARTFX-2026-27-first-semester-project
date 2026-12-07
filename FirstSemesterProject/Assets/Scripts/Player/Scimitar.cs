using System;
using System.Collections;
using UnityEngine;

public class Scimitar : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D _rb;
    private Animator animator;

    [Header("Attack Settings")]
    [SerializeField] private float attackDuration = 0.6f;
    [SerializeField] private float playerLockDuringAttack = 0.35f;
    [SerializeField] private float hitCooldown = 0.2f;
    [SerializeField] private float missCooldown = 0.5f;
    [SerializeField] private LayerMask ignoredAttackLayers;
    [Header("Combo System")]
    [SerializeField] private string attackAnimation = "swing";
    [SerializeField] private string backSwingAnimation = "backSwing";

    private bool nextAttackIsBackSwing = false;
    private bool currentAttackIsBackSwing = false;
    
    private float nextAttackTime = 0f;
    private bool hasHitSomething = false;
    public bool attacking = false;
    public bool attackActive = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!attacking) return;

        // Ignore player's own colliders
        if (other.transform.root == player.root) return;

        // Ignore selected layer
        if (((1 << other.gameObject.layer) & ignoredAttackLayers) != 0)
            return;

        hasHitSomething = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!attacking) return;

        if (other.transform.root == player.root) return;

        if (((1 << other.gameObject.layer) & ignoredAttackLayers) != 0)
            return;

        hasHitSomething = true;
    }

    public void Attack()
    {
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
        attacking = true;


        Vector2 attackDirection = player.GetComponent<PlayerMovement>().SpriteDirection;
        float angle;
        if (attackDirection == Vector2.down)
        {
            angle = -90f;
        }
        else
        {
            angle = Vector2.Angle(player.transform.right, attackDirection);
        }
        transform.parent.rotation = Quaternion.Euler(0, 0, angle);
        movement.ApplyAttackBoost(attackDirection);
        movement.HandleAttackLock(playerLockDuringAttack);

        currentAttackIsBackSwing = nextAttackIsBackSwing;
        gameObject.SetActive(true);
        if (currentAttackIsBackSwing)
        {
            Debug.Log("Current Attack is BackSwing");
            animator.Play(backSwingAnimation, 0, 0f);
            nextAttackIsBackSwing = false;
        }
        else
        {
            Debug.Log("Current Attack is BackSwing");
            animator.Play(attackAnimation, 0, 0f);
        }


        StartCoroutine(StopAttacking());
    }

    private IEnumerator StopAttacking()
    {
        yield return new WaitForSeconds(attackDuration);

        attackActive = false;

        if (hasHitSomething)
        {
            // Only a successful normal attack enables BackSwing
            if (!currentAttackIsBackSwing)
            {
                nextAttackIsBackSwing = true;
            }
        }
        else
        {
            // A missed attack resets the combo
            nextAttackIsBackSwing = false;
        }

        float cooldown = hasHitSomething ? hitCooldown : missCooldown;

        nextAttackTime = Time.time + cooldown;

        gameObject.SetActive(false);
    }
}
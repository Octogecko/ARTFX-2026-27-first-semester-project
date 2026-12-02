
using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed & direction")]

    private float speed;
    [SerializeField] private float baseSpeed = 3f;
    [SerializeField] private float maxSpeed = 6f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 10f;
    private Vector2 direction;
    private bool accelerating = false;
    private bool slowingDown = false;
    private bool nowCardinal = false;
    private bool wasDiagonal = false;
    private bool returningStick = false;
    private bool canMove = true;
    private float lastMagnitude = 0f;

    [Header("Time")]

    [SerializeField] private float timeBeforeDirectionChange = 0.08f;
    private float changeTimer;
    private bool isChanging = false;
    private Vector2 changingDirection;

    [Header("Switches")]

    [SerializeField] private bool grapplingHookUnlocked;

    [Header("Grappling Hook")]

    [SerializeField] private GameObject grapplingHook;
    [SerializeField] private GameObject crosshair; 
    [SerializeField] private float hookCooldown = 1f;
    [SerializeField] private float hookTimeSinceUsed = 0f;
    [SerializeField] private float[] range = new float[] { 5f, 6f, 7f, 8f };
    [SerializeField] private int grapplingHookLevel = 1;
    
    [Header("Attack Momentum")]
    [SerializeField] private float attackBoost = 5f;
    [SerializeField] private float attackBoostDuration = 0.15f;

    private Vector2 animationDirection;
    private Vector2 attackVelocity;
    private float attackBoostTimer;

    [Header("Animation")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private Transform playerVisuals;

    [Header("References")]
    [SerializeField] private GameObject directionIndicator;
    public GameObject PauseMenu;
    private Rigidbody2D _rb;
    private Scimitar scimitar;
    private Coroutine attackLockCoroutine;

    private void Start()
    {
        Cursor.visible = false; // This SHOULD move

        _rb = GetComponent<Rigidbody2D>();
        scimitar = transform.GetChild(0).GetComponent<Scimitar>();
        speed = baseSpeed;
        Debug.Log("STARTUP attacking: " + scimitar.attacking);
    }


    private void Update()
    {
        if (isChanging)
        {
            changeTimer -= Time.deltaTime;

            if (changeTimer <= 0)
            {
                ChangeDirection(changingDirection);
                isChanging = false;
            }
        }

        if (accelerating)
        {
            if (speed < maxSpeed)
            {
                speed += acceleration * Time.deltaTime;
            }
        }
        else if (slowingDown)
        {
            if (speed > 0)
            {
                speed -= deceleration * Time.deltaTime;
            }
            else
            {
                direction = Vector2.zero;
                speed = baseSpeed;
                slowingDown = false;
                // GetComponent<Animator>().SetBool("walking", false);
            }
        }
        UpdateAnimation();
        UpdateGrapplingHookCooldown();
    }

    private void FixedUpdate()
    {
        if (scimitar.attackActive)
        {
            if (attackBoostTimer > 0)
            {
                attackBoostTimer -= Time.fixedDeltaTime;

                _rb.MovePosition(_rb.position + attackVelocity * Time.fixedDeltaTime);
            }

            return;
        }

        _rb.MovePosition(_rb.position + direction.normalized * speed * Time.fixedDeltaTime);
    }
    private void LateUpdate()
    {
        playerVisuals.rotation = Quaternion.identity;
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        if (canMove && !scimitar.attacking)
        {
            Vector2 input = context.ReadValue<Vector2>();

            if (context.started)
            {
                speed = baseSpeed;
                // GetComponent<Animator>().SetBool("walking", true);
            }

            if (!context.canceled && input != Vector2.zero)
            {
                CameraMovement.state = CameraMovement.CameraState.MOVING;

                slowingDown = false;
                accelerating = true;
                wasDiagonal = direction.x != 0 && direction.y != 0;
                nowCardinal = (input.x == 0) != (input.y == 0);
                returningStick = input.magnitude < lastMagnitude - 0.01f;
                lastMagnitude = input.magnitude;

                if ((wasDiagonal && nowCardinal) || returningStick)
                {
                    changingDirection = input;
                    changeTimer = timeBeforeDirectionChange;
                    isChanging = true;
                }
                else
                {
                    isChanging = false;
                    ChangeDirection(input);
                }
            }
            else
            {
                CameraMovement.state = CameraMovement.CameraState.NORMAL;
                lastMagnitude = 0f;
                isChanging = false;
                slowingDown = true;
                accelerating = false;
            }
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && CameraMovement.state != CameraMovement.CameraState.AIMING)
        {
            scimitar.Attack();
        }
    }
    public void HandleAttackLock(float lockDuration)
    {
        if (attackLockCoroutine != null)
        {
            StopCoroutine(attackLockCoroutine);
        }

        scimitar.attacking = true;
        LockMovement();

        attackLockCoroutine = StartCoroutine(AttackLockTimer(lockDuration));
    }

    private IEnumerator AttackLockTimer(float lockDuration)
    {
        yield return new WaitForSeconds(lockDuration);

        scimitar.attacking = false;
        attackLockCoroutine = null;
    }
    public void ApplyAttackBoost(Vector2 attackDirection, float multiplier = 1f)
    {
        accelerating = false;
        slowingDown = false;
        isChanging = false;

        attackVelocity = attackDirection.normalized * attackBoost * multiplier;
        attackBoostTimer = attackBoostDuration;

        Debug.Log($"BOOST SET: Timer = {attackBoostTimer}, Velocity = {attackVelocity}");
    }
    public void LockMovement()
    {
        direction = Vector2.zero;

        accelerating = false;
        slowingDown = false;
        isChanging = false;

        lastMagnitude = 0f;
        speed = baseSpeed;
    }
    private void UpdateAnimation()
    {
        if (CameraMovement.state == CameraMovement.CameraState.AIMING)
        {
            UpdateAimAnimation();
            return;
        }
        if (direction == Vector2.zero)
        {
            playerAnimator.SetBool("IsMoving", false);
            directionIndicator.SetActive(false);
            return;
        }

        playerAnimator.SetBool("IsMoving", true);
        directionIndicator.SetActive(true);

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            playerAnimator.SetInteger("MoveY", 0);

            playerSprite.flipX = direction.x > 0;
        }
        else
        {
            playerAnimator.SetInteger("MoveY", direction.y > 0 ? 1 : -1);
        }
    }
    private void UpdateAimAnimation()
    {
        float angle = transform.eulerAngles.z;
        angle = (angle + 360f) % 360f;

        playerAnimator.SetBool("IsMoving", false);

        playerAnimator.SetBool("AimSide", false);
        playerAnimator.SetBool("AimUp", false);
        playerAnimator.SetBool("AimDown", false);

        if (angle > 45f && angle <= 135f)
        {
            playerAnimator.SetBool("AimSide", false);
            playerAnimator.SetBool("AimUp", true);
            playerAnimator.SetBool("AimDown", false);
        }
        if (angle > 225f && angle <= 315f)
        {
            playerAnimator.SetBool("AimSide", false);
            playerAnimator.SetBool("AimUp", false);
            playerAnimator.SetBool("AimDown", true);
        }
        if (angle > 135f && angle <= 225f || angle > 315f || angle <= 45f)
        {
            playerAnimator.SetBool("AimSide", true);
            playerAnimator.SetBool("AimUp", false);
            playerAnimator.SetBool("AimDown", false);
        }
        if (angle > 315f || angle <= 45f)
            playerSprite.flipX = true;
        else
            playerSprite.flipX = false;
    }
    public void OnGrapplingHook(InputAction.CallbackContext context)
    {
        if (context.started && grapplingHookUnlocked && hookTimeSinceUsed == 0)
        {
            hookTimeSinceUsed += Time.deltaTime;
            GameObject hook = Instantiate(grapplingHook, transform.position, transform.rotation);
            hook.GetComponentInChildren<GrapplingHook>().range = range[grapplingHookLevel];
            GameObject locked = crosshair.GetComponentInChildren<AimingCrosshairMovement>().lockedObject;
            if (CameraMovement.state == CameraMovement.CameraState.AIMING && locked != null)
            {
                hook.GetComponentInChildren<GrapplingHook>().SetTarget(locked);
            }
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            PauseMenu.SetActive(!PauseMenu.activeSelf);
            Time.timeScale = Convert.ToInt16(Time.timeScale == 0);
        }
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            changingDirection = Vector3.zero;
            direction = Vector3.zero;
            CameraMovement.state = CameraMovement.CameraState.AIMING;
            crosshair.SetActive(true);
            canMove = false;
            this.enabled = true;
            directionIndicator.SetActive(false);
        }
        else if (context.canceled)
        {
            CameraMovement.state = CameraMovement.CameraState.NORMAL;
            crosshair.SetActive(false);
            this.enabled = true;
            playerAnimator.SetBool("AimSide", false);
            playerAnimator.SetBool("AimDown", false);
            playerAnimator.SetBool("AimUp", false);
            canMove = true;
            directionIndicator.SetActive(true);
        }
    }

    private void ChangeDirection(Vector2 newDirection)
    {
        if (enabled && !scimitar.attacking)
        {
            direction = newDirection;
            float alpha = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, alpha);
        }
    }

    public float GetGrapplingHookRange()
    {
        return range[grapplingHookLevel];
    }

    private void UpdateGrapplingHookCooldown()
    {
        if (hookTimeSinceUsed >= hookCooldown)
        {
            hookTimeSinceUsed = 0f;
        }
        else if (hookTimeSinceUsed != 0)
        {
            hookTimeSinceUsed += Time.deltaTime;
        }
    }
}
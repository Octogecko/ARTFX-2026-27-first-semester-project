using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed & direction")]

    private float speed;
    [SerializeField] private float baseSpeed = 3f;
    [SerializeField] private float maxSpeed = 6f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 10f;
    public Vector2 movementDirection;
    public Vector2 SpriteDirection;
    private bool accelerating = false;
    private bool slowingDown = false;
    private bool nowCardinal = false;
    private bool wasDiagonal = false;
    private bool returningStick = false;
    private bool canMove = true;
    private float lastMagnitude = 0f;
    private Vector2 currentInputDirection;

    [Header("Time")]

    [SerializeField] private float timeBeforeDirectionChange = 0.08f;
    private float changeTimer;
    private bool isChanging = false;
    private Vector2 changingDirection;

    [Header("Switches")]

    public bool grapplingHookUnlocked;

    [Header("Grappling Hook")]

    [SerializeField] private GameObject grapplingHook;
    public GameObject crosshair;
    [SerializeField] private float hookCooldown = 1f;
    [SerializeField] private float hookTimeSinceUsed = 0f;
    [SerializeField] private float[] range = new float[] { 5f, 6f, 7f, 8f };
    [SerializeField] private int grapplingHookLevel = 1;

    [Header("Attack Momentum")]
    [SerializeField] private float attackBoost = 5f;
    [SerializeField] private float attackBoostDuration = 0.15f;
    private Vector2 previousMovementDirection;


    private Vector2 attackVelocity;
    private float attackBoostTimer;

    [Header("Animation")]
    private Animator playerAnimator;
    private SpriteRenderer playerSprite;

    [Header("References")]
    private GameObject directionIndicator;
    public GameObject PauseMenu;
    private Rigidbody2D _rb;
    private Scimitar scimitar;
    private Coroutine attackLockCoroutine;


    private bool cinematicLock = false;
    private void Start()
    {
        Cursor.visible = false;

        _rb = GetComponent<Rigidbody2D>();
        directionIndicator = transform.GetChild(1).GetChild(0).gameObject;
        scimitar = transform.GetChild(0).GetChild(0).GetComponent<Scimitar>();
        scimitar.gameObject.SetActive(false);
        speed = baseSpeed;
        Debug.Log("STARTUP attacking: " + scimitar.attacking);


        playerAnimator = GetComponent<Animator>();
        playerSprite = GetComponent<SpriteRenderer>();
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

                UpdateMovementState();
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
                movementDirection = Vector2.zero;
                speed = baseSpeed;
                slowingDown = false;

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
        if (canMove && !scimitar.attackActive)
        {
            _rb.MovePosition(_rb.position + movementDirection.normalized * speed * Time.fixedDeltaTime);
        }

        
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        UpdateDirectionIndicator(input);
        currentInputDirection = input;
        if (!canMove || scimitar.attacking)
            return;

        if (context.started)
        {
            speed = baseSpeed;
            transform.GetChild(3).GetComponent<ParticleSystem>().Play();
        }
        if (context.canceled)
        {
            transform.GetChild(3).GetComponent<ParticleSystem>().Stop();
        }
        if (!context.canceled && input != Vector2.zero)
        {
            CameraMovement.state = CameraMovement.CameraState.MOVING;
            slowingDown = false;
            accelerating = true;
            wasDiagonal = movementDirection.x != 0 && movementDirection.y != 0;
            nowCardinal = (input.x == 0) != (input.y == 0);
            returningStick = input.magnitude < lastMagnitude - 0.01f;
            lastMagnitude = input.magnitude;

            if ((wasDiagonal && nowCardinal) || returningStick)
            {
                changeTimer = timeBeforeDirectionChange;
                changingDirection = input;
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
            isChanging = false;
            CameraMovement.state = CameraMovement.CameraState.NORMAL;
            lastMagnitude = 0f;
            slowingDown = true;
            accelerating = false;
        }
    }
    private void UpdateMovementState()
    {
        if (movementDirection != Vector2.zero)
        {
            CameraMovement.state = CameraMovement.CameraState.MOVING;
            directionIndicator.SetActive(true);
        }
        else
        {
            CameraMovement.state = CameraMovement.CameraState.NORMAL;
            directionIndicator.SetActive(false);
        }
    }
    private void UpdateDirectionIndicator(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        float alpha = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        directionIndicator.transform.parent.rotation = Quaternion.Euler(0, 0, alpha);
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (cinematicLock) return;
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
        if (cinematicLock) yield break;
        canMove = true;

        movementDirection = currentInputDirection;

        if (currentInputDirection != Vector2.zero)
        {
            accelerating = true;
            slowingDown = false;
        }
        else
        {
            movementDirection = Vector2.zero;
            accelerating = false;
            slowingDown = false;
        }

        UpdateDirectionIndicator(movementDirection);
        UpdateMovementState();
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

        movementDirection = Vector2.zero;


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
        if (movementDirection == Vector2.zero)
        {
            playerAnimator.SetBool("IsMoving", false);
            directionIndicator.SetActive(false);
            return;
        }

        GetComponent<Animator>().SetBool("IsMoving", true);
        directionIndicator.SetActive(true);

        if (Mathf.Abs(movementDirection.x) > Mathf.Abs(movementDirection.y))
        {
            playerAnimator.SetInteger("MoveY", 0);

            playerSprite.flipX = movementDirection.x > 0;

        }
        else
        {
            playerAnimator.SetInteger("MoveY", movementDirection.y > 0 ? 1 : -1);
        }
        if (playerAnimator.GetInteger("MoveY") == 0)
        {
            SpriteDirection = new Vector2(playerSprite.flipX ? 1f : -1f, 0);
        }
        else
        {
            SpriteDirection = new Vector2(0, playerAnimator.GetInteger("MoveY"));
        }


    }
    private void UpdateAimAnimation()
    {
        float angle = transform.GetChild(1).eulerAngles.z;
        float opposite = crosshair.transform.position.y - transform.position.y;
        float adjacent = crosshair.transform.position.x - transform.position.x;
        angle = Mathf.Atan2(opposite, adjacent) * Mathf.Rad2Deg;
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
        if (cinematicLock) return;
        if (context.started && grapplingHookUnlocked && hookTimeSinceUsed == 0)
        {
            hookTimeSinceUsed += Time.deltaTime;
            GameObject hook = Instantiate(grapplingHook, transform.position, Quaternion.Euler(0,0,0));
            hook.GetComponentInChildren<GrapplingHook>().range = range[grapplingHookLevel];
            GameObject locked = crosshair.GetComponentInChildren<AimingCrosshairMovement>().lockedObject;
            if (CameraMovement.state == CameraMovement.CameraState.AIMING && locked != null)
            {
                hook.GetComponentInChildren<GrapplingHook>().SetTarget(locked);
            }
            hook.layer = gameObject.layer;
            foreach (Transform child in hook.GetComponentInChildren<Transform>(true))
            {
                child.gameObject.layer = gameObject.layer;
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
        if (cinematicLock) return;
        if (context.started)
        {
            CameraMovement.state = CameraMovement.CameraState.AIMING;
            crosshair.SetActive(true);
            canMove = false;

            currentInputDirection = Vector2.zero;
            movementDirection = Vector2.zero;

            accelerating = false;
            slowingDown = false;
            isChanging = false;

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
            movementDirection = Vector2.zero;
            directionIndicator.SetActive(true);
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

    private void ChangeDirection(Vector2 newDirection)
    {
        if (enabled && !scimitar.attacking)
        {
            GetComponent<CollisionHandler>().resetPosition = transform.position;
            movementDirection = newDirection;
            float alpha = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;
            directionIndicator.transform.parent.rotation = Quaternion.Euler(0, 0, alpha);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Djinn")
        {
            grapplingHookUnlocked = true;
            Destroy(collision.gameObject);
        }
    }




    public void SetCinematicLock(bool locked)
    {
        cinematicLock = locked;

        if (locked)
        {
            // Si le joueur visait, on annule la visée
            if (CameraMovement.state == CameraMovement.CameraState.AIMING)
            {
                crosshair.SetActive(false);
                playerAnimator.SetBool("AimSide", false);
                playerAnimator.SetBool("AimDown", false);
                playerAnimator.SetBool("AimUp", false);
            }

            LockMovement();
            canMove = false;
            CameraMovement.state = CameraMovement.CameraState.NORMAL;
            transform.GetChild(3).GetComponent<ParticleSystem>().Stop();
            directionIndicator.SetActive(false);
        }
        else
        {
            canMove = true;
            movementDirection = currentInputDirection;   // reprend si une touche est maintenue
            accelerating = currentInputDirection != Vector2.zero;
            slowingDown = false;
            UpdateMovementState();
        }
    }
}
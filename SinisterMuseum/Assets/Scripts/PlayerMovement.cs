using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    private PlayerInput playerInput;
    private Animator animator;
    [SerializeField] private string currentAnimation = "";
    [SerializeField] private Camera Camera;
    [SerializeField] private Rigidbody rb;

    [SerializeField] private bool team;

    [Header("Gem+throw")]
    public bool hasGem = false;
    [SerializeField] private GameObject gemPrefab;
    private GameObject heldGem;

    [Header("Throwing")]
    public float throwForce = 20f;
    public float ThrowArcUp = 1.5f;

    [Header("Movement")]
    private float moveSpeed;
    public float basespeed = 5f;
    public float acceleration = 20f;
    public float deceleration = 30f;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    [Header("Jumping")]
    public float jumpHeight = 3f;

    [Header("Sprint")]
    public float sprintSpeed = 10f;
    public float maxStamina = 100f;
    public float currentStamina = 50f;
    public bool canSprint = true;
    public float staminaThreshold = 10f;
    public float staminaDrainRate = 5f;
    public float staminaRegenRate = 5f;
    public float HasGemPunnisment = 10f;

    [Header("Gravity")]
    public float gravity = -9.81f;
    public float maxGravity = -25f;
    public float gravityIncreaseRate = 1.2f;
    private float currentGravity;
    private Vector3 lastMoveDirection = Vector3.forward;


    [Header("Dash")]
    [SerializeField] private float maxInvinsibleTimer = 1f;
    [SerializeField] private float invinsibleTimer;
    [SerializeField] private bool isStunned = false;
    [SerializeField] private float maxStunnedTimer = 1f;
    [SerializeField] private float stunnedTimer;
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private float dashTimer;
    [SerializeField] private bool isDashingActive = false;
    [SerializeField] private Vector3 dashDirection;
    [SerializeField] private float dashMaxCooldown = 1f;
    [SerializeField] private float dashCooldownTimer;
    [SerializeField] private bool canDash = true;


    Vector2 moveInput;
    Vector2 aimInput;
    bool isSprinting;
    bool DashingRequest;
    bool jumpRequested;
    bool throwingGemRequested;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        //ChangeAnimation("Sprint");
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        currentGravity = gravity;
        rb.useGravity = false;

        FollowTargets followTargets = Camera.main.GetComponent<FollowTargets>();
        if (followTargets != null)
        {
            followTargets.AddTarget(transform);
        }
    }

    private void Update()
    {
        CheckAnimations();

        moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
        aimInput = playerInput.actions["AimGem"].ReadValue<Vector2>();
        isSprinting = playerInput.actions["Sprint"].IsPressed();

        if (!DashingRequest && playerInput.actions["Dash"].WasPressedThisFrame())
        {
            DashingRequest = true;
        }
        else if (DashingRequest && playerInput.actions["Dash"].WasReleasedThisFrame())
        {
            DashingRequest = false;
        }

        if (!jumpRequested && playerInput.actions["Jump"].WasPressedThisFrame())
        {
            jumpRequested = true;
        }
        else if (jumpRequested && playerInput.actions["Jump"].WasReleasedThisFrame())
        {
            jumpRequested = false;
        }

        if (!throwingGemRequested && playerInput.actions["ThrowGem"].WasPressedThisFrame())
        {
            throwingGemRequested = true;
        }
        else if (throwingGemRequested && playerInput.actions["ThrowGem"].WasReleasedThisFrame())
        {
            throwingGemRequested = false;
        }


        if (invinsibleTimer > 0f)
        {
            invinsibleTimer -= Time.deltaTime;
        }
        else if (invinsibleTimer <= 0f && gameObject.tag == "invinsible")
        {
            gameObject.tag = "Player";
        }

        if (stunnedTimer > 0f)
        {
            stunnedTimer -= Time.deltaTime;
        }
        else if (stunnedTimer <= 0f && isStunned)
        {
            isStunned = false;
            rb.constraints = RigidbodyConstraints.None;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        else if (dashCooldownTimer <= 0f && !canDash)
        {
            dashCooldownTimer = 0f;
            canDash = true;
        }

        UpdateHeldGem();
    }

    private void UpdateHeldGem()
    {
        if (hasGem)
        {
            if (heldGem == null && gemPrefab != null)
            {
                heldGem = Instantiate(gemPrefab, transform);
                heldGem.transform.localPosition = new Vector3(0f, 1f, 0f);
                heldGem.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

                gemThrown thrownGem = heldGem.GetComponent<gemThrown>();
                if (thrownGem != null)
                {
                    thrownGem.enabled = false;
                }

                Rigidbody heldGemRigidbody = heldGem.GetComponent<Rigidbody>();
                if (heldGemRigidbody != null)
                {
                    heldGemRigidbody.isKinematic = true;
                    heldGemRigidbody.useGravity = false;
                }

                foreach (Collider heldGemCollider in heldGem.GetComponentsInChildren<Collider>())
                {
                    heldGemCollider.enabled = false;
                }
            }
        }
        else if (heldGem != null)
        {
            Destroy(heldGem);
            heldGem = null;
        }
    }

    private void FixedUpdate()
    {

        if (isStunned) return;
        bool isgrounded = IsGrounded();

        // Read input from this player's PlayerInput


        // Update dash timer
        if (isDashingActive)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                isDashingActive = false;
            }
        }

        //gravity during jump
        if (!IsGrounded())
        {
            currentGravity -= gravityIncreaseRate * Time.deltaTime;
            currentGravity = Mathf.Max(currentGravity, maxGravity);
            rb.AddForce(Vector3.up * currentGravity, ForceMode.Acceleration);
        }
        else
        {
            currentGravity = gravity;
        }

        // Sprinting logic
        IsSprinting(isSprinting);
        if (isSprinting && canSprint == true)
        {
            if (hasGem == true)
            {
                moveSpeed = sprintSpeed - HasGemPunnisment;
            }
            else
            {
                moveSpeed = sprintSpeed;
            }
            currentStamina -= Time.deltaTime * staminaDrainRate;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
        else
        {
            moveSpeed = basespeed;
            currentStamina += Time.deltaTime * staminaRegenRate;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }

        //movement logic
        Vector3 horizontalVelocity = new Vector3(moveInput.x * moveSpeed, rb.linearVelocity.y, moveInput.y * moveSpeed);
        rb.linearVelocity = horizontalVelocity;

        //dash logic
        if (DashingRequest)
        {
            if (hasGem)
            {
                specialdash(moveInput);
            }
            else
            {
                Dash(moveInput);
            }
        }

        //throw gem logic
        if (throwingGemRequested)
        {
            ThrowGem(aimInput);
        }

        //turn logic
        if (moveInput.magnitude > 0.1f)
        {
            lastMoveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(lastMoveDirection);
            rb.rotation = Quaternion.Lerp(rb.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        //jump logic
        if (jumpRequested && isgrounded)
        {
            rb.AddForce(Vector3.up * Mathf.Sqrt(jumpHeight * -2f * gravity), ForceMode.VelocityChange);
            Debug.Log("Jumping");
        }
    }

    public void IsSprinting(bool isSprinting)
    {
        if (isSprinting && currentStamina <= 0.1)
        {
            canSprint = false;
        }
        else if (isSprinting && currentStamina > staminaThreshold)
        {
            canSprint = true;
        }
    }

    //dashes
    public void Dash(Vector2 moveInput)
    {
        if (isStunned) return;

        if (currentStamina > 10f && canDash)
        {
            dashDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;
            if (dashDirection.magnitude < 0.1f)
            {
                dashDirection = lastMoveDirection;
            }

            rb.AddForce(dashDirection * sprintSpeed * 10f, ForceMode.VelocityChange);
            currentStamina -= 10f;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
            canDash = false;
            dashCooldownTimer = dashMaxCooldown;
            isDashingActive = true;
            dashTimer = dashDuration;

            float dashDistance = sprintSpeed * 10f * dashDuration;
            //RaycastHit hit;

            //if (Physics.Raycast(transform.position, dashDirection, out hit, dashDistance))
            //{
            //    if (hit.collider.CompareTag("Player") && hit.collider.gameObject != gameObject)
            //    {
            //        PlayerMovement otherPlayer = hit.collider.GetComponent<PlayerMovement>();
            //        if (otherPlayer != null && otherPlayer.hasGem)
            //        {
            //            otherPlayer.hasGem = false;
            //            hasGem = true;
            //        }
            //    }
            //}
        }
        else return;
    }

    public void specialdash(Vector2 moveInput)
    {

        if (currentStamina > 10f && CompareTag("Player"))
        {
            currentStamina -= 10f;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
            gameObject.tag = "invinsible";
            invinsibleTimer = maxInvinsibleTimer;
        }
        else return;
    }

    //throwing
    public void ThrowGem(Vector2 aimInput)
    {
        if (hasGem && gemPrefab != null && CompareTag("Player"))
        {
            Vector3 throwDirection;

            // If aiming, use aim direction; otherwise use look direction
            //if (aimInput.magnitude > 0)
            //{
            //    throwDirection = new Vector3(aimInput.x, 0, aimInput.y).normalized;
            //}
            //else
            //{
            throwDirection = transform.forward;
            //}
            //commentend cause we maybe want this in a later build


            // Spawn gem slightly in front of player
            Vector3 spawnPos = transform.position + transform.forward * 0f;
            GameObject thrownGem = Instantiate(gemPrefab, spawnPos, Quaternion.identity);
            Rigidbody gemRb = thrownGem.GetComponent<Rigidbody>();

            // Apply throw force with slight upward arc
            Vector3 finalThrowDirection = throwDirection + Vector3.up * ThrowArcUp;
            gemRb.AddForce(finalThrowDirection.normalized * throwForce, ForceMode.VelocityChange);
            hasGem = false;
        }
    }


    public void getStunned()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        isStunned = true;
        stunnedTimer = maxStunnedTimer;
    }

    //grounded and moving checks
    public bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.2f);
    }

    public bool IsMoving()
    {
        return playerInput.actions["Move"].ReadValue<Vector2>().magnitude > 0.1f;
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (isDashingActive && collision.gameObject.CompareTag("object/wall"))
        {
            isDashingActive = false;
            getStunned();
        }
        else if (isDashingActive && collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement otherPlayer = collision.gameObject.GetComponent<PlayerMovement>();
            if (otherPlayer != null && !otherPlayer.hasGem)
            {
                otherPlayer.getStunned();
                getStunned();
                isDashingActive = false;
            } else if (otherPlayer != null && otherPlayer.hasGem)
            {
                otherPlayer.hasGem = false;
                otherPlayer.getStunned();
                hasGem = true;
                isDashingActive = false;
            }
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            rb.useGravity = true;
        }

        if (collision.gameObject.CompareTag("Lazer"))
        {
            collision.gameObject.SetActive(false);

            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.timer -= 10;
            }
        }
    }

    public void TeamSelect(bool isTeam)
    {
        team = isTeam;
    }

    public (bool, bool) BroadcastGemStatus()
    {
        if (hasGem)
        {
            //Debug.Log("Player " + team + " has the gem!");
        }
        return (hasGem, team);
    }

    public void ResetPlayer()
    {
        hasGem = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        isStunned = false;
        isDashingActive = false;
        invinsibleTimer = 0f;
        stunnedTimer = 0f;
        dashCooldownTimer = 0f;
        canDash = true;
        currentStamina = maxStamina;
    }


    public void ChangeAnimation(string animation, float crossFadeTime = 0.2f, float time = 0f)
    {
        if (time > 0f)
        {
            StartCoroutine(Wait());
        }
        else
        {
            Validate();
        }

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(time - crossFadeTime);
            Validate();
        }

        void Validate()
        {
            if (currentAnimation != animation)
            {
                currentAnimation = animation;

                if (currentAnimation == "")
                {
                    CheckAnimations();
                }

                animator.CrossFade(animation, crossFadeTime);
            }
        }
    }

    private void CheckAnimations()
    {
        if (animator == null)
        {
            Debug.LogWarning("Animator component is not assigned.");
            return;
        }

        if (currentAnimation == "Jump" || currentAnimation == "Dash" || currentAnimation == "Dash_With_Gem" || currentAnimation == "Stun")
        {
            Debug.LogWarning("Current animation is not assigned.");
            return;
        }

        if (!hasGem)
        {
            if (isStunned)
            {
                ChangeAnimation("Stun");
            }
            else if (isDashingActive)
            {
                ChangeAnimation("Dash");
            }
            else if (IsMoving())
            {
                if (isSprinting && canSprint)
                {
                    ChangeAnimation("Sprint");
                }
                else
                {
                    ChangeAnimation("Walk");
                }
            }
            else if (!IsGrounded())
            {
                ChangeAnimation("Jump");
            }
        }
        else
        {
            if (isStunned)
            {
                ChangeAnimation("Stun");
            }
            else if (isDashingActive)
            {
                ChangeAnimation("Dash_With_Gem");
            }
            else if (IsMoving())
            {
                if (isSprinting && canSprint)
                {
                    ChangeAnimation("Sprint_With_Gem");
                }
            }
            else if (!IsGrounded())
            {
                ChangeAnimation("Jump_With_Gem");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        float dashStunRadius = 1.5f;
        float dashGemStealRadius = 1.5f;

        // Draw stun hitbox (red)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dashStunRadius);

        // Draw gem steal hitbox (yellow)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, dashGemStealRadius);

        // Highlight active dash zones
        if (invinsibleTimer > 0f)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, dashStunRadius);

            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
            Gizmos.DrawSphere(transform.position, dashGemStealRadius);
        }
    }
}
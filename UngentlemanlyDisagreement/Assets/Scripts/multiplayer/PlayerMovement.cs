
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private Animator anim;

    [SerializeField] private float jumpAnimationDelay = 0.2f;
    private float jumpAnimationTimer = 0f;
    private bool hasJumped = false;

    [Header("Player Settings")]
    public float moveSpeed;
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Controller")]
    [SerializeField] public int controllerSlot = 1;

    [Header("Jump Settings")]
    public float jumpForce;
    [SerializeField] private float groundCheckDistance = 0.3f;

    [Header("Ground Sticking")]
    [SerializeField] private float groundStickForce = 15f;

    [Header("Automatic Step Up")]
    [SerializeField] private bool enableStepUp = true;
    [SerializeField] private float maxStepHeight = 0.3f;
    [SerializeField] private float stepCheckDistance = 0.35f;
    [SerializeField] private float stepUpCooldown = 0.1f;

    private Rigidbody rb;
    private Collider playerCollider;
    private Vector2 moveInput;
    private bool jumpPressed;
    private float knockbackTimer = 0f;
    private float stepCooldownTimer = 0f;
    private PlayerStats stats;

    private float oilSlipperyTimer;
    private float oilControlMultiplier = 0.2f;

    public bool isDead = false;

    private KeyCode jumpButton;

    public void SetControllerSlot(int slot)
    {
        controllerSlot = slot;
    }

    public void ApplyOilSlippery(float duration, float controlMultiplier)
    {
        oilSlipperyTimer = Mathf.Max(oilSlipperyTimer, duration);
        oilControlMultiplier = Mathf.Clamp(controlMultiplier, 0.01f, 1f);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX
                      | RigidbodyConstraints.FreezeRotationZ;
    }

    public void SetStats(int playerNumber)
    {
        stats = PlayerStatsHandler.playerStats[playerNumber - 1];
        stats.playerNumber = playerNumber;

        stats.controllerSlot = controllerSlot;

        jumpForce = stats.jumpForce;
        moveSpeed = stats.moveSpeed;
    }

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();

        if (controllerSlot == -1)
        {
            jumpButton = KeyCode.Q;
        }
        else if (controllerSlot == -2)
        {
            jumpButton = KeyCode.Period;
        }
        else
        {
            int buttonIndex = 16;

            #if !(UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
                        buttonIndex = 0;
            #endif

            jumpButton = (KeyCode)(
                (int)KeyCode.Joystick1Button0
                + (controllerSlot - 1) * 20
                + buttonIndex);
        }
    }

    private void Update()
    {
        if (isDead)
            return;

        if (controllerSlot == -1)
        {
            moveInput.x = Input.GetAxis("Horizontal_WASD");
            moveInput.y = Input.GetAxis("Vertical_WASD");
        }
        else if (controllerSlot == -2)
        {
            moveInput.x = Input.GetAxis("Horizontal_ArrowKey");
            moveInput.y = Input.GetAxis("Vertical_ArrowKey");
        }
        else
        {
            moveInput.x = Input.GetAxis("Horizontal_P" + controllerSlot);
            moveInput.y = Input.GetAxis("Vertical_P" + controllerSlot);

#if !(UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
            moveInput.y = -moveInput.y;
#endif
        }

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        if (Input.GetKeyDown(jumpButton))
            jumpPressed = true;
    }

    private void FixedUpdate()
    {
        if (stepCooldownTimer > 0f)
            stepCooldownTimer -= Time.fixedDeltaTime;

        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 velocity = rb.linearVelocity;

        if (anim != null)
        {
            float inputMagnitude = moveInput.magnitude;

            anim.SetBool("Walk", inputMagnitude > 0.001f
                                 && inputMagnitude <= 0.5f);

            anim.SetBool("Run", inputMagnitude > 0.5f);
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
        }
        else
        {
            Vector3 desiredVelocity = movement * moveSpeed;

            if (oilSlipperyTimer > 0f)
            {
                oilSlipperyTimer -= Time.fixedDeltaTime;

                float control = Mathf.Clamp01(
                    oilControlMultiplier * Time.fixedDeltaTime);

                velocity.x = Mathf.Lerp(
                    velocity.x, desiredVelocity.x, control);
                velocity.z = Mathf.Lerp(
                    velocity.z, desiredVelocity.z, control);
            }
            else
            {
                velocity.x = desiredVelocity.x;
                velocity.z = desiredVelocity.z;
            }
        }

        rb.linearVelocity = velocity;
        rb.angularVelocity = Vector3.zero;

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            Quaternion newRotation = Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime);

            rb.MoveRotation(newRotation);
        }

        bool grounded = IsGrounded();
        bool jumpedThisFrame = false;

        if (jumpPressed && grounded)
        {
            velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            jumpedThisFrame = true;
            hasJumped = true;
        }

        // Automatically step over low obstacles.
        if (enableStepUp
            && grounded
            && !jumpedThisFrame
            && knockbackTimer <= 0f
            && movement.sqrMagnitude > 0.01f)
        {
            TryStepUp(movement.normalized);
        }

        // Keep the player grounded on slopes, but never
        // apply this force on the frame a jump is initiated.
        if (grounded
            && !jumpedThisFrame
            && knockbackTimer <= 0f
            && rb.linearVelocity.y <= 0.5f)
        {
            rb.AddForce(
                Vector3.down * groundStickForce,
                ForceMode.Acceleration);
        }

        if (anim != null)
            anim.SetBool("jumping", !IsGrounded());

        jumpPressed = false;
    }

    private void TryStepUp(Vector3 direction)
    {
        if (playerCollider == null || stepCooldownTimer > 0f)
            return;

        Bounds bounds = playerCollider.bounds;

        // Find the front edge of the player's collider.
        float forwardExtent =
            Mathf.Abs(direction.x) * bounds.extents.x
            + Mathf.Abs(direction.z) * bounds.extents.z;

        Vector3 frontPosition = new Vector3(
            bounds.center.x,
            bounds.min.y,
            bounds.center.z)
            + direction * Mathf.Max(0f, forwardExtent - 0.02f);

        // Check for an obstacle near the player's feet.
        Vector3 lowOrigin = frontPosition + Vector3.up * 0.05f;

        bool obstacleAhead = Physics.Raycast(
            lowOrigin,
            direction,
            stepCheckDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        if (!obstacleAhead)
            return;

        // Check whether there is room above the obstacle.
        Vector3 highOrigin =
            frontPosition + Vector3.up * (maxStepHeight + 0.05f);

        bool blockedAbove = Physics.Raycast(
            highOrigin,
            direction,
            stepCheckDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        if (blockedAbove)
            return;

        // Look for a walkable surface on top of the obstacle.
        Vector3 landingOrigin =
            frontPosition
            + direction * stepCheckDistance
            + Vector3.up * (maxStepHeight + groundCheckDistance);

        if (!Physics.Raycast(
            landingOrigin,
            Vector3.down,
            out RaycastHit hit,
            maxStepHeight + groundCheckDistance + 0.1f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

        // Reject walls and surfaces that are too high.
        if (hit.normal.y < 0.5f)
            return;

        float heightDifference = hit.point.y - bounds.min.y;

        if (heightDifference <= 0.02f
            || heightDifference > maxStepHeight)
        {
            return;
        }

        // Lift the Rigidbody onto the obstacle.
        rb.position += Vector3.up * heightDifference;
        stepCooldownTimer = stepUpCooldown;
    }

    private bool IsGrounded()
    {
        if (playerCollider == null)
            return false;

        Bounds bounds = playerCollider.bounds;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + 0.08f,
            bounds.center.z);

        return Physics.Raycast(
            origin,
            Vector3.down,
            groundCheckDistance + 0.08f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);
    }
}

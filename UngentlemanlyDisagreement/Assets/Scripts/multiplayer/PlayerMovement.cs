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

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpPressed;
    private float knockbackTimer = 0f;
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

        if (controllerSlot == -1) { // WASD
            jumpButton = KeyCode.Q;
        } else if (controllerSlot == -2) { // ArrowKey
            jumpButton = KeyCode.Period;
        } else {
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
        if(isDead) return;

        if (controllerSlot == -1) { // WASD
            moveInput.x = Input.GetAxis("Horizontal_WASD");
            moveInput.y = Input.GetAxis("Vertical_WASD");
        } else if (controllerSlot == -2) { // ArrowKey
            moveInput.x = Input.GetAxis("Horizontal_ArrowKey");
            moveInput.y = Input.GetAxis("Vertical_ArrowKey");
        } else {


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
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 velocity = rb.linearVelocity;

        if (anim != null)
            anim.SetBool("Run", moveInput.sqrMagnitude > 0.001f);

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
                rb.rotation, targetRotation,
                rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newRotation);
        }

        if (jumpPressed && IsGrounded())
        {
            velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        if (anim != null)
            anim.SetBool("jumping", !IsGrounded());

        jumpPressed = false;
    }

    private bool IsGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.05f;
        return Physics.Raycast(origin, Vector3.down,
            groundCheckDistance + 0.05f);
    }
}

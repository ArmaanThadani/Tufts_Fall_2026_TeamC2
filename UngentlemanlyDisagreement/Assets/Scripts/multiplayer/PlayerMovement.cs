
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
	private Animator anim;

    [SerializeField] private float jumpAnimationDelay = 0.2f;
    private float jumpAnimationTimer = 0f;

    private bool hasLeftGround = false;
    private bool waitingForLanding = false;

    private bool hasJumped = false;

    [Header("Player Settings")]
    public float moveSpeed;
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Controller")]
    [SerializeField] public int controllerSlot = 1;

    [Header("Jump Settings")]
    public float jumpForce;
    [SerializeField] private float groundCheckDistance = 0.15f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpPressed;
    private float knockbackTimer = 0f;

    private PlayerStats stats;
    
    public void SetControllerSlot(int slot)
    {
        controllerSlot = slot;
    }

    //public void ApplyKnockback(Vector3 force, float duration)
    //{
    //    rb.AddForce(force, ForceMode.Impulse);
    //    knockbackTimer = duration;


    //}

    private void Awake()
    {

        


        rb = GetComponent<Rigidbody>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;

    }

    public void SetStats()
    {
        stats = PlayerStatsHandler.playerStats[controllerSlot - 1];
        jumpForce = stats.jumpForce;
        moveSpeed = stats.moveSpeed;
    }

	void Start(){
		anim = GetComponentInChildren<Animator>();
	}

    private void Update()
    {
        moveInput.x = Input.GetAxis(
            "Horizontal_P" + controllerSlot
        );

        moveInput.y = Input.GetAxis(
            "Vertical_P" + controllerSlot
        );

        int buttonIndex = 16; 
        #if !(UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
            //for windows
            moveInput.y = - moveInput.y;
            buttonIndex = 0;
        #endif

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        // Xbox A button for the assigned controller.
        
        KeyCode jumpButton = (KeyCode)(
            (int)KeyCode.Joystick1Button0
            + (controllerSlot - 1) * 20
            + buttonIndex
        );

        if (Input.GetKeyDown(jumpButton))
        {
            jumpPressed = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        );

        Vector3 velocity = rb.linearVelocity;
        

		if (moveInput.x != 0 || moveInput.y != 0 ){
			anim.SetBool("Run", true);
		}
		else {
			anim.SetBool("Run", false);
		}


        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;

            // Keep the existing knockback velocity.
            // Do not override it with controller input.
        }
        else
        {
            velocity.x = movement.x * moveSpeed;
            velocity.z = movement.z * moveSpeed;
        }

        rb.linearVelocity = velocity;
        rb.angularVelocity = Vector3.zero;

        if (movement.sqrMagnitude > 0.01f)
        {
            
            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            Quaternion newRotation = Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);

        }

        if (jumpPressed && IsGrounded() && !waitingForLanding)
        {
            velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            anim.SetBool("jumping", true);

            waitingForLanding = true;
            hasLeftGround = false;
        }

        // Wait until the player has actually left the ground.
        if (waitingForLanding && !IsGrounded())
        {
            hasLeftGround = true;
        }

        // Once the player has left the ground and landed, end the animation.
        if (waitingForLanding && hasLeftGround && IsGrounded())
        {
            anim.SetBool("jumping", false);

            waitingForLanding = false;
            hasLeftGround = false;
        }

        jumpPressed = false;
    }

    private bool IsGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.05f;

        return Physics.Raycast(
            origin,
            Vector3.down,
            groundCheckDistance + 0.05f
        );
    }
}

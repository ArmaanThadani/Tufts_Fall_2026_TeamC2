
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRagdoll : MonoBehaviour
{
    [Header("Recovery")]
    [SerializeField] private float recoveryDelay = 1f;
    [SerializeField] private float slowSpeedThreshold = 0.25f;
    [SerializeField] private float slowAngularThreshold = 0.5f;
    [SerializeField] private float slowTimeRequired = 0.5f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckExtraDistance = 0.1f;

    private Vector3 hipsRootOffset;
    private Animator anim;
    private PlayerMovement movement;
    private PlayerHealth health;
    private Rigidbody rootRb;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;
    [SerializeField] private Rigidbody hipsBody;

    private bool isRagdolled;
    private bool hasLeftGround;
    private float recoveryTimer = -1f;
    private float slowTimer;

    private void Awake()
    {
        rootRb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
        anim = GetComponentInChildren<Animator>();

        Rigidbody[] allBodies =
            GetComponentsInChildren<Rigidbody>(true);

        Collider[] allColliders =
            GetComponentsInChildren<Collider>(true);

        List<Rigidbody> bodies = new List<Rigidbody>();

        foreach (Rigidbody body in allBodies)
        {
            if (body == rootRb)
                continue;

            bodies.Add(body);

            string boneName = body.name.ToLower();

            if (hipsBody == null &&
                (boneName.Contains("hips") ||
                 boneName.Contains("pelvis")))
            {
                hipsBody = body;
            }
        }

        ragdollBodies = bodies.ToArray();

        List<Collider> colliders = new List<Collider>();

        foreach (Collider col in allColliders)
        {
            if (col.gameObject == gameObject)
                continue;

            if (col.attachedRigidbody == rootRb)
                continue;

            // Only use colliders belonging to ragdoll bodies.
            if (col.attachedRigidbody != null &&
                bodies.Contains(col.attachedRigidbody))
            {
                colliders.Add(col);
            }
        }

        ragdollColliders = colliders.ToArray();

        SetRagdollPhysics(false);
    }

    public void TakeHit(
    Vector3 direction,
    float force,
    float upwardForce)
    {
        // A hit with no force should not activate the ragdoll.
        if (force <= 0f && upwardForce <= 0f)
            return;

        if (!isRagdolled)
        {
            isRagdolled = true;
            hasLeftGround = false;
            recoveryTimer = -1f;
            slowTimer = 0f;

            if (hipsBody != null)
            {
                hipsRootOffset =
                    transform.InverseTransformPoint(hipsBody.position);
            }

            if (anim != null)
                anim.enabled = false;

            if (movement != null)
                movement.enabled = false;

            rootRb.isKinematic = true;

            SetRagdollPhysics(true);

        }

        Rigidbody targetBody = hipsBody;

        if (targetBody == null && ragdollBodies.Length > 0)
            targetBody = ragdollBodies[0];

        if (targetBody == null)
            return;

        // The incoming direction must be in world space.
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        // Apply the horizontal and vertical impact in world space.
        //Vector3 impact =
        //    direction * force +
        //    Vector3.up * upwardForce;

        Vector3 impact = direction * force;

        Debug.Log(
    "RAGDOLL IMPACT | " +
    "Target body: " + targetBody.name +
    " | Direction: " + direction +
    " | Force: " + force +
    " | Impact vector: " + impact +
    " | Target kinematic: " + targetBody.isKinematic
);


        targetBody.AddForce(impact, ForceMode.Impulse);

        //// Add a small rotational impulse so the ragdoll can topple.
        //Vector3 torqueAxis =
        //    Vector3.Cross(Vector3.up, direction);

        //if (torqueAxis.sqrMagnitude > 0.001f)
        //{
        //    targetBody.AddTorque(
        //        torqueAxis.normalized * force * 0.2f,
        //        ForceMode.Impulse
        //    );
        //}
    }

    private void FixedUpdate()
    {
        if (!isRagdolled)
            return;

        if (health != null && health.IsDead)
            return;

        bool grounded = IsRagdollGrounded();
        bool movingSlowly = IsBarelyMoving();

        if (!grounded)
            hasLeftGround = true;

        // A landing or a nearly motionless ragdoll can
        // begin the recovery countdown.
        bool canRecover = grounded || movingSlowly;

        if (canRecover)
        {
            if (recoveryTimer < 0f)
                recoveryTimer = recoveryDelay;

            recoveryTimer -= Time.fixedDeltaTime;

            if (recoveryTimer <= 0f)
                Recover();
        }
        else
        {
            // Keep waiting while tumbling or hitting walls.
            recoveryTimer = -1f;
        }
    }

    private bool IsBarelyMoving()
    {
        float totalSpeed = 0f;
        float totalAngularSpeed = 0f;

        foreach (Rigidbody body in ragdollBodies)
        {
            totalSpeed += body.linearVelocity.magnitude;
            totalAngularSpeed += body.angularVelocity.magnitude;
        }

        if (ragdollBodies.Length == 0)
            return false;

        float averageSpeed = totalSpeed / ragdollBodies.Length;
        float averageAngularSpeed =
            totalAngularSpeed / ragdollBodies.Length;

        if (averageSpeed < slowSpeedThreshold &&
            averageAngularSpeed < slowAngularThreshold)
        {
            slowTimer += Time.fixedDeltaTime;
        }
        else
        {
            slowTimer = 0f;
        }

        return slowTimer >= slowTimeRequired;
    }

    private bool IsRagdollGrounded()
    {
        foreach (Collider col in ragdollColliders)
        {
            if (!col.enabled || col.isTrigger)
                continue;

            Bounds bounds = col.bounds;

            Vector3 origin = bounds.center;

            float distance =
                bounds.extents.y + groundCheckExtraDistance;

            if (Physics.Raycast(
                origin,
                Vector3.down,
                distance,
                groundLayers,
                QueryTriggerInteraction.Ignore))
            {
                return true;
            }
        }

        return false;
    }

    private void Recover()
    {
        // Place the player root at the ragdoll's final
        // horizontal position before restoring animation.
        if (hipsBody != null)
        {
            Vector3 rootOffset =
                transform.TransformVector(hipsRootOffset);

            transform.position = hipsBody.position - rootOffset;
        }

        SetRagdollPhysics(false);

        rootRb.isKinematic = false;
        rootRb.linearVelocity = Vector3.zero;
        rootRb.angularVelocity = Vector3.zero;

        if (anim != null)
        {
            anim.enabled = true;
            anim.SetBool("jumping", false);
            anim.SetBool("Run", false);
        }

        if (movement != null)
            movement.enabled = true;

        isRagdolled = false;
        hasLeftGround = false;
        recoveryTimer = -1f;
        slowTimer = 0f;
    }


    private void SetRagdollPhysics(bool active)
    {
        foreach (Collider col in ragdollColliders)
            col.enabled = active;

        foreach (Rigidbody body in ragdollBodies)
        {
            // Clear velocities while the body is still dynamic.
            if (!active)
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
            }
            else
            {
                // Start each ragdoll body without inherited motion.
                body.isKinematic = false;
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                continue;
            }

            body.isKinematic = true;
        }
    }

}

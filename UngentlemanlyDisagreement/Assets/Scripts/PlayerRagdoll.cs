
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

    public bool IsRagdolled => isRagdolled;
    public bool CanBeHit =>
        !isRagdolled && Time.time >= invulnerableUntil;
    private Vector3 hipsRootOffset;
    private Animator anim;
    private PlayerMovement movement;
    private PlayerHealth health;
    private Rigidbody rootRb;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;
    private Collider[] rootColliders;

    [SerializeField] private Rigidbody hipsBody;

    private bool isRagdolled;
    private bool hasLeftGround;
    private float recoveryTimer = -1f;
    private float slowTimer;

    [SerializeField] private float recoveryInvulnerabilityDuration = 1f;
    private float invulnerableUntil;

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
                 boneName.Contains("pelvis") ||
                 boneName.Contains("boneroot")))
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

            if (col.attachedRigidbody != null &&
                bodies.Contains(col.attachedRigidbody))
            {
                colliders.Add(col);
            }
        }

        ragdollColliders = colliders.ToArray();

        // Keep the main player collider from fighting the ragdoll bones.
        List<Collider> mainColliders = new List<Collider>();
        foreach (Collider col in allColliders)
        {
            if (col.attachedRigidbody == rootRb)
                mainColliders.Add(col);
        }
        rootColliders = mainColliders.ToArray();

        // Ragdoll bones should collide with the environment, not each other.
        IgnoreRagdollSelfCollisions();
        SetRagdollPhysics(false);
    }

    public void TakeHit(
        Vector3 direction,
        float force,
        float upwardForce)
    {
        if (!CanBeHit)
            return;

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

            // Clear root motion before enabling ragdoll physics.
            rootRb.linearVelocity = Vector3.zero;
            rootRb.angularVelocity = Vector3.zero;
            rootRb.isKinematic = true;

            // Activate the ragdoll while avoiding collisions between its own
            // bones and between the bones and the main player collider.
            SetRagdollPhysics(true);

            // Start the ragdoll without carrying over old motion.
            foreach (Rigidbody body in ragdollBodies)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }

        Rigidbody targetBody = hipsBody;

        if (targetBody == null && ragdollBodies.Length > 0)
            targetBody = ragdollBodies[0];

        if (targetBody == null)
        {
            Debug.LogWarning(
                "RAGDOLL: No ragdoll Rigidbody was found."
            );
            return;
        }

        // Calculate horizontal knockback direction.
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        // Combine horizontal and upward forces.
        Vector3 impact = direction * force;
        impact += Vector3.up * upwardForce;

        // Apply horizontal and upward knockback.
        targetBody.AddForce(impact, ForceMode.Impulse);

        // Apply rotational torque to make the ragdoll tumble.
        Vector3 torqueDirection = Vector3.Cross(
            Vector3.up,
            direction
        );

        targetBody.AddTorque(
            torqueDirection * force,
            ForceMode.Impulse
        );

    }

    //private void LateUpdate()
    //{
    //    if (!isRagdolled || hipsBody == null)
    //        return;

    //    Vector3 rootOffset =
    //        transform.TransformVector(hipsRootOffset);

    //    transform.position = hipsBody.position - rootOffset;
    //}

    private void IgnoreRagdollSelfCollisions()
    {
        for (int i = 0; i < ragdollColliders.Length; i++)
        {
            Collider first = ragdollColliders[i];
            if (first == null)
                continue;

            // Ignore collisions between every pair of ragdoll colliders.
            for (int j = i + 1; j < ragdollColliders.Length; j++)
            {
                Collider second = ragdollColliders[j];
                if (second != null)
                    Physics.IgnoreCollision(first, second, true);
            }

            // Ignore the main capsule/body collider on this same player.
            foreach (Collider rootCollider in rootColliders)
            {
                if (rootCollider != null)
                    Physics.IgnoreCollision(first, rootCollider, true);
            }
        }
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

            float distance =
                bounds.extents.y + groundCheckExtraDistance;

            if (Physics.Raycast(
                bounds.center,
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
        if (hipsBody != null)
        {
            Vector3 rootOffset =
                transform.TransformVector(hipsRootOffset);

            transform.position = hipsBody.position - rootOffset;
        }

        SetRagdollPhysics(false);
        invulnerableUntil =
    Time.time + recoveryInvulnerabilityDuration;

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

        // Reapply after enabling colliders, since Unity can reset ignored
        // collision pairs when collider objects are disabled or re-enabled.
        if (active)
            IgnoreRagdollSelfCollisions();

        foreach (Rigidbody body in ragdollBodies)
        {
            if (active)
            {
                body.isKinematic = false;
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            else
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }

                body.isKinematic = true;
            }
        }
    }
}

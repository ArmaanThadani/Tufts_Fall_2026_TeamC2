using System.Collections.Generic;
using UnityEngine;

public class PennyfarthingRide : MonoBehaviour
{
    [Header("Prefab Setup")]
    [SerializeField] private Transform riderSeat;
    [SerializeField] private AudioSource bellAudioSource;

    [SerializeField] private PlayerGear target;

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 100f;

    private Rigidbody bikeRigidbody;
    private float steerInput;

    private int controllerSlot = 1;

    private Animator anim;

    private Transform rider;
    private PlayerMovement riderMovement;
    private PlayerHealth riderHealth;
    private Rigidbody riderRigidbody;
    private float rideDuration;
    private float rideSpeed;
    private float hitRadius;
    private float bellRadius;
    private float hitDamage;
    private float knockbackForce;
    private float knockbackUpwardForce;
    private AudioClip bellClip;

    [Header("Impact Sound")]
    [SerializeField] private AudioClip impactClip;
    [SerializeField, Range(0f, 1f)]
    private float impactVolume = 1f;

    private float rideTimer;
    private float startingHealth;
    private bool riding;
    private readonly HashSet<PlayerHealth> hitPlayers =
        new HashSet<PlayerHealth>();
    private readonly HashSet<PlayerHealth> playersNearLastCheck =
        new HashSet<PlayerHealth>();
    private readonly List<(Collider bicycle, Collider rider)> ignoredPairs =
        new List<(Collider bicycle, Collider rider)>();

    public void Initialize(
        Transform player,
        PlayerMovement movement,
        PlayerHealth health,
        float duration,
        float speed,
        float runOverRadius,
        float nearbyBellRadius,
        float damage,
        float knockback,
        float upwardKnockback,
        AudioClip bell,
        int slot)
    {
        rider = player;
        riderMovement = movement;
        riderHealth = health;
        rideDuration = Mathf.Max(0.1f, duration);
        rideSpeed = Mathf.Max(0f, speed);
        hitRadius = Mathf.Max(0.1f, runOverRadius);
        bellRadius = Mathf.Max(hitRadius, nearbyBellRadius);
        hitDamage = Mathf.Max(0f, damage);
        knockbackForce = Mathf.Max(0f, knockback);
        knockbackUpwardForce = Mathf.Max(0f, upwardKnockback);
        bellClip = bell;

        if (rider == null)
        {
            Destroy(gameObject);
            return;
        }

        if (riderSeat == null)
        {
            Transform foundSeat = transform.Find("Seat");
            if (foundSeat != null)
                riderSeat = foundSeat;
        }

        if (riderSeat == null)
        {
            Debug.LogError(
                "PennyfarthingRide: Assign Rider Seat or name the child 'Seat'.");
            Destroy(gameObject);
            return;
        }

        if (bellAudioSource == null)
            bellAudioSource = GetComponent<AudioSource>();

        riderRigidbody = rider.GetComponent<Rigidbody>();
        if (riderRigidbody == null)
        {
            Debug.LogError("PennyfarthingRide: Rider needs a Rigidbody.");
            Destroy(gameObject);
            return;
        }

        startingHealth = riderHealth != null ? riderHealth.currentHealth : 0f;

        bikeRigidbody = GetComponent<Rigidbody>();

        if (bikeRigidbody == null)
        {
            Debug.LogError(
                "PennyfarthingRide: Bicycle needs a Rigidbody.");
            Destroy(gameObject);
            return;
        }

        bikeRigidbody.useGravity = true;
        bikeRigidbody.isKinematic = false;
        bikeRigidbody.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;
        bikeRigidbody.interpolation = RigidbodyInterpolation.Interpolate;

        MountRider();
        riding = true;
        RingBell();

        for (int i = 0; i < 4; i++) {
            if (PlayerStatsHandler.playerStats[i].playerNumber == slot) {
                controllerSlot = PlayerStatsHandler.playerStats[i].controllerSlot;
            }
        }
    }

    private void MountRider()
    {
        if (riderMovement != null)
            riderMovement.enabled = false;

        //anim.SetBool("biking", true);

        riderRigidbody.linearVelocity = Vector3.zero;
        riderRigidbody.angularVelocity = Vector3.zero;
        riderRigidbody.isKinematic = true;

        rider.SetParent(riderSeat, false);
        rider.localPosition = Vector3.zero;
        rider.localRotation = Quaternion.identity;

        Collider[] bikeColliders = GetComponentsInChildren<Collider>();
        Collider[] riderColliders = rider.GetComponentsInChildren<Collider>();

        foreach (Collider bikeCollider in bikeColliders)
        {
            if (bikeCollider == null)
                continue;

            foreach (Collider riderCollider in riderColliders)
            {
                if (riderCollider == null || bikeCollider == riderCollider)
                    continue;

                Physics.IgnoreCollision(bikeCollider, riderCollider, true);
                ignoredPairs.Add((bikeCollider, riderCollider));
            }
        }
    }

    private void Update()
    {
        if (!riding)
            return;

        // End the ride immediately if the rider takes damage.
        if (riderHealth != null && riderHealth.currentHealth < startingHealth)
        {
            EndRide();
            return;
        }

        rideTimer += Time.deltaTime;
        if (rideTimer >= rideDuration)
        {
            EndRide();
            return;
        }

        // Read input here, but apply Rigidbody movement in FixedUpdate.
        if (controllerSlot == -1)
        {
            steerInput = Input.GetAxisRaw("Horizontal_WASD");
        }
        else if (controllerSlot == -2)
        {
            steerInput = Input.GetAxisRaw("Horizontal_ArrowKey");
        } else {
            steerInput = Input.GetAxisRaw("Horizontal_P" + controllerSlot);
        }

        CheckNearbyPlayers();
        CheckRunOverPlayers();
    }

    private void FixedUpdate()
    {
        if (!riding || bikeRigidbody == null)
            return;

        // Rotate through the Rigidbody so physics can resolve collisions.
        Quaternion turn = Quaternion.Euler(
            0f,
            steerInput * turnSpeed * Time.fixedDeltaTime,
            0f);

        bikeRigidbody.MoveRotation(bikeRigidbody.rotation * turn);

        // Drive horizontally while preserving gravity and vertical collision
        // response. ContinuousDynamic helps prevent tunnelling at speed.
        Vector3 velocity = bikeRigidbody.linearVelocity;
        Vector3 forward = bikeRigidbody.rotation * Vector3.forward;

        velocity.x = forward.x * rideSpeed;
        velocity.z = forward.z * rideSpeed;

        bikeRigidbody.linearVelocity = velocity;
    }

    private void CheckNearbyPlayers()
    {
        PlayerHealth[] players = FindObjectsByType<PlayerHealth>(
            FindObjectsSortMode.None);

        HashSet<PlayerHealth> currentlyNear = new HashSet<PlayerHealth>();

        foreach (PlayerHealth player in players)
        {
            if (player == null || player == riderHealth || player.IsDead)
                continue;

            float distance = Vector3.Distance(
                transform.position, player.transform.position);

            if (distance <= bellRadius)
            {
                currentlyNear.Add(player);

                if (!playersNearLastCheck.Contains(player))
                    RingBell();
            }
        }

        playersNearLastCheck.Clear();
        foreach (PlayerHealth player in currentlyNear)
            playersNearLastCheck.Add(player);
    }

    private void CheckRunOverPlayers()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position, hitRadius);

        foreach (Collider hit in hits)
        {
            PlayerHealth target = hit.GetComponentInParent<PlayerHealth>();
            PlayerRagdoll ragdoll = hit.GetComponentInParent<PlayerRagdoll>();

            if (target == null || target == riderHealth ||
                target.IsDead || hitPlayers.Contains(target) 
                || ragdoll.CanBeHit)
                continue;


            //allows players to be hit multiple times by a bike
            //hitPlayers.Add(target); 
            PlayImpactSound();

            Vector3 direction =
                target.transform.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                direction = transform.forward;

            target.TakeDamage(
                hitDamage,
                direction.normalized,
                riderHealth,
                knockbackForce,
                knockbackUpwardForce);
        }
    }

    private void RingBell()
    {
        if (bellAudioSource != null && bellClip != null)
            bellAudioSource.PlayOneShot(bellClip);
    }

    private void PlayImpactSound()
    {
        if (impactClip == null)
            return;

        GameObject soundObject = new GameObject("2D Bike Impact");
        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = impactClip;
        source.volume = impactVolume;
        source.spatialBlend = 0f;
        source.Play();

        Destroy(soundObject, impactClip.length);
    }

    private void EndRide()
    {
        if (!riding)
            return;

        riding = false;

        PlayerGear target = rider.GetComponent<PlayerGear>();

        if (target == null)
            target = rider.GetComponentInChildren<PlayerGear>();

        if (target == null)
            target = rider.GetComponentInParent<PlayerGear>();

        if (target != null)
            target.StopBicycle();
        else
            Debug.LogWarning("Could not find PlayerGear on the bicycle rider.");

        if (rider != null)
        {
            rider.SetParent(null, true);

            if (riderRigidbody != null)
            {
                // A ragdoll or death system may already have changed this.
                PlayerRagdoll ragdoll = rider.GetComponent<PlayerRagdoll>();

                bool ragdolled = ragdoll != null && ragdoll.IsRagdolled;

                if (!ragdolled &&
                    (riderHealth == null || !riderHealth.IsDead))
                {
                    riderRigidbody.isKinematic = false;
                    riderRigidbody.linearVelocity = Vector3.zero;
                    riderRigidbody.angularVelocity = Vector3.zero;

                    if (riderMovement != null)
                        riderMovement.enabled = true;
                }
            }
        }

        foreach (var pair in ignoredPairs)
        {
            if (pair.bicycle != null && pair.rider != null)
                Physics.IgnoreCollision(pair.bicycle, pair.rider, false);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        foreach (var pair in ignoredPairs)
        {
            if (pair.bicycle != null && pair.rider != null)
                Physics.IgnoreCollision(pair.bicycle, pair.rider, false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, bellRadius);
    }
}

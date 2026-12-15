using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 3f;

    private float knockbackForce;
    private float knockbackUpwardForce;
    private Rigidbody rb;
    private float damage;
    private GameObject owner;
    private bool hasHit;
    private float maxDistance;
    private Vector3 spawnPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        Collider bulletCollider = GetComponent<Collider>();

        if (bulletCollider != null)
        {
            Bullet[] existingBullets = FindObjectsByType<Bullet>(
                FindObjectsSortMode.None);

            foreach (Bullet otherBullet in existingBullets)
            {
                if (otherBullet == this)
                    continue;

                Collider otherCollider =
                    otherBullet.GetComponent<Collider>();

                if (otherCollider != null)
                {
                    Physics.IgnoreCollision(
                        bulletCollider,
                        otherCollider);
                }
            }
        }
    }

    private void DetachTrail()
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();

        if (trail == null)
            return;

        GameObject trailObject = new GameObject("Bullet Trail");
        trailObject.transform.position = transform.position;

        trail.transform.SetParent(trailObject.transform, true);
        trail.emitting = false;

        Destroy(trailObject, trail.time + 0.1f);
    }

    public void Initialize(
    float bulletDamage,
    GameObject shooter,
    float speed,
    float maximumDistance = 0f,
    float force = 5f,
    float upwardForce = 1.5f)
    {
        damage = bulletDamage;
        owner = shooter;
        knockbackForce = force;
        knockbackUpwardForce = upwardForce;

        maxDistance = maximumDistance;
        spawnPosition = transform.position;

        rb.linearVelocity = transform.forward * speed;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (maxDistance > 0f &&
            Vector3.Distance(spawnPosition, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (hasHit)
            return;

        if (owner != null &&
    other.transform.IsChildOf(owner.transform))
        {
            return;
        }

        hasHit = true;

        ProceduralSmokeEffect.SpawnBulletImpact(
    transform.position
);

        PlayerHealth target = other.GetComponentInParent<PlayerHealth>();

        if (target != null && !target.IsDead)
        {
            Vector3 direction = target.transform.position -
                (owner != null ? owner.transform.position : transform.position);
            direction.y = 0f;

            target.TakeDamage(
            damage,
            direction,
            owner != null
                ? owner.GetComponent<PlayerHealth>()
                : null,
            knockbackForce,
            knockbackUpwardForce);
                }
        DetachTrail();
        Destroy(gameObject);
    }
}

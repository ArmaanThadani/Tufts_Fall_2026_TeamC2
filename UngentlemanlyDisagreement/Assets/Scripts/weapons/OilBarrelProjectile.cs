using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OilBarrelProjectile : MonoBehaviour
{
    [SerializeField] private float settleSpeed = 0.45f;
    [SerializeField] private float settleTime = 0.3f;
    [SerializeField] private float maxTimeBeforePuddle = 8f;
    [SerializeField] private float groundNormalThreshold = 0.45f;

    private Rigidbody rb;
    private WeaponDefinition weapon;
    private GameObject owner;
    private float age;
    private float stillTimer;
    private bool touchedGround;
    private bool puddleCreated;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Initialize(WeaponDefinition definition, GameObject thrower)
    {
        weapon = definition;
        owner = thrower;
    }

    private void FixedUpdate()
    {
        if (puddleCreated)
            return;

        age += Time.fixedDeltaTime;

        if (touchedGround && rb.linearVelocity.magnitude <= settleSpeed)
            stillTimer += Time.fixedDeltaTime;
        else
            stillTimer = 0f;

        if (stillTimer >= settleTime || age >= maxTimeBeforePuddle)
            CreatePuddle();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (puddleCreated)
            return;

        if (collision.collider.GetComponentInParent<PlayerHealth>() != null)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y >= groundNormalThreshold)
            {
                touchedGround = true;
                return;
            }
        }
    }

    private void CreatePuddle()
    {
        if (puddleCreated)
            return;

        puddleCreated = true;

        if (weapon != null && weapon.oilPuddlePrefab != null)
        {
            Vector3 position = transform.position;
            RaycastHit hit;
            if (Physics.Raycast(
                transform.position + Vector3.up * 0.5f,
                Vector3.down, out hit, 3f))
            {
                position = hit.point + Vector3.up * 0.02f;
            }

            GameObject puddle = Instantiate(
                weapon.oilPuddlePrefab, position, Quaternion.identity);
            OilPuddle puddleScript = puddle.GetComponent<OilPuddle>();
            if (puddleScript != null)
            {
                puddleScript.Initialize(
                    weapon.oilPuddleDuration,
                    weapon.oilControlMultiplier);
            }
            else
            {
                Debug.LogWarning(
                    "Oil puddle prefab needs an OilPuddle component.");
            }
        }
        else
        {
            Debug.LogWarning(
                "Oil barrel has no oil puddle prefab assigned.");
        }

        Destroy(gameObject);
    }
}

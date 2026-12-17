using UnityEngine;
public class Train : MonoBehaviour
{
    [SerializeField] private float lifetime = 3f;

    private float knockbackForce;
    private float knockbackUpwardForce;
    private Rigidbody rb;

    private Collider trainCollider;
    private float damage;

    private float speed;

    private Transform spawnPoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        trainCollider = GetComponent<Collider>();
        
    }

    private void FixedUpdate()
    {
        Vector3 forwardMovement = transform.right * speed;
        rb.linearVelocity = new Vector3(forwardMovement.x, rb.linearVelocity.y, forwardMovement.z);
    }

    public void Initialize(Transform spawnPoint)
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        damage = 40f;
        knockbackForce = 5f;
        knockbackUpwardForce = 10f;

        speed = 10f;

        if (spawnPoint != null)
        {
                transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        }




        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth target = other.GetComponentInParent<PlayerHealth>();

        if (target == null || target.IsDead) return;
        
            Vector3 direction = transform.forward;

            target.TakeDamage(
                damage,
                direction,
                null,
                knockbackForce,
                knockbackUpwardForce
            );

    }
}

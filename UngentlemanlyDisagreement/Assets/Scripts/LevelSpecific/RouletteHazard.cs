using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RouletteHazard : MonoBehaviour
{
    public LevelTimer timer;
    public float raisedHeight = 0f;
    public float riseSpeed = 8f;
    public float spinSpeed = 90f;
    public float damage = 40f;
    public float upwardForce = 200f;

    private Rigidbody rb;
    private bool active;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        active = timer.timeRemaining > 0f &&
                 timer.timeRemaining <= 20f;

        if (!active)
            return;

        Vector3 position = rb.position;
        position.y = Mathf.MoveTowards(
            position.y, raisedHeight, riseSpeed * Time.fixedDeltaTime);

        rb.MovePosition(position);
        rb.MoveRotation(rb.rotation *
            Quaternion.Euler(0f, spinSpeed * Time.fixedDeltaTime, 0f));
    }

    void OnTriggerStay(Collider other)
    {
        if (!active)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        Vector3 direction = player.transform.position - transform.position;
        player.TakeDamage(damage, direction, null, 5f, upwardForce);
    }
}

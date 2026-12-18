
using System.Collections.Generic;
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

    private readonly HashSet<PlayerHealth> hitPlayers =
        new HashSet<PlayerHealth>();

    [Header("Impact Sound")]
    [SerializeField] private AudioClip impactClip;
    [SerializeField, Range(0f, 1f)]
    private float impactVolume = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        trainCollider = GetComponent<Collider>();
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        Vector3 forwardMovement = transform.right * speed;

        rb.linearVelocity = new Vector3(
            forwardMovement.x,
            rb.linearVelocity.y,
            forwardMovement.z
        );
    }

    public void Initialize(Transform spawnPoint)
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        damage = 40f;
        knockbackForce = 100f;
        knockbackUpwardForce = 400f;
        speed = 20f;

        hitPlayers.Clear();

        if (spawnPoint != null)
        {
            transform.SetPositionAndRotation(
                spawnPoint.position,
                spawnPoint.rotation
            );
        }

        Destroy(gameObject, lifetime);
    }

    private void PlayImpactSound()
    {
        if (impactClip == null)
            return;

        GameObject soundObject = new GameObject("2D Train Impact");
        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = impactClip;
        source.volume = impactVolume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;

        source.Play();

        Destroy(soundObject, impactClip.length + 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth target =
            other.GetComponentInParent<PlayerHealth>();

        if (target == null || target.IsDead)
            return;

        // Prevent multiple hits on the same player.
        if (!hitPlayers.Add(target))
            return;

        PlayImpactSound();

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

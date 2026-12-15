using System.Collections.Generic;
using UnityEngine;

public class ChampagneBottle : MonoBehaviour
{
    private WeaponDefinition weapon;
    private PlayerHealth owner;
    private bool broken;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private float explosionVolume = 1f;

    public void Initialize(WeaponDefinition definition, GameObject thrower)
    {
        weapon = definition;
        owner = thrower.GetComponent<PlayerHealth>();

        Collider bottleCollider = GetComponent<Collider>();
        foreach (Collider col in thrower.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(bottleCollider, col);

        Destroy(gameObject, 10f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (broken || weapon == null)
            return;

        // Ignore the player who threw the bottle.
        PlayerHealth hitPlayer =
            collision.collider.GetComponentInParent<PlayerHealth>();

        if (hitPlayer == owner)
            return;

        // Explode on any other collision, including other players.
        Vector3 impactPoint = transform.position;

        if (collision.contactCount > 0)
            impactPoint = collision.GetContact(0).point;

        BreakBottle(impactPoint);
    }

    private void BreakBottle(Vector3 position)
    {
        broken = true;

        if (explosionSound != null)
        {
            GameObject soundObject = new GameObject("2D Champagne Impact");
            AudioSource source = soundObject.AddComponent<AudioSource>();

            source.clip = explosionSound;
            source.volume = explosionVolume;
            source.spatialBlend = 0f;
            source.Play();

            Destroy(soundObject, explosionSound.length);
        }

        HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>();

        foreach (Collider col in Physics.OverlapSphere(position, weapon.splashRadius))
        {
            PlayerHealth target = col.GetComponentInParent<PlayerHealth>();
            if (target == null || target.IsDead ||
                !hitPlayers.Add(target))
                continue;

            Vector3 direction = target.transform.position - position;
            direction.y = 0f;
            target.TakeDamage(weapon.damage, direction, owner,
                weapon.knockbackForce, weapon.knockbackUpwardForce);
        }

        Destroy(gameObject);
    }
}

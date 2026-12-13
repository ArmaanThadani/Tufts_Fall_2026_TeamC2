using System.Collections.Generic;
using UnityEngine;

public class ChampagneBottle : MonoBehaviour
{
    private WeaponDefinition weapon;
    private PlayerHealth owner;
    private bool broken;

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
        if (broken || weapon == null ||
            collision.collider.GetComponentInParent<PlayerHealth>() != null)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // An upward-facing surface means the bottle has landed.
            if (contact.normal.y > 0.5f)
            {
                BreakBottle(contact.point);
                break;
            }
        }
    }

    private void BreakBottle(Vector3 position)
    {
        broken = true;
        HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>();

        foreach (Collider col in Physics.OverlapSphere(position, weapon.splashRadius))
        {
            PlayerHealth target = col.GetComponentInParent<PlayerHealth>();
            if (target == null || target == owner || target.IsDead ||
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

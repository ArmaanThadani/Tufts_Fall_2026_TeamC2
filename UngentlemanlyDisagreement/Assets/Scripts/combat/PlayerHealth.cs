
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth;
    

    [SerializeField] public int controllerSlot = 1;

    public int hits;
    public int kills;

    public float currentHealth;
    private Rigidbody rb;
    private PlayerDeath death;
    public bool IsDead { get; private set; }

    [SerializeField] private PointsManager pointsManager;
    private HealthBarManager healthBarManager;

    private PlayerStats stats;

    PlayerRagdoll ragdoll;

    private void Awake()
    {
        
        rb = GetComponent<Rigidbody>();
        death = GetComponent<PlayerDeath>();



        if (pointsManager == null)
        {
            pointsManager = FindFirstObjectByType<PointsManager>();
        }


        if (healthBarManager == null)
        {
            healthBarManager = FindFirstObjectByType<HealthBarManager>();
        }

        if (ragdoll == null)
            ragdoll = GetComponent<PlayerRagdoll>();
    }

    public void SetStats(int playerNumber)
    {
        stats = PlayerStatsHandler.playerStats[playerNumber - 1];

        maxHealth = stats.maxHealth;

        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, Vector3 hitDirection, PlayerHealth attacker = null, float knockbackForce = 5f, float knockbackUpwardForce = 1.5f)
    {
        if (IsDead || damage <= 0f)
            return;

        

        if (ragdoll != null && !ragdoll.CanBeHit)
            return;

        if (attacker != null && attacker != this)
            attacker.hits++;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        // Apply knockback away from the attacker.
        Vector3 direction = hitDirection;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();


            if (ragdoll != null)
            {

                ragdoll.TakeHit(
                    direction,
                    knockbackForce,
                    knockbackUpwardForce);
            }
            //else
            //{
            //    PlayerMovement movement = GetComponent<PlayerMovement>();

            //    if (movement != null)
            //    {
            //        Vector3 force =
            //            direction * knockbackForce
            //            + Vector3.up * knockbackUpwardForce;

            //        movement.ApplyKnockback(force, 1f);
            //    }
            //}
        }

        Debug.Log(name + " health: " + currentHealth);

        // change the health bar
        healthBarManager.ChangeHealthBar(stats.playerNumber, currentHealth / maxHealth);



        if (currentHealth <= 0f)
        {
            IsDead = true;

            if (attacker != null && attacker != this)
                attacker.kills++;

            if (pointsManager != null)
            {
                int number = GetComponent<PlayerControllerAssignment>().PlayerNumber;
                if (number > 0)
                    pointsManager.deathPoints(number);
            }
            else
            {
                Debug.LogWarning(
                    "PointsManager not found! Death points were not recorded."
                );
            }

            if (death != null)
            {
                death.Die(hitDirection);
            }
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void UpdatePoints() 
    {
        stats.points += kills * 10 + hits * 1;
    }

    public void Respawn() {
        IsDead = false;
        healthBarManager.ChangeHealthBar(stats.playerNumber, 1);
        ragdoll.Recover();
    }
}

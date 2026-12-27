using UnityEngine;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Sound")]
    [SerializeField] private AudioClip deathClip;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 1f;

    private PlayerMovement movement;
    private PlayerCombat combat;

    private PlayerHealth health;
    private bool hasDied;

    public int respawnDelay = 10;

    [SerializeField] private GameObject playerRespawnParticles;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        health = GetComponent<PlayerHealth>();
    }

    public void Die(Vector3 hitDirection)
    {
        if (hasDied)
            return;

        hasDied = true;

        if (movement != null)
            movement.isDead = true;

        if (combat != null)
            combat.isDead = true;

        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(
                deathClip,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                deathVolume
            );
        }

        Debug.Log(name + " has died!");

        StartCoroutine(Respawn());
    }

    public IEnumerator Respawn() 
    {
        yield return new WaitForSeconds(respawnDelay);

        int playerNumber = combat.stats.playerNumber;

        Transform spawnPoint = 
            FindFirstObjectByType<GameRoomSpawner>().spawnPoints[playerNumber - 1];

        Instantiate(
            playerRespawnParticles, 
            spawnPoint.position,
            Quaternion.identity
        );

        hasDied = false;

        movement.isDead = false;
        combat.isDead = false;
        health.Respawn();

        //change position after health.Respawn as it alters position too.
        transform.position = spawnPoint.position; 

        health.currentHealth = health.maxHealth;
    }
}
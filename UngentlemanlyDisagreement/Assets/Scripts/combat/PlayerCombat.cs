
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
	private Animator anim;
    [Header("Controller")]
    [SerializeField] public int controllerSlot = 1;
    [SerializeField] private float triggerThreshold = 0.5f;

    [Header("Punch Settings")]
    [SerializeField] private Transform attackPoint;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip punchSound;
    private float punchRange;
    private float punchDamage;
    private float attackCooldown;

    [Header("Punch Knockback")]
    [SerializeField] private float PunchKnockbackForce = 5f;
    [SerializeField] private float PunchUpwardForce = 2f;
    private PlayerGear playerGear;

    private float nextAttackTime;
    private bool triggerWasPressed;

    public bool CanPunch => isActiveAndEnabled && Time.time >= nextAttackTime &&
        (playerGear == null || !playerGear.HasActiveWeapon());

    private PlayerStats stats;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        playerGear = GetComponent<PlayerGear>();
    }

	void Start(){
		anim = GetComponentInChildren<Animator>();

	}

    public void SetStats() 
    {
        stats = PlayerStatsHandler.playerStats[controllerSlot - 1];

        punchRange = stats.punchRange;
        punchDamage = stats.punchDamage;
        attackCooldown = stats.attackCooldown;
    }
		

    public void SetControllerSlot(int slot)
    {
        controllerSlot = slot;
    }

    private void Update()
    {
        int buttonIndex = 0;
        #if !(UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
                buttonIndex = 0;
#endif

        float triggerValue = Input.GetAxisRaw(
            "RightTrigger_P" + controllerSlot
        );

        bool triggerPressed = triggerValue > triggerThreshold;

        if (triggerPressed && !triggerWasPressed)
        {
            TryAttack();
            //Debug.Log("Trigger pressed: " + triggerValue);
        }

        triggerWasPressed = triggerPressed;
    }

    private void TryAttack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (playerGear != null && playerGear.HasActiveWeapon())
            playerGear.UseSelectedWeapon();
        else
            Punch();
    }

    private void Punch()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning(
                name + ": Attack Point is not assigned."
            );
            return;
        }

		anim.SetTrigger("Punch");

        if (audioSource != null && punchSound != null)
            audioSource.PlayOneShot(punchSound);

        Debug.Log(name + " punched!");

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            punchRange
        );

        HashSet<PlayerHealth> hitPlayers =
            new HashSet<PlayerHealth>();

        foreach (Collider hit in hits)
        {
            PlayerHealth target =
                hit.GetComponentInParent<PlayerHealth>();

            if (target == null || target.gameObject == gameObject || target.IsDead)
                continue;

            Vector3 direction =
    target.transform.position - transform.position;

            direction.y = 0f;

            Debug.Log(
                "ATTACKER position: " + transform.position +
                " | VICTIM position: " + target.transform.position +
                " | VICTIM forward: " + target.transform.forward +
                " | HIT direction: " + direction.normalized
            );

            //// Only hit opponents in front of this player.
            //if (Vector3.Dot(transform.forward, direction) <= 0f)
            //    continue;

            //if (!hitPlayers.Add(target))
            //    continue;

            target.TakeDamage(punchDamage, direction, GetComponent<PlayerHealth>(), PunchKnockbackForce, PunchUpwardForce);

            Debug.Log(name + " hit " + target.name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, punchRange);
    }
}

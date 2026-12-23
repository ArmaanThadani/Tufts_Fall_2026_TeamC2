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

    [Header("Taunt Settings")]
    [SerializeField]
    private AudioClip[] tauntClips =
        new AudioClip[8];

    [SerializeField, Range(0f, 1f)]
    private float tauntVolume = 1f;

    private float punchRange;
    private float punchDamage;
    private float attackCooldown;

    [Header("Punch Knockback")]
    [SerializeField] private float PunchKnockbackForce = 5f;
    [SerializeField] private float PunchUpwardForce = 2f;

    private PlayerGear playerGear;

    private float nextAttackTime;
    private bool triggerWasPressed;
    private bool tauntWasPressed;

    public bool isDead = false;

    public bool CanPunch =>
        isActiveAndEnabled &&
        Time.time >= nextAttackTime &&
        (playerGear == null || !playerGear.HasActiveWeapon());

    public PlayerStats stats;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        playerGear = GetComponent<PlayerGear>();
    }

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void SetStats(int playerNumber)
    {
        stats = PlayerStatsHandler.playerStats[playerNumber - 1];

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
        if (isDead) return;

        if (controllerSlot == -1) { // WASD

            if (Input.GetKeyDown(KeyCode.E))
            TryAttack();

            return;
        } else if (controllerSlot == -2) { // ArrowKey

            if (Input.GetKeyDown(KeyCode.Slash))
            TryAttack();
            return;
        }


        // Punching with the right trigger.
        float triggerValue = Input.GetAxisRaw(
            "RightTrigger_P" + controllerSlot
        );

        bool triggerPressed = triggerValue > triggerThreshold;

        if (triggerPressed && !triggerWasPressed)
            TryAttack();

        triggerWasPressed = triggerPressed;


        // Taunting with the Xbox Y button.
        int yButtonIndex = 3;

        #if (UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
            yButtonIndex = 19;
        #endif

        KeyCode tauntButton = (KeyCode)(
            (int)KeyCode.Joystick1Button0
            + (controllerSlot - 1) * 20
            + yButtonIndex
        );

        bool tauntPressed = Input.GetKey(tauntButton);

        if (tauntPressed && !tauntWasPressed)
            Taunt();

        tauntWasPressed = tauntPressed;
    }

    private void Taunt()
    {
        if (tauntClips == null || tauntClips.Length == 0)
            return;

        List<AudioClip> availableClips =
            new List<AudioClip>();

        foreach (AudioClip clip in tauntClips)
        {
            if (clip != null)
                availableClips.Add(clip);
        }

        if (availableClips.Count == 0)
            return;

        AudioClip selectedClip = availableClips[
            Random.Range(0, availableClips.Count)
        ];

        // Stop the previous taunt on this audio source,
        // so taunts from this player do not overlap.
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(
                selectedClip,
                tauntVolume
            );
        }
        else
        {
            AudioSource.PlayClipAtPoint(
                selectedClip,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                tauntVolume
            );
        }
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

        if (anim != null)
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

            if (target == null ||
                target.gameObject == gameObject ||
                target.IsDead)
                continue;

            Vector3 direction =
                target.transform.position - transform.position;

            direction.y = 0f;

            target.TakeDamage(
                punchDamage,
                direction,
                GetComponent<PlayerHealth>(),
                PunchKnockbackForce,
                PunchUpwardForce
            );

            Debug.Log(name + " hit " + target.name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            attackPoint.position,
            punchRange
        );
    }
}
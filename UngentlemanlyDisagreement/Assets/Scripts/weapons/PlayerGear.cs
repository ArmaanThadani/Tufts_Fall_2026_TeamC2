using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class PlayerGear : MonoBehaviour
{
    private Animator anim;
    public GameObject gun;
    public GameObject sword;
    private GameObject heldAim;

    private bool ridingBicycle;
    private bool attackInProgress;

    public bool IsRidingBicycle => ridingBicycle;

    [Header("Player Settings")]
    [SerializeField] private int playerNumber = 1;

    [Header("Gear Settings")]
    [SerializeField] private int startingSlots = 1;

    [Header("Weapon Positions")]
    [SerializeField] private Transform holdPoint;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Transform dropPoint;

    [Header("Dropped Weapons")]
    [SerializeField] private float dropLifetime = 7.5f;
    [SerializeField] private float dropForwardForce = 2f;
    [SerializeField] private float dropUpwardForce = 2f;


    private class GearItem
    {
        public WeaponDefinition weapon;
        public int usesRemaining;

        public GearItem(WeaponDefinition definition)
        {
            weapon = definition;
            usesRemaining = definition.uses;
        }
    }

    private readonly List<GearItem> gearSlots =
        new List<GearItem>();

    private int selectedSlot;
    private float previousDpadX;
    private GameObject heldModel;

    public int SelectedSlot => selectedSlot;
    public int SlotCount => gearSlots.Count;

    public void SetPlayerNumber(int number)
    {
        playerNumber = number;
    }

    private void Awake()
    {
        for (int i = 0; i < startingSlots; i++)
            gearSlots.Add(null);
    }

    private void Start()
    {
        RefreshHeldModel();
        anim = GetComponentInChildren<Animator>();
        gun.SetActive(false);
        sword.SetActive(false);

    }

    private IEnumerator DestroyAfterFrames(
        GameObject weaponObject,
        int frames,
        float frameRate)
    {
        if (weaponObject == null)
            yield break;

        float safeFrameRate = Mathf.Max(1f, frameRate);
        float delay = Mathf.Max(0, frames) / safeFrameRate;

        yield return new WaitForSeconds(delay);

        if (weaponObject != null)
            Destroy(weaponObject);
    }


    private void Update()
    {
        HandleSlotSwitching();
        HandlePickupInput();
    }

    private void HandleSlotSwitching()
    {
        if (attackInProgress)
            return;

        float dpadX = Input.GetAxisRaw(
            "DPadHorizontal_P" + playerNumber);

        if (dpadX < -0.5f && previousDpadX >= -0.5f)
            SelectPreviousSlot();
        else if (dpadX > 0.5f && previousDpadX <= 0.5f)
            SelectNextSlot();

        previousDpadX = dpadX;
    }

    private void HandlePickupInput()
    {
        //KeyCode pickupButton = (KeyCode)(
        //    (int)KeyCode.Joystick1Button2
        //    + (playerNumber - 1) * 20);

        //if (!Input.GetKeyDown(pickupButton))
        //    return;

        if (ridingBicycle)
            return;

        WeaponSpawner nearest = FindNearestAvailableSpawner();

        if (nearest != null)
            nearest.TryPickup(this);
    }

    private WeaponSpawner FindNearestAvailableSpawner()
    {
        WeaponSpawner[] spawners =
            FindObjectsByType<WeaponSpawner>(
                FindObjectsSortMode.None);

        WeaponSpawner nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (WeaponSpawner spawner in spawners)
        {
            if (!spawner.IsAvailable)
                continue;

            float distance = Vector3.Distance(
                transform.position, spawner.transform.position);

            if (distance <= spawner.PickupRange &&
                distance < nearestDistance)
            {
                nearest = spawner;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    public bool HasOpenSlot()
    {
        foreach (GearItem item in gearSlots)
        {
            if (item == null)
                return true;
        }

        return false;
    }

    public bool StoreWeapon(WeaponDefinition weapon)
    {
        if (weapon == null)
            return false;

        // Never overwrite an occupied slot.
        for (int i = 0; i < gearSlots.Count; i++)
        {
            if (gearSlots[i] != null)
                continue;

            gearSlots[i] = new GearItem(weapon);
            selectedSlot = i;
            RefreshHeldModel();

            Debug.Log(
                name + " stored " + weapon.weaponName +
                " in slot " + (i + 1));

            return true;
        }

        Debug.Log(name + " has no empty gear slots.");
        return false;
    }

    public WeaponDefinition GetSelectedWeapon()
    {
        if (selectedSlot < 0 || selectedSlot >= gearSlots.Count)
            return null;

        return gearSlots[selectedSlot]?.weapon;
    }

    public WeaponDefinition GetWeaponInSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= gearSlots.Count)
            return null;

        return gearSlots[slotIndex]?.weapon;
    }

    public void SelectNextSlot()
    {
        if (gearSlots.Count == 0)
            return;

        selectedSlot = (selectedSlot + 1) % gearSlots.Count;
        RefreshHeldModel();
        LogSelectedSlot();
    }

    public void SelectPreviousSlot()
    {
        if (gearSlots.Count == 0)
            return;

        selectedSlot =
            (selectedSlot - 1 + gearSlots.Count) % gearSlots.Count;

        RefreshHeldModel();
        LogSelectedSlot();
    }

    public void AddGearSlot()
    {
        gearSlots.Add(null);

        Debug.Log(
            name + " gained a gear slot! Total: " +
            gearSlots.Count);
    }

    private void RefreshHeldModel()
    {
        if (heldModel != null)
            Destroy(heldModel);

        heldModel = null;

        if (heldAim != null)
            Destroy(heldAim);

        heldAim = null;

        WeaponDefinition weapon = GetSelectedWeapon();

        if (weapon == null || weapon.heldPrefab == null ||
            holdPoint == null)
            return;

        heldModel = Instantiate(weapon.heldPrefab, holdPoint);
        heldModel.transform.localPosition = Vector3.zero;
        heldModel.transform.localRotation = Quaternion.identity;

        if (weapon.weaponType == WeaponType.DuelingPistol &&
            weapon.aimPrefab != null && attackPoint != null)
        {
            // Keep the guide its normal size on the scaled hand bone.
            heldAim = Instantiate(weapon.aimPrefab,
                attackPoint.position, attackPoint.rotation);
            heldAim.transform.Rotate(90f, 0f, 0f);
            heldAim.transform.position += attackPoint.forward *
                weapon.aimPrefab.transform.localScale.y;
            heldAim.transform.SetParent(attackPoint);
        }
    }

    public bool HasActiveWeapon()
    {
        return GetSelectedWeapon() != null;
    }

    public void UseSelectedWeapon()
    {
        if (attackInProgress)
            return;

        if (selectedSlot < 0 || selectedSlot >= gearSlots.Count)
            return;

        GearItem item = gearSlots[selectedSlot];

        if (item == null || item.weapon == null)
            return;

        StartCoroutine(UseWeaponWithDelay(item, selectedSlot));
    }

    private IEnumerator UseWeaponWithDelay(GearItem item, int slotIndex)
    {
        attackInProgress = true;

        WeaponDefinition weapon = item.weapon;

        // The animation begins immediately; the actual attack waits below.
        TriggerWeaponAnimation(weapon);

        if (weapon.attackDelay > 0f)
            yield return new WaitForSeconds(weapon.attackDelay);

        // Do not execute an attack if this gear item was removed meanwhile.
        if (item == null || item.weapon == null)
        {
            attackInProgress = false;
            yield break;
        }

        switch (weapon.weaponType)
        {
            case WeaponType.Sword:
                UseSword(weapon);
                break;

            case WeaponType.DuelingPistol:
                UsePistol(weapon);
                break;

            case WeaponType.BearTrap:
                ThrowTrap(weapon);
                break;

            case WeaponType.ChampagneBottle:
                ThrowBottle(weapon);
                break;

            case WeaponType.PennyfarthingBicycle:
                UseBicycle(weapon);
                break;

            case WeaponType.HuntingShotgun:
                UseShotgun(weapon);
                break;

            case WeaponType.GolfClub:
                UseGolfClub(weapon);
                break;

            case WeaponType.OilBarrel:
                ThrowOilBarrel(weapon);
                break;
        }

        item.usesRemaining--;

        if (item.usesRemaining <= 0 &&
            slotIndex >= 0 && slotIndex < gearSlots.Count &&
            gearSlots[slotIndex] == item)
        {
            bool wasThrown =
                weapon.weaponType == WeaponType.BearTrap ||
                weapon.weaponType == WeaponType.ChampagneBottle ||
                weapon.weaponType == WeaponType.PennyfarthingBicycle ||
                weapon.weaponType == WeaponType.OilBarrel;

            // DiscardSelectedWeapon uses selectedSlot, so make sure it is
            // still the slot from which this attack began.
            selectedSlot = slotIndex;
            DiscardSelectedWeapon(wasThrown);
        }

        attackInProgress = false;
    }

    private void TriggerWeaponAnimation(WeaponDefinition weapon)
    {
        if (anim == null)
            return;

        switch (weapon.weaponType)
        {
            case WeaponType.Sword:
                anim.SetTrigger("sword");
                break;
            case WeaponType.GolfClub:
                anim.SetTrigger("golf");
                break;

            case WeaponType.DuelingPistol:
                anim.SetTrigger("PIstolFIre");
                break;
            case WeaponType.HuntingShotgun:
                anim.SetTrigger("shotgun");
                break;

            case WeaponType.ChampagneBottle:
            case WeaponType.OilBarrel:
                anim.SetTrigger("Throw");
                break;
        }
    }

    private void PlayWeaponSound(AudioClip clip, float volume)
    {
        if (clip == null)
            return;

        GameObject soundObject = new GameObject("2D Weapon Sound");
        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.Play();

        Destroy(soundObject, clip.length);
    }

    private void UseSword(WeaponDefinition weapon)
    {
        if (attackPoint == null)
        {
            Debug.LogWarning(name + ": Attack Point is missing.");
            return;
        }

        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position, weapon.attackRange);

        HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>();

        foreach (Collider hit in hits)
        {
            PlayerHealth target =
                hit.GetComponentInParent<PlayerHealth>();

            if (target == null ||
                target.gameObject == gameObject ||
                !hitPlayers.Add(target))
                continue;

            Vector3 direction =
            target.transform.position - transform.position;

            direction.y = 0f;

            target.TakeDamage(
                weapon.damage,
                direction,
                GetComponent<PlayerHealth>(),
                weapon.knockbackForce,
                weapon.knockbackUpwardForce
            );
        }
    }

    private void UsePistol(WeaponDefinition weapon)
    {
        if (attackPoint == null || weapon.bulletPrefab == null)
        {
            Debug.LogWarning(name + ": Pistol bullet setup is missing.");
            return;
        }

        GameObject bullet = Instantiate(
            weapon.bulletPrefab,
            attackPoint.position,
            attackPoint.rotation);

        Bullet projectile = bullet.GetComponent<Bullet>();

        if (projectile != null)
        {
            projectile.Initialize(
                weapon.damage,
                gameObject,
                weapon.bulletSpeed,
                0f,
                weapon.knockbackForce,
                weapon.knockbackUpwardForce);
            PlayWeaponSound(weapon.attackSound, weapon.soundVolume);
            ProceduralSmokeEffect.SpawnMuzzleSmoke(
                attackPoint.position,
                false
            );
        }
        else
        {
            Debug.LogError("Bullet prefab needs a Bullet component.");
            Destroy(bullet);
        }
    }

    private void UseShotgun(WeaponDefinition weapon)
    {
        if (attackPoint == null || weapon.bulletPrefab == null)
        {
            Debug.LogWarning(name + ": Shotgun bullet setup is missing.");
            return;
        }

        Debug.Log("SHOTGUN: Starting firing sequence.");

        int pelletCount = Mathf.Max(1, weapon.shotgunPelletCount);

        Debug.Log("SHOTGUN: Attempting to fire " + pelletCount + " pellets.");

        for (int i = 0; i < pelletCount; i++)
        {
            float horizontalSpread = Random.Range(
                -weapon.shotgunSpreadAngle,
                weapon.shotgunSpreadAngle);

            float verticalSpread = Random.Range(
                -weapon.shotgunSpreadAngle,
                weapon.shotgunSpreadAngle);

            Quaternion spread = Quaternion.Euler(
                verticalSpread, horizontalSpread, 0f);

            Quaternion rotation = attackPoint.rotation * spread;

            GameObject pellet = Instantiate(
                weapon.bulletPrefab,
                attackPoint.position,
                rotation);


            Bullet projectile = pellet.GetComponent<Bullet>();

            if (projectile != null)
            {
                projectile.Initialize(
                    weapon.damage,
                    gameObject,
                    weapon.bulletSpeed,
                    weapon.shotgunRange,
                    weapon.knockbackForce,
                    weapon.knockbackUpwardForce);


            }
            else
            {
                Debug.LogError(
                    "SHOTGUN: Instantiated prefab has no Bullet component "
                    + "on its root GameObject.");

                Destroy(pellet);
            }
        }

        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);
    }

    private void UseGolfClub(WeaponDefinition weapon)
    {
        if (attackPoint == null)
        {
            Debug.LogWarning(name + ": Attack Point is missing.");
            return;
        }

        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position, weapon.attackRange);
        HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>();

        foreach (Collider hit in hits)
        {
            PlayerHealth target = hit.GetComponentInParent<PlayerHealth>();
            if (target == null || target.gameObject == gameObject ||
                target.IsDead || !hitPlayers.Add(target))
                continue;

            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0f;

            target.TakeDamage(
                weapon.damage, direction, GetComponent<PlayerHealth>(),
                weapon.knockbackForce, weapon.knockbackUpwardForce);
        }
    }

    private void ThrowOilBarrel(WeaponDefinition weapon)
    {
        if (dropPoint == null || weapon.oilBarrelPrefab == null)
        {
            Debug.LogWarning(name + ": Oil barrel setup is missing.");
            return;
        }

        Vector3 spawnPosition = dropPoint.position;
        Quaternion spawnRotation = transform.rotation;
        GameObject barrel = Instantiate(
            weapon.oilBarrelPrefab, spawnPosition, spawnRotation);

        OilBarrelProjectile oilBarrel =
            barrel.GetComponent<OilBarrelProjectile>();
        Rigidbody barrelRb = barrel.GetComponent<Rigidbody>();

        if (oilBarrel == null || barrelRb == null)
        {
            Debug.LogError(
                "Oil barrel prefab needs OilBarrelProjectile and Rigidbody components.");
            Destroy(barrel);
            return;
        }

        oilBarrel.Initialize(weapon, gameObject);
        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);
        barrelRb.linearVelocity = transform.forward * weapon.oilBarrelThrowForce
            + Vector3.up * weapon.oilBarrelUpwardForce;
    }

    private void ThrowTrap(WeaponDefinition weapon)
    {
        if (dropPoint == null || weapon.trapPrefab == null)
        {
            Debug.LogWarning(name + ": Trap setup is missing.");
            return;
        }

        GameObject trap = Instantiate(
            weapon.trapPrefab,
            dropPoint.position,
            dropPoint.rotation);

        BearTrap trapScript = trap.GetComponent<BearTrap>();

        if (trapScript != null)
            trapScript.Initialize(weapon, gameObject);

        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);

        Rigidbody trapRb = trap.GetComponent<Rigidbody>();

        if (trapRb != null)
        {
            trapRb.linearVelocity =
                transform.forward * weapon.throwForce
                + Vector3.up * weapon.throwUpwardForce;
        }
    }

    private void ThrowBottle(WeaponDefinition weapon)
    {
        if (dropPoint == null || weapon.bottlePrefab == null)
        {
            Debug.LogWarning(name + ": Bottle setup is missing.");
            return;
        }

        GameObject bottle = Instantiate(
            weapon.bottlePrefab,
            dropPoint.position,
            transform.rotation);

        ChampagneBottle bottleScript =
            bottle.GetComponent<ChampagneBottle>();

        Rigidbody bottleRb = bottle.GetComponent<Rigidbody>();

        if (bottleScript == null || bottleRb == null)
        {
            Debug.LogError(
                "Champagne bottle prefab needs ChampagneBottle and Rigidbody.");
            Destroy(bottle);
            return;
        }

        bottleScript.Initialize(weapon, gameObject);
        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);

        bottleRb.linearVelocity =
            transform.forward * weapon.throwForce
            + Vector3.up * weapon.throwUpwardForce;

        // Spin the bottle around its forward axis.
        bottleRb.angularVelocity =
            bottle.transform.right
            * weapon.bottleSpinSpeed
            * Mathf.Deg2Rad;
    }


    private void UseBicycle(WeaponDefinition weapon)
    {
        if (weapon.bicyclePrefab == null)
        {
            Debug.LogWarning(name + ": Bicycle prefab is missing.");
            return;
        }


        Vector3 spawnPosition = transform.position + transform.forward * 1.25f;
        Vector3 flatForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        if (flatForward.sqrMagnitude < 0.001f)
            flatForward = Vector3.forward;

        Quaternion spawnRotation = Quaternion.LookRotation(
            flatForward.normalized, Vector3.up);

        GameObject bicycle = Instantiate(
            weapon.bicyclePrefab, spawnPosition, spawnRotation);

        PennyfarthingRide ride = bicycle.GetComponent<PennyfarthingRide>();

        if (ride == null)
        {
            Debug.LogError(
                "Bicycle prefab needs a PennyfarthingRide component.");
            Destroy(bicycle);
            return;
        }

        PlayWeaponSound(weapon.attackSound, weapon.soundVolume);
        ridingBicycle = true;

        if (anim != null)
            anim.SetBool("biking", true);

        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        ride.Initialize(
            transform,
            playerMovement,
            playerHealth,
            weapon.bicycleRideDuration,
            weapon.bicycleRideSpeed,
            weapon.bicycleHitRadius,
            weapon.bicycleBellRadius,
            weapon.bicycleHitDamage,
            weapon.bicycleKnockbackForce,
            weapon.bicycleKnockbackUpwardForce,
            weapon.bicycleBellClip,
            playerNumber);
    }

    public void StopBicycle()
    {
        ridingBicycle = false;

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (anim != null)
            anim.SetBool("biking", false);
    }

    private void DiscardSelectedWeapon(bool wasThrown)
    {
        GearItem item = gearSlots[selectedSlot];

        if (item == null)
            return;

        WeaponDefinition weapon = item.weapon;

        if (heldModel != null)
        {
            int disappearFrames = weapon != null
                ? weapon.disappearAfterFrames
                : 0;

            float frameRate = weapon != null
                ? weapon.animationFrameRate
                : 30f;

            if (disappearFrames > 0)
            {
                // Keep the visual attached to the hand while the animation finishes.
                GameObject lingeringModel = heldModel;
                heldModel = null;

                StartCoroutine(
                    DestroyAfterFrames(
                        lingeringModel,
                        disappearFrames,
                        frameRate));
            }
            else
            {
                Destroy(heldModel);
                heldModel = null;
            }
        }

        gearSlots[selectedSlot] = null;

        // Thrown weapons are consumed instead of dropping another copy.
        if (!wasThrown && weapon.worldPrefab != null)
        {
            Vector3 position = dropPoint != null
                ? dropPoint.position
                : transform.position + transform.forward;

            GameObject dropped = Instantiate(
                weapon.worldPrefab, position, transform.rotation);

            foreach (Collider col in
                     dropped.GetComponentsInChildren<Collider>())
                col.enabled = true;

            Rigidbody droppedRb = dropped.GetComponent<Rigidbody>();

            if (droppedRb != null)
            {
                droppedRb.isKinematic = false;
                droppedRb.AddForce(
                    transform.forward * dropForwardForce
                    + Vector3.up * dropUpwardForce,
                    ForceMode.Impulse);
            }

            Destroy(dropped, dropLifetime);
        }

        RefreshHeldModel();

        Debug.Log(name + " discarded " + weapon.weaponName);
    }

    private void LogSelectedSlot()
    {
        WeaponDefinition weapon = GetSelectedWeapon();

        Debug.Log(
            name + " selected slot " + (selectedSlot + 1) + ": " +
            (weapon != null ? weapon.weaponName : "Empty"));
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        WeaponDefinition weapon = GetSelectedWeapon();

        if (weapon == null ||
            (weapon.weaponType != WeaponType.Sword &&
             weapon.weaponType != WeaponType.GolfClub))
            return;

        Gizmos.DrawWireSphere(
            attackPoint.position, weapon.attackRange);
    }
}

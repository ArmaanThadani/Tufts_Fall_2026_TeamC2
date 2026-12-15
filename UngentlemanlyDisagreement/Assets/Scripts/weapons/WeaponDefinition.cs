using UnityEngine;

public enum WeaponType
{
    Sword,
    DuelingPistol,
    BearTrap,
    ChampagneBottle,
    PennyfarthingBicycle,
    HuntingShotgun,
    GolfClub,
    OilBarrel
}

[CreateAssetMenu(fileName = "New Weapon", menuName = "Game/Weapon")]
public class WeaponDefinition : ScriptableObject
{
    public string weaponName = "New Weapon";
    public WeaponType weaponType;

    [Header("Visuals")]
    public GameObject worldPrefab;
    public GameObject heldPrefab;

    [Header("Stats")]
    public float damage = 10f;
    public int uses = 1;
    public float knockbackForce = 5f;
    public float knockbackUpwardForce = 1.5f;

    [Header("Weapon Sound")]
    public AudioClip attackSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    [Header("Weapon Disappearance")]
    [Min(0)] public int disappearAfterFrames = 0;
    [Min(1f)] public float animationFrameRate = 30f;

    [Header("Attack Timing")]
[Min(0f)]
public float attackDelay = 0f;

    [Header("Sword / Golf Club")]
    public float attackRange = 1.5f;
    public string meleeAnimationTrigger = "sword";

    [Header("Dueling Pistol")]
    public GameObject bulletPrefab;
    public GameObject aimPrefab;
    public float bulletSpeed = 25f;

    [Header("Hunting Shotgun")]
    [Min(1)] public int shotgunPelletCount = 7;
    [Min(0f)] public float shotgunSpreadAngle = 12f;
    [Min(0.1f)] public float shotgunRange = 8f;

    [Header("Bear Trap")]
    public GameObject trapPrefab;
    public float throwForce = 8f;
    public float throwUpwardForce = 4f;
    public int escapePresses = 12;

    [Header("Champagne Bottle")]
    public GameObject bottlePrefab;
    public float splashRadius = 3f;
    public float bottleSpinSpeed = 720f;

    public GameObject explosionVFX;

    [Header("Pennyfarthing Bicycle")]
    public GameObject bicyclePrefab;
    public float bicycleRideDuration = 8f;
    public float bicycleRideSpeed = 8f;
    public float bicycleHitRadius = 1.5f;
    public float bicycleBellRadius = 4f;
    public float bicycleHitDamage = 10f;
    public float bicycleKnockbackForce = 8f;
    public float bicycleKnockbackUpwardForce = 2f;
    public AudioClip bicycleBellClip;

    [Header("Oil Barrel")]
    public GameObject oilBarrelPrefab;
    public GameObject oilPuddlePrefab;
    public float oilBarrelThrowForce = 8f;
    public float oilBarrelUpwardForce = 3f;
    public float oilPuddleDuration = 12f;
    [Range(0.05f, 1f)] public float oilControlMultiplier = 0.2f;
}

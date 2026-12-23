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

    private static Material cloudMaterial;

    public void Initialize(WeaponDefinition definition, GameObject thrower)
    {
        weapon = definition;
        owner = thrower.GetComponent<PlayerHealth>();

        Collider bottleCollider = GetComponent<Collider>();

        foreach (Collider col in thrower.GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(bottleCollider, col);
        }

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

        // Spawn the procedural cloud.
        SpawnCloudEffect(position);

        // Spawn the optional explosion prefab.
        if (weapon.explosionVFX != null)
        {
            GameObject explosion = Instantiate(
                weapon.explosionVFX,
                position,
                Quaternion.identity
            );

            Destroy(explosion, 5f);
        }

        // Play the explosion sound.
        if (explosionSound != null)
        {
            GameObject soundObject =
                new GameObject("2D Champagne Impact");

            AudioSource source =
                soundObject.AddComponent<AudioSource>();

            source.clip = explosionSound;
            source.volume = explosionVolume;
            source.spatialBlend = 0f;
            source.Play();

            Destroy(soundObject, explosionSound.length);
        }

        // Apply splash damage and knockback once per player.
        HashSet<PlayerHealth> hitPlayers =
            new HashSet<PlayerHealth>();

        foreach (Collider col in
            Physics.OverlapSphere(position, weapon.splashRadius))
        {
            PlayerHealth target =
                col.GetComponentInParent<PlayerHealth>();

            if (target == null || target.IsDead ||
                !hitPlayers.Add(target))
                continue;

            Vector3 direction =
                target.transform.position - position;

            direction.y = 0f;

            target.TakeDamage(
                weapon.damage,
                direction,
                owner,
                weapon.knockbackForce,
                weapon.knockbackUpwardForce
            );
        }

        Destroy(gameObject);
    }

    private Material GetCloudMaterial()
    {
        if (cloudMaterial != null)
            return cloudMaterial;

        // Create a soft-edged circular texture.
        Texture2D texture = new Texture2D(64, 64);
        texture.name = "Procedural Soft Cloud";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - 31.5f) / 31.5f;
                float dy = (y - 31.5f) / 31.5f;

                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - distance);

                alpha *= alpha * (3f - 2f * alpha);

                texture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        texture.Apply();

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Unlit/Transparent");

        if (shader == null)
        {
            Debug.LogWarning(
                "No compatible transparent cloud shader was found."
            );

            Destroy(texture);
            return null;
        }

        cloudMaterial = new Material(shader);
        cloudMaterial.mainTexture = texture;
        cloudMaterial.name = "Procedural Cloud Material";

        return cloudMaterial;
    }
    private void SpawnCloudEffect(Vector3 position)
    {
        // Create the effect inactive to prevent premature playback.
        GameObject cloudObject = new GameObject("Champagne Cloud");
        cloudObject.SetActive(false);
        cloudObject.transform.position = position;

        ParticleSystem particles =
            cloudObject.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1.2f;
        main.startDelay = 0f;
        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.6f, 2.5f); //doubled high end, for new larger damage radius
        main.startSpeed =
            new ParticleSystem.MinMaxCurve(1.5f, 4f);
        main.startSize =
            new ParticleSystem.MinMaxCurve(1.2f, 2.2f);
        main.startColor = new Color(1f, 0.8f, 0.15f, 0.9f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 100;
        main.gravityModifier = -0.15f;

        // Emit a large burst of particles.
        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
        new ParticleSystem.Burst(0f, 55)
        });

        // Spread particles throughout a larger initial area.
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 1f;

        // Yellow-gold cloud fading to transparent.
        ParticleSystem.ColorOverLifetimeModule color =
            particles.colorOverLifetime;

        color.enabled = true;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
            new GradientColorKey(
                new Color(1f, 0.95f, 0.35f), 0f),
            new GradientColorKey(
                new Color(1f, 0.65f, 0.05f), 0.6f),
            new GradientColorKey(
                new Color(0.9f, 0.5f, 0.05f), 1f)
            },
            new GradientAlphaKey[]
            {
            new GradientAlphaKey(0.9f, 0f),
            new GradientAlphaKey(0.7f, 0.35f),
            new GradientAlphaKey(0f, 1f)
            }
        );

        color.color = gradient;

        // Expand particles as the cloud disperses.
        ParticleSystem.SizeOverLifetimeModule size =
            particles.sizeOverLifetime;

        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.6f),
                new Keyframe(1f, 1.8f)
            )
        );

        // Use the procedural soft-edged particle material.
        ParticleSystemRenderer particleRenderer =
            cloudObject.GetComponent<ParticleSystemRenderer>();

        particleRenderer.renderMode =
            ParticleSystemRenderMode.Billboard;

        Material material = GetCloudMaterial();

        if (material != null)
            particleRenderer.material = material;

        // Activate only after all settings are configured.
        cloudObject.SetActive(true);
        particles.Play();

        // Allow the cloud to finish fading.
        Destroy(cloudObject, 2.5f);
    }

    void OnDrawGizmosSelected(){
            Gizmos.DrawWireSphere(transform.position, 6);
    }
}
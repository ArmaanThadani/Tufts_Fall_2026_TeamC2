using UnityEngine;

public static class ProceduralSmokeEffect
{
    private static Material smokeMaterial;

    private static Material GetSmokeMaterial()
    {
        if (smokeMaterial != null)
            return smokeMaterial;

        Texture2D texture = new Texture2D(64, 64);
        texture.name = "Soft Smoke Texture";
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
                    x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Unlit/Transparent");

        if (shader == null)
        {
            Object.Destroy(texture);
            return null;
        }

        smokeMaterial = new Material(shader);
        smokeMaterial.mainTexture = texture;

        return smokeMaterial;
    }

    // SMALL, QUICK PUFF AT THE BULLET'S IMPACT POINT.
    public static void SpawnBulletImpact(Vector3 position)
    {
        CreateSmoke(
            position,
            6,
            0.25f,
            0.65f,
            0.3f,
            0.55f,
            new Color(0.32f, 0.32f, 0.32f),
            0.65f
        );
    }

    // LARGER, SLOWER CLOUD AT THE WEAPON'S MUZZLE.
    public static void SpawnMuzzleSmoke(
        Vector3 position,
        bool shotgun)
    {
        if (shotgun)
        {
            CreateSmoke(
                position,
                32,
                0.8f,
                1.8f,
                0.8f,
                1.5f,
                new Color(0.42f, 0.42f, 0.42f),
                0.65f
            );
        }
        else
        {
            CreateSmoke(
                position,
                36,             // More particles
                1.0f,           // Minimum particle size
                2.0f,           // Maximum particle size
                0.8f,           // Minimum lifetime
                1.4f,           // Maximum lifetime
                Color.white,    // Bright white smoke
                1.0f             // Maximum starting opacity
            );
        }
    }

    private static void CreateSmoke(
        Vector3 position,
        int particleCount,
        float minSize,
        float maxSize,
        float minLifetime,
        float maxLifetime,
        Color smokeColor,
        float startAlpha)
    {
        GameObject smokeObject = new GameObject("Smoke Effect");
        smokeObject.SetActive(false);
        smokeObject.transform.position = position;

        ParticleSystem particles =
            smokeObject.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.5f;
        main.startLifetime =
            new ParticleSystem.MinMaxCurve(minLifetime, maxLifetime);
        main.startSpeed =
            new ParticleSystem.MinMaxCurve(0.5f, 1.8f);
        main.startSize =
            new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startColor = new Color(
            smokeColor.r,
            smokeColor.g,
            smokeColor.b,
            startAlpha
        );
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = particleCount;
        main.gravityModifier = -0.08f;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, (short)particleCount)
        });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = maxSize * 0.12f;

        ParticleSystem.ColorOverLifetimeModule color =
            particles.colorOverLifetime;

        color.enabled = true;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(smokeColor, 0f),
                new GradientColorKey(smokeColor * 0.7f, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0f),
                new GradientAlphaKey(0.85f, 0.35f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        color.color = gradient;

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

        ParticleSystemRenderer renderer =
            smokeObject.GetComponent<ParticleSystemRenderer>();

        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        Material material = GetSmokeMaterial();

        if (material != null)
            renderer.material = material;

        smokeObject.SetActive(true);
        particles.Play();

        Object.Destroy(
            smokeObject,
            maxLifetime + 0.5f
        );
    }
}
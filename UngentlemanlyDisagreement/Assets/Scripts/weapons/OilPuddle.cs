using UnityEngine;

public class OilPuddle : MonoBehaviour
{
    [SerializeField] private float defaultDuration = 12f;
    [SerializeField, Range(0.01f, 1f)]
    private float defaultControlMultiplier = 0.2f;

    private float duration;
    private float controlMultiplier;

    public void Initialize(float puddleDuration, float movementControl)
    {
        duration = Mathf.Max(0.1f, puddleDuration);
        controlMultiplier = Mathf.Clamp(movementControl, 0.01f, 1f);
        Destroy(gameObject, duration);
    }

    private void Awake()
    {
        if (duration <= 0f)
            duration = defaultDuration;
        if (controlMultiplier <= 0f)
            controlMultiplier = defaultControlMultiplier;
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement != null)
            movement.ApplyOilSlippery(duration, controlMultiplier);
    }
}

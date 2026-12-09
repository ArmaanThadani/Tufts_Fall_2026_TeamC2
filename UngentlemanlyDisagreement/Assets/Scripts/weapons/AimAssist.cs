using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AimAssist : MonoBehaviour
{
    
    private Rigidbody rb;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}

using UnityEngine;

public class PlayerUIDisplay : MonoBehaviour
{
    [SerializeField] private GameObject[] UIs = new GameObject[4];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = GameSession.JoinedControllerSlots.Count; i < 4; i++) {
            UIs[i].SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public static GameHandler Instance;

    public bool devTesting = false;
    private void Awake()
    {

        //don't delete this script!
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Prevents duplicates 
        }
    }
}

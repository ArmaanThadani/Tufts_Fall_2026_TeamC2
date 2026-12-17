using System.Collections;
using UnityEngine;

public class TrainSpawner : MonoBehaviour
{
    private bool trainExists = false;

    public GameObject trainPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (trainExists == false)
            StartCoroutine(SpawnTrain());
    }

    IEnumerator SpawnTrain() 
    {
        trainExists = true;
        
        GameObject train = Instantiate(
            trainPrefab,
            transform.position,
            transform.rotation
        );

        train.GetComponent<Train>().Initialize(transform);
        
        AudioManager audioManager = FindFirstObjectByType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.PlayTrainSound();
        }
        else
        {
            Debug.LogWarning("No AudioManager found in scene to play train sound.", this);
        }

        yield return new WaitForSeconds(30f);

        trainExists = false;
    }
}

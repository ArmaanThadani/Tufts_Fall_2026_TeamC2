using System.Collections;
using UnityEngine;

public class TrainSpawner : MonoBehaviour
{
    private bool trainExists = false;
	private bool trainSwitchOn = false; 

    public GameObject trainPrefab;

//new effect: rotate train switch sign
	public Transform trainSwitch;
	public Vector3 switchOff_EulerAngles = new Vector3(-50f, 90f, -90f);
	public Vector3 switchOn_EulerAngles = new Vector3(-130f, 90f, -90f);
    public float rotationSpeed = 180f; // Degrees per second
	Quaternion targetRotation;

    void Start()
    {
        
    }

	//new effect: rotate train switch sign
	void Update(){
		if (trainSwitchOn){
        	targetRotation = Quaternion.Euler(switchOn_EulerAngles);
		}
		else {
			targetRotation = Quaternion.Euler(switchOff_EulerAngles);
		}

        // Rotate smoothly at a constant speed until reaching the target
        trainSwitch.rotation = Quaternion.RotateTowards(
            trainSwitch.rotation, 
            targetRotation, 
            rotationSpeed * Time.deltaTime
        );
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (trainExists == false){
            StartCoroutine(SpawnTrain());
		}
    }

    IEnumerator SpawnTrain() 
    {
        trainExists = true;
		trainSwitchOn = true;
        
        GameObject train = Instantiate(trainPrefab,transform.position,transform.rotation);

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

		yield return new WaitForSeconds(8f);
		trainSwitchOn = false;

        yield return new WaitForSeconds(22f);
        trainExists = false;
    }
}

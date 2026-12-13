using UnityEngine;

public class PlayerHeadFeatures : MonoBehaviour{

	public GameObject[] hats;
	public GameObject[] faceHair;

    void Start()
    {
        
    }

	public void SelectPlayerFeatures(int playerID){
		for (int i=0; i< hats.Length; i++){
			hats[i].SetActive(false);
			faceHair[i].SetActive(false);
		}
		hats[playerID].SetActive(true);
		faceHair[playerID].SetActive(true);
	}

}

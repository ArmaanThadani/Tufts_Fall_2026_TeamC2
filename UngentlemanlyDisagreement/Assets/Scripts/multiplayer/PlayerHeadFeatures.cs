using UnityEngine;

public class PlayerHeadFeatures : MonoBehaviour{

	public GameObject[] hats;
	public GameObject[] faceHair;

	public Material[] suits;
	public GameObject suit;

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

		//assign correct suit color:
		Renderer rendSuit = suit.GetComponent<Renderer>();

		rendSuit.material = suits[playerID];
	}

}

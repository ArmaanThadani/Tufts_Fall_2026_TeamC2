using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{

	//menu music management:
	public static float timeStamp = 0.0f;
	public AudioSource theMusic;


	//train sound management:
	[SerializeField] private AudioClip trainSound;
	[SerializeField] private float volume = 1f;

	//play the menu music to continue from previous menu scene
	void Start(){
		if (theMusic != null){
			if (timeStamp > theMusic.clip.length){
				return;
			} else {
				theMusic.time = timeStamp;
				theMusic.Play();
			}
		}
    }

	//update the menu music start time on scene change:
	public void UpdateMusicTime(){
		if (theMusic != null){
			timeStamp = theMusic.time; 
			Debug.Log("Updated music timestamp: " + timeStamp );
		}
	}


	public void PlayTrainSound() {
		GameObject soundObject =new GameObject("TrainSoundObject");

		AudioSource source = soundObject.AddComponent<AudioSource>();
		source.clip = trainSound;
		source.volume = volume;
		source.spatialBlend = 0f;
		source.Play();

		Destroy(soundObject, trainSound.length);
	}







}
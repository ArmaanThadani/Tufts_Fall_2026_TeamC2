using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonScripts : MonoBehaviour
{

	public string nextScene;
	public AudioSource soundFXskip;
	

    void Start(){
        
    }

    public void ButtonPress_SceneChange(){
		//SceneManager.LoadScene(nextScene);

		StartCoroutine(PlaySound(soundFXskip, nextScene));
	}

	public void QuitGame(){
		#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
		#else
			Application.Quit();
		#endif
	}

	IEnumerator PlaySound(AudioSource soundFX, string levelName){
		if (soundFX != null)
			soundFX.Play();

		yield return new WaitForSeconds(0.2f);

		//code to support continuous music in menus:
		if (GameObject.FindWithTag("MusicManager") != null){
		GameObject.FindWithTag("MusicManager").GetComponent<AudioManager>().UpdateMusicTime();
		}
		
		SceneManager.LoadScene(levelName);
	}

}

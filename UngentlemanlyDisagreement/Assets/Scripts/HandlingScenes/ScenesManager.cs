
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
	string[] levels = {"Level1Courtyard", "Level2Alleyway", "Level3Casino", "Level4Train"};

	int levelCounter = 0;
	public AudioSource soundFX1;
	public AudioSource soundFX2;
	public AudioSource soundFX3;
	public AudioSource soundFX4;


	public void GoMainMenu() {

		Debug.Log("Going back to main menu...");
		SceneManager.LoadScene("MainMenu");
		FindFirstObjectByType<PlayerStatsHandler>().ClearPlayerStats();

	}
	public void UpgradeSceneGlobal()
	{
		FindFirstObjectByType<ScenesManager>().UpgradeScene();
	}
	public void NextLevel()
	{


		SceneManager.LoadScene(levels[levelCounter]);
		levelCounter++;
		Debug.Log("LevelCounter: " + levelCounter);
	}

	public void UpgradeScene()
	{	
		if (FindFirstObjectByType<GameHandler>().devTesting == true ||
		    levelCounter > 3) 
		{
			GoMainMenu();
			levelCounter = 0;
			return;
		}


		SceneManager.LoadScene("UpgradeSelection");
		Debug.Log("Loaded Upgrade Scene");
	}

	public void StartGame()
	{
        	Debug.Log("MAIN MENU START BUTTON CLICKED!");

		FindFirstObjectByType<GameHandler>().devTesting = false;
		//StartCoroutine(PlaySound(soundFX1));
        
		SceneManager.LoadScene("ControllerLobby");
	}

	public void Settings()
	{
        	Debug.Log("Hit Settings Button");

        	//StartCoroutine(PlaySound(soundFX2));
	}

	public void Credits()
	{
		Debug.Log("Hit Settings Button");

		//StartCoroutine(PlaySound(soundFX3));
	}

	public void QuitGame()
	{
		//StartCoroutine(PlaySound(soundFX4));

		Application.Quit();	
	}

	public void DevTest()
	{
		Debug.Log("Hit DevTest Button");

		SceneManager.LoadScene("ControllerLobby");

		FindFirstObjectByType<GameHandler>().devTesting = true;
	}

    public void Level1()
	{
		Debug.Log("Hit Level1 Button");

		SceneManager.LoadScene("Level1Courtyard");
	}

    public void Level2()
	{
        	Debug.Log("Hit Level2 Button");

		SceneManager.LoadScene("Level2Alleyway");
	}

    public void Level3()
	{
        	Debug.Log("Hit Level3 Button");

		SceneManager.LoadScene("Level3Casino");
	}

    public void Level4()
	{
        	Debug.Log("Hit Level4 Button");

		SceneManager.LoadScene("Level4Train");
	}

    public void StartMatch()
	{
		Debug.Log("Hit StartMatch Button");

		if (FindFirstObjectByType<GameHandler>().devTesting == false) {
			FindFirstObjectByType<ScenesManager>().NextLevel();
		} else {
			SceneManager.LoadScene("DevTest");
		}

		FindFirstObjectByType<PlayerStatsHandler>().makePlayerStats();
	}

	IEnumerator PlaySound(AudioSource soundFX)
	{
		if (soundFX != null)
			soundFX.Play();

		yield return new WaitForSeconds(0.3f);
	}

	public void SetDevTestFalse() {
		FindFirstObjectByType<GameHandler>().devTesting = false;
	}

}

using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class TextureAnimator : MonoBehaviour{
    
	public List<Texture2D> Textures;
    public Renderer TargetRenderer;
    [Range(0, 24)] public int Speed;
	//public float currentIndex;
	
	public int currentIndex = 0;
	bool canProgress = true;

	private void Start(){
		TargetRenderer.material.SetTexture("_BaseMap", Textures[currentIndex]);
	}

    private void FixedUpdate()
    {
		if (canProgress){
			Debug.Log("progressed from frame " + currentIndex);
			canProgress = false;
			currentIndex ++;
			if (currentIndex == Textures.Count){currentIndex=0;}
			StartCoroutine(AnimationSimple());
		}
		/*
        currentIndex += Speed * Time.deltaTime;

        var i = (int)currentIndex;
		
        if (i > Textures.Count - 1)
        {
            currentIndex = 0;
            i = 0;
        }

        // _BaseMap for URP Lit  _MainTex for built in RP
        TargetRenderer.material.SetTexture("_BaseMap", Textures[i]);
		*/

		
    }

	IEnumerator AnimationSimple(){
		float delay = 1/(float)Speed;
		Debug.Log("the delay is" + delay);
		yield return new WaitForSeconds(delay);
		TargetRenderer.material.SetTexture("_BaseMap", Textures[currentIndex]);
		canProgress = true;
	}

}
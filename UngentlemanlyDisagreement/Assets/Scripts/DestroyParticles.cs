using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class DestroyParticles : MonoBehaviour
{
	public float delaytime = 2.5f;

	void Start()
    {
        StartCoroutine(DelayDestroy());
    }

	IEnumerator DelayDestroy(){
		yield return new WaitForSeconds(delaytime);
		Destroy(gameObject);
	}

}

using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarManager : MonoBehaviour {
        public GameObject[] healthBarObj = new GameObject[4];


        
        void Start() 
        {
                
        }

        void Update() {
        
        }

        
        /*1. 0.04 - 0.65
        2. 0.04 - 0.65
        3. 0.36 - 0.965
        4. 0.36 - 0.965*/
        public void ChangeHealthBar(int playerNumber, float newFillAmount) 
        {
                float newRealFill = 0f;

                if (playerNumber == 1 || playerNumber == 2) {
                        newRealFill = newFillAmount * 0.61f + 0.4f;
                } else if (playerNumber == 3 || playerNumber == 4) {
                        newRealFill = newFillAmount * 0.61f + 0.36f;
                }

                healthBarObj[playerNumber].GetComponent<Image>().fillAmount 
                        = newRealFill;
        }
}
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

        public void ChangeHealthBar(int playerNumber, int newFillAmount) 
        {
                healthBarObj[playerNumber].GetComponent<Image>().fillAmount 
                        = newFillAmount;
        }
}
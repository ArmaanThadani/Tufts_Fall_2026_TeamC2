using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonsTween_AlphaMove : MonoBehaviour{
       public AnimationCurve curveMove = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
       public AnimationCurve curveAlpha = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
       float elapsed = 0f;
       float elapsedMove = 0f;
       Image thisImage;
       public TextMeshProUGUI buttonText;

       public bool isButton1 = false;
       bool doButton1 = false;
       public bool isButton2 = false;
       bool doButton2 = false;
       public bool isButton3 = false;
       bool doButton3 = false;
	   public bool isButton4 = false;
       bool doButton4 = false;

       float timer = 0;
       float button1Timer = 0.3f;
       float button2Timer = 0.6f;
       float button3Timer = 0.9f;
	   float button4Timer = 1.2f;

       float preOffsetPos;
       float startOffset = 100f;
       Vector3 startButtonPos;

       void Start(){
              preOffsetPos = transform.position.x; //save the destination
              startButtonPos = transform.position;
              startButtonPos.x -= startOffset;
              transform.position = startButtonPos; //set the start position

              thisImage = GetComponent<Image>();
              thisImage.color = new Color(2.55f, 2.55f, 2.55f, 0f);
              buttonText = GetComponentInChildren<TextMeshProUGUI>();
              buttonText.color = new Color(2.55f, 2.55f, 2.55f, 0f);
       }

       void FixedUpdate () {
              timer += Time.deltaTime;
              if (timer >= button1Timer){doButton1 = true;}
              if (timer >= button2Timer){doButton2 = true;}
              if (timer >= button3Timer){doButton3 = true;}
			  if (timer >= button4Timer){doButton4 = true;}

              if (
                     ((isButton1) && (doButton1))
                     || ((isButton2) && (doButton2))
                     || ((isButton3) && (doButton3))
					 || ((isButton4) && (doButton4))
              ){
                     // Tween Move:
                     if(startButtonPos.x <= preOffsetPos){
                            startButtonPos.x += curveMove.Evaluate(elapsedMove) * startOffset;
                            transform.position = startButtonPos;
                     }
                    
                     // Tween Alpha:
                     if (elapsed <= 1f){
                            float newAlpha = curveAlpha.Evaluate(elapsed);
                            thisImage.color = new Color(2.55f, 2.55f, 2.55f, newAlpha);
                            buttonText.color = new Color(2.55f, 2.55f, 2.55f, newAlpha);
                     }
                     elapsed += Time.deltaTime;
                     elapsedMove += (Time.deltaTime / 10f);
              }
       }
} 
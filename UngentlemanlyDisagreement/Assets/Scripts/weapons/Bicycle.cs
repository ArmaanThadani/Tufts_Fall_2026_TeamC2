using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bicycle : MonoBehaviour {
    private Rigidbody RB;
    public GameObject bicycle;

    public Transform Right;
    public Transform Left;
    public Transform Straight;

    public float speedFWD = 50;
    public float speedBACK = 30;
    public float speedTurnFWD = 50;
    public float speedTurnBACK = 40;

    private void Start(){
        RB = gameObject.GetComponent<Rigidbody>();
    }

    private void Update() {
        if (Input.GetKey("w")){
            RB.linearVelocity += transform.forward * speedFWD * Time.deltaTime;
        }

        if (Input.GetKey("s")){
            RB.linearVelocity -= transform.forward * speedBACK * Time.deltaTime;
        }

        if (Input.GetKey("a") && Input.GetKey("w")){
            transform.Rotate(0, -30 * Time.deltaTime, 0);
            //bicycle.transform.rotation = Quaternion.Lerp(bicycle.transform.rotation, Left.rotation, 4 * Time.deltaTime);
            RB.linearVelocity += bicycle.transform.forward * speedTurnFWD * Time.deltaTime;
            RB.linearVelocity -= transform.forward * speedTurnBACK * Time.deltaTime;
        }

        if (Input.GetKey("d") && Input.GetKey("w")){
            transform.Rotate(0, 30 * Time.deltaTime, 0);
            //bicycle.transform.rotation = Quaternion.Lerp(bicycle.transform.rotation, Right.rotation, 4 * Time.deltaTime);
            RB.linearVelocity += bicycle.transform.forward * speedTurnFWD * Time.deltaTime;
            RB.linearVelocity -= transform.forward * speedTurnBACK * Time.deltaTime;
        }

        if ((!Input.GetKey("d")) && (!Input.GetKey("a"))){
            //bicycle.transform.rotation = Quaternion.Lerp(bicycle.transform.rotation, Straight.rotation, 4 * Time.deltaTime);
        }
    }
} 
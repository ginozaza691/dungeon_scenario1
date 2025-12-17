using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float FollowSpeed = 2f;
    public float yOffset =1f;
    public Transform target;
        public Transform playercamera;
    public Transform playercamera1;
    public Transform playercamera2;
    public Transform playercamera3;

    // Update is called once per frame
    void Start ()
    {
    playercamera = GameObject.Find("player").GetComponent<Transform>();
    playercamera1 = GameObject.Find("player1").GetComponent<Transform>();
    playercamera2 = GameObject.Find("player2").GetComponent<Transform>();
    playercamera3 = GameObject.Find("player3").GetComponent<Transform>();
    target = playercamera;
    }
    void Update()
    {

        Vector3 newPos = new Vector3(target.position.x,target.position.y + yOffset,-10f);
        transform.position = Vector3.Slerp(transform.position,newPos,FollowSpeed*Time.deltaTime);
                if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            setTarget(playercamera);

        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            
setTarget(playercamera1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            
setTarget(playercamera2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            
setTarget(playercamera3);
        }
    }
    public void setTarget(Transform targot)
    {
        this.target = targot;
    }
}
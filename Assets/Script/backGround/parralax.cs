using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

public class parralax : MonoBehaviour
{
public Transform cameraTranform;
public float parallaxSpeed = 0.05f;
public float imageWidth = 3.48f;
private Transform[] backGround;
private Vector3 lastcameraPos;
private void Start() {
    backGround = new Transform[3];
    backGround[0] = transform.GetChild(0);
    backGround[1] = transform.GetChild(1);
    backGround[2] = transform.GetChild(2);

    lastcameraPos = cameraTranform.position;

}
    void LateUpdate()
    {
        float cameraDelta = cameraTranform.position.x - lastcameraPos.x;
        transform.position += Vector3.right * (cameraDelta*parallaxSpeed);
        lastcameraPos = cameraTranform.position;
        foreach(Transform bg in backGround)
        {
             float camToBg = cameraTranform.position.x - bg.position.x;
             if(camToBg  > imageWidth * 1.5f)
            {
                bg.position += Vector3.right * imageWidth * 3f;
            }
            else if (camToBg < -imageWidth * 1.5f)
            {
                bg.position -= Vector3.right * imageWidth * 3f;
            }
        }
    }
}

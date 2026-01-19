using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class parallaxControl1 : MonoBehaviour
{
    public Transform cam;
    Vector3 camStarposition;
    float distance;


    GameObject[] background;
    Material[] mat;
    float[] backspeed;

    float farthestBack;

    [Range(0.01f,1f)]
    public float parallaxspeed;
    // Start is called before the first frame update
    void Start()
    {
        camStarposition = cam.position;

        int backCount = transform.childCount;
        mat = new Material[backCount];
        backspeed = new float[backCount];
        background = new GameObject[backCount];

        for (int i = 0;i < backCount; i++)
        {
            background[i] = transform.GetChild(i).gameObject;
            mat[i] = background[i].GetComponent<Renderer>().material;
        }
        Backspeedcalculate(backCount);
        }
void Backspeedcalculate(int backCount)
    {
        for(int i = 0;i < backCount; i++)
        {
            if((background[i].transform.position.z - cam.position.z) > farthestBack)
            {
                farthestBack = background[i].transform.position.z - camStarposition.z;
            }
        }
        for(int i = 0;i < backCount; i++)
        {
            backspeed[i] = 1-(background[i].transform.position.z - cam.position.z) / farthestBack;
        }
    }
    private void LateUpdate()
    {
        distance = cam.position.x - camStarposition.x;
        transform.position = new Vector3(cam.position.x,transform.position.y,0);
        
        for(int i = 0;i < background.Length; i++)
        {
            float speed = backspeed[i] * parallaxspeed;
            mat[i].SetTextureOffset("_MainTex",new Vector2(distance,0)*speed);
        }
    }
}

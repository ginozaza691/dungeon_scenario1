using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class parallaxControl : MonoBehaviour
{
    public Transform cam;
    Vector3 camStarposition;
    
    Vector2 distance; 

    GameObject[] background;
    Material[] mat;
    float[] backspeed;

    float farthestBack;
    [SerializeField]float offsetX;
    [SerializeField]float offsetY;

    [Range(0.01f, 1f)]
    public float parallaxspeed;

    void Start()
    {
        camStarposition = cam.position;

        int backCount = transform.childCount;
        mat = new Material[backCount];
        backspeed = new float[backCount];
        background = new GameObject[backCount];

        for (int i = 0; i < backCount; i++)
        {
            background[i] = transform.GetChild(i).gameObject;
            mat[i] = background[i].GetComponent<Renderer>().material;
        }
        Backspeedcalculate(backCount);
    }

    void Backspeedcalculate(int backCount)
    {
        for (int i = 0; i < backCount; i++)
        {
            if ((background[i].transform.position.z - cam.position.z) > farthestBack)
            {
                farthestBack = background[i].transform.position.z - camStarposition.z;
            }
        }
        for (int i = 0; i < backCount; i++)
        {
            backspeed[i] = 1 - (background[i].transform.position.z - cam.position.z) / farthestBack;
        }
    }

    private void LateUpdate()
    {
        // 2. คำนวณระยะห่างของกล้องเทียบกับจุดเริ่มต้น ทั้งแกน X และ Y
        distance.x = cam.position.x - camStarposition.x;
        distance.y = cam.position.y - camStarposition.y;

        // 3. ให้ Parent object ขยับตามกล้องทั้งแกน X และ Y (เก็บค่า Z เดิมไว้)
        transform.position = new Vector3(cam.position.x+offsetX, cam.position.y+offsetY, transform.position.z);
        
        for (int i = 0; i < background.Length; i++)
        {
            float speed = backspeed[i] * parallaxspeed;
            
            // 4. สั่งเลื่อน Texture (Offset) โดยใส่ทั้งระยะแกน X และ Y
            mat[i].SetTextureOffset("_MainTex", new Vector2(distance.x, distance.y) * speed);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletskill : MonoBehaviour
{
    public Transform piwpiwShootingPoint;
    public GameObject bulletPrefab;
    public float Yoffset;
    public float Xoffset;
    void Start()
    {
        Yoffset = bulletPrefab.GetComponent<skillEffect>().Yoffset;
        Xoffset = bulletPrefab.GetComponent <skillEffect>().Xoffset;
        useskill();
    }
    public void useskill()
    {
    Instantiate(bulletPrefab,new Vector3(piwpiwShootingPoint.position.x+Xoffset,piwpiwShootingPoint.position.y+Yoffset,piwpiwShootingPoint.position.z), transform.rotation);
    }
    }
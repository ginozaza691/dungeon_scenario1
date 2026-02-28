using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skilluse : MonoBehaviour
{
    public Transform piwpiwShootingPoint;
    public GameObject bulletPrefab;
    public float skillRange;
    public float Yoffset;
    public float Xoffset;
    void Start()
    {
        Yoffset = bulletPrefab.GetComponent<skillEffect>().Yoffset;
        Xoffset = bulletPrefab.GetComponent <skillEffect>().Xoffset;
        skillRange = bulletPrefab.GetComponent<skillEffect>().skillRange;
    }
    public void useskill()
    {
        if (bulletPrefab != null)
        Instantiate(bulletPrefab,new Vector3(piwpiwShootingPoint.position.x+Xoffset,piwpiwShootingPoint.position.y+Yoffset,piwpiwShootingPoint.position.z), transform.rotation);
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(piwpiwShootingPoint.position,skillRange);
    }
}
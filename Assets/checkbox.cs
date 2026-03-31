using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkbox : MonoBehaviour
{
    public bool hit = false;
    [SerializeField] Collider2D co;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            hit = true; 
            co = collision;
        }
    }
}

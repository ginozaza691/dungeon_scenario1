using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deathfake : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy"){
        Destroy(collision.gameObject);
        Destroy(gameObject);}
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class warp : MonoBehaviour
{
    public Transform targetpos;
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.TryGetComponent(out Transform transform))
        {
            transform.position = targetpos.position;
        }
    }
}

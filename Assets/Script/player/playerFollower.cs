using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerFollower : MonoBehaviour
{
float speed;
public float maxDistance;
public float minDistance;
public float lineofsite;
public Transform target;
public Transform playerTaget; 
public SpriteRenderer srd;
[SerializeField] public Rigidbody2D rb;
[SerializeField] public RectTransform rectTransform;
public playerSwich playerSwich;


void Start() 
{
    //PlayerMovement playerMovement = GetComponent<PlayerMovement>();
    rb = GetComponent<Rigidbody2D>();
    srd = GetComponent<SpriteRenderer>();
    rb.freezeRotation = true;
    //speed = playerMovement.speed;
}
private void FixedUpdate() 
    {/*
    if(target != null){
    float dir = target.position.x - rb.position.x;
    float dist = Mathf.Abs(dir);
        if(dist > maxDistance)
        {
            rb.velocity = new Vector2(Mathf.Sign(dir)*speed, rb.velocity.y);
        }
        else if (dist < minDistance)
        {
            rb.velocity = new Vector2(-Mathf.Sign(dir)*speed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
        srd.flipX = dir > 0;
    }
        else
        {
            
        }
    }
    void tar()
    {
        */
    }
    private void OnDrawGizmosSelected() 
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position,lineofsite);
        Gizmos.DrawWireSphere(transform.position,maxDistance);
    }
}

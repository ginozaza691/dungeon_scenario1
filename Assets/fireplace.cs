using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireplace : MonoBehaviour
{
 public float speed;
    private Rigidbody2D rb;
public Animator animator;
    public int rocketTime;
    public int rocketDamage;
    public float Yoffset;
    public float Xoffset;
    // private GameObject greenParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(gameObject.name == "fireplaceOnfloor")
        animator.SetBool("firefloor", true);
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * speed;
        Destroy(gameObject,rocketTime);
    }


    private void OnTriggerEnter2D(Collider2D collision){ 
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

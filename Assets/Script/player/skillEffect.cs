using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillEffect : MonoBehaviour
{
 public float speed;
    private Rigidbody2D rb;
public Animator animator;
    public float rocketTime;
    public float rocketDamage;
    public float skillRange;
    public float Yoffset;
    public float Xoffset;
    public float rotation;
    // private GameObject greenParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * speed;
        Destroy(gameObject,rocketTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(rocketDamage);
            onAnimationEnd1();
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.transform.position, skillRange);
    }
   public void onAnimationEnd1()
    {
        Destroy(this.gameObject);
    }
}

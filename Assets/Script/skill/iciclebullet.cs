using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class iciclebullet : MonoBehaviour
{
    [SerializeField]Rigidbody2D rb;
    [SerializeField] float offsetx;
    [SerializeField] float offsety;
    [SerializeField] float radius;
    [SerializeField] Collider2D hit;
    Animator animator;
    [SerializeField]LayerMask layerMask;
    void Awake()
    {
        animator = GetComponent<Animator>();
    rb = GetComponent<Rigidbody2D>();
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
     
        float facingDir = Mathf.Sign(transform.localScale.x);


        Vector2 checkPosition = new Vector2(this.transform.position.x + (offsetx * facingDir), this.transform.position.y + offsety);
        Vector2 boxSize = new Vector2(2f, 0.5f);

       
        hit = Physics2D.OverlapBox(checkPosition, boxSize, 0f, layerMask);

        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            rb.velocity = Vector2.zero;
            animator.SetTrigger("hit");
        }
        else if (hit)
        {
            animator.SetTrigger("hit");
        }
    }

    public void onAnimationend()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        float facingDir = Mathf.Sign(transform.localScale.x);
        Vector2 drawPosition = new Vector2(this.transform.position.x + (offsetx * facingDir), this.transform.position.y + offsety);
        Vector3 boxSize = new Vector3(2f, 0.5f, 1f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(drawPosition, boxSize); 
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bishopultimate : MonoBehaviour
{
    skillEffect skillEffect_;
    float radius;
    [SerializeField] LayerMask Enemy;
    [SerializeField]Rigidbody2D rb;

    void Start()
    {
        skillEffect_ = GetComponent<skillEffect>();  
         rb = GetComponent<Rigidbody2D>();

        if (skillEffect_ != null && skillEffect_.skillRange != 0)
        {
            radius = skillEffect_.skillRange;
            Collider2D coll = Physics2D.OverlapCircle(this.transform.position, radius, Enemy);
            
        }
        Animator ani = GetComponent<Animator>();
        ani.SetTrigger("so");
    }
    void Update()
    {Collider2D coll = Physics2D.OverlapCircle(this.transform.position, radius, Enemy);
        if (coll != null && coll.CompareTag("Enemy"))
            {
                rb.position = coll.transform.position;
            }
    }
}
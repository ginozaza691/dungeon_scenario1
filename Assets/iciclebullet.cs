using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class iciclebullet : MonoBehaviour
{
    [SerializeField]Rigidbody2D rb;
    Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
    rb = GetComponent<Rigidbody2D>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
        rb.velocity = Vector2.zero;
        animator.SetTrigger("hit");
        }
    }
}

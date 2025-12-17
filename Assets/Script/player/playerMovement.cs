using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private playerAttack playerAttack;
    private float horizontal;
    private float speed = 8f;
    private float jumpPower = 22f;
    private bool isFacingRight = true;


    private InputActionReference jump;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask entityLayer;
    [SerializeField] private Animator ani;
    [SerializeField] private float meleeSpeed;
    [SerializeField] private float dmg;
    [SerializeField] private Animator ani2;
    void Start()
    {
        playerAttack = GetComponent<playerAttack>();
    }
    void Update()
    {
        if (Input.GetAxis("Horizontal") != 0)
        {
            ani2.SetBool("walking", true);
            horizontal = Input.GetAxis("Horizontal");

        }
        else
        {
            ani2.SetBool("walking", false);
        }
        Flip();

        if (Input.GetButtonDown("Jump") == true && IsGrounded())
        {
            ani2.SetBool("jump", true);
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }
        else{ani2.SetBool("jump", false);}
        if (Input.GetMouseButtonDown(0))
        {
            
            playerAttack.attack(this.ani,this.meleeSpeed,this.dmg);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
    }

    private bool IsGrounded()
    {
        if (Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer) || Physics2D.OverlapCircle(groundCheck.position, 0.2f, entityLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}

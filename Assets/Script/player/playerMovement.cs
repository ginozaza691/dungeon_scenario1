using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //private playerAttack playerAttack;
    private float horizontal;
    [SerializeField] public float speed = 8f;
    public float jumpPower = 15f;
    private bool isFacingRight = true;

    private isGrounded IsGrounded;
    private InputActionReference jump;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask entityLayer;
    public Animator playerMoveentAnimation;
    
    void Start()
    {
        //playerAttack = GetComponent<playerAttack>();
    }
    void Update()
    {
        if (Input.GetAxis("Horizontal") != 0)
        {
            playerMoveentAnimation.SetBool("walking", true);
            horizontal = Input.GetAxis("Horizontal");

        }
        else
        {
            playerMoveentAnimation.SetBool("walking", false);
            horizontal = 0;
        }
        Flip();

        if (Input.GetButtonDown("Jump") == true && IsGrounded.IsGrounded)
        {
            
            playerMoveentAnimation.SetBool("jump", IsGrounded.IsGrounded);
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }
        else{playerMoveentAnimation.SetBool("jump", false);}
        if (Input.GetKeyDown(KeyCode.J))
        {
            //normal Attack
            //playerAttack.attack(this.normalAttack,this.meleeSpeed);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            //skill
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            //playerAttack.ultimate(this.playerMoveentAnimation,0,buffType.atkBuff);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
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

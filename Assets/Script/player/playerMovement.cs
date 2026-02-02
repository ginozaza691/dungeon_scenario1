using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private playerAttack playerAttack;
    private float horizontal;
    [SerializeField] public float speed = 8f;
    public float jumpPower = 15f;
    private bool isFacingRight = true;


    private InputActionReference jump;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask entityLayer;
    [SerializeField] private Animator normalAttack;
    [SerializeField] private float meleeSpeed;
    [SerializeField] private Animator playerMoveentAnimation;
    public skilluse skilluse;
    void Start()
    {
        playerAttack = GetComponent<playerAttack>();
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

        if (Input.GetButtonDown("Jump") == true && IsGrounded())
        {
            
            playerMoveentAnimation.SetBool("jump", !IsGrounded());
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }
        else{playerMoveentAnimation.SetBool("jump", !IsGrounded());}
        Debug.Log(IsGrounded());
        if (Input.GetKeyDown(KeyCode.J))
        {
        playerAttack.attack(this.normalAttack,this.meleeSpeed);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            //skill
            skilluse.useskill();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            playerAttack.ultimate(this.playerMoveentAnimation,0,buffType.atkBuff);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
    }

    public bool IsGrounded()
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

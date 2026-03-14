using System;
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
    [SerializeField] private Transform visualRoot;
    public bool IsFacingRight => isFacingRight;
      
    [SerializeField]private isGrounded IsGrounded;
    [SerializeField]private CurrentState State;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask entityLayer;
    public Animator playerMoveentAnimation;
    float baseScaleX;
    public Transform GetVisualRoot() => visualRoot;
    void Start()
    {
        visualRoot = GetComponent<Transform>();
        IsGrounded= GetComponent<isGrounded>();
        baseScaleX = Mathf.Abs(visualRoot.localScale.x);
        State = GetComponent<CurrentState>();
    }
    void Update()
    {
        switch (State.botPlayerState)
    {
        case BotPlayerState.Idle:
//            IdleState();
            break;

        case BotPlayerState.ready:
            //ReadyState();
            break;

        case BotPlayerState.moving:
         //   MovingState();
            break;

        case BotPlayerState.attacking:
          //  AttackingState();
            break;

        case BotPlayerState.playingcharecter:
            PlayingCharacterState();
            break;
    }
      
    }

    private void PlayingCharacterState()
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

        if (Input.GetKeyDown(KeyCode.Space) == true && IsGrounded.IsGrounded)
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

    private void AttackingState()
    {
        throw new NotImplementedException();
    }

    private void MovingState()
    {
        throw new NotImplementedException();
    }

    private void IdleState()
    {
        throw new NotImplementedException();
    }

    void FixedUpdate()
    {
        switch (this.State.botPlayerState){
        case BotPlayerState.playingcharecter:
           rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
            break;
        }
        
    }
    private void Flip()
{
    if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = visualRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1 : -1);
        visualRoot.localScale = scale;
    }
}
}

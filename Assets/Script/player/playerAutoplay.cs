using System.Reflection.Emit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using Pathfinding;
using System;
using UnityEngine.Analytics;

public class playerAutoplay : MonoBehaviour
{
playerAttack PlayerAttack;
[SerializeField]private CurrentState State;
public Animator animator;
public int followIndex = 10;
LeaderPositionHistory leaderHistory;
public float speed;
bool lastLeaderJump;
[SerializeField] private Transform visualRoot;
public float fireRate;
public float nextFireTime;
public Transform target;
public GameObject srd;
[SerializeField] public Rigidbody2D rb;
public float lineofsite;
public bool isLeader;
public float AttackRange;
public GameObject bullet;
public GameObject bulletParent;
public playerSwich playerSwich;
public float jumpPower;
public float forwardJumpBoost;
float baseScaleX; 
public bool IsFacingRight => visualRoot.localScale.x > 0;
[SerializeField] private Transform groundCheck;
[SerializeField] private Transform groundAheadCheck;
[SerializeField] private LayerMask groundLayer;
[SerializeField] float offsetX = 0.6f;
[SerializeField] float stopDistance = 0.1f;
[SerializeField] AIPath aIPath;
public Transform GetVisualRoot() => visualRoot;
void Start()

{
    baseScaleX = Mathf.Abs(visualRoot.localScale.x);
    PlayerAttack = GetComponent<playerAttack>();
    aIPath = GetComponentInChildren<AIPath>();
    State = GetComponent<CurrentState>();
    aIPath.maxSpeed = speed;
   rb.freezeRotation = true;
}
    void FixedUpdate()
{

    switch (State.botPlayerState)
    {
        case BotPlayerState.Idle:
            IdleState();
            break;

        case BotPlayerState.ready:
            //ReadyState();
            break;

        case BotPlayerState.moving:
            MovingState();
            break;

        case BotPlayerState.attacking:
            AttackingState();
            break;

        case BotPlayerState.playingcharecter:
            PlayingCharacterState();
            break;
    }
    }
    void Update()
{
if (outOfRange())
    {
        Transform leader = playerSwich.CurrentLeader;
        TeleportToTarget(leader.position);
    }
}
public bool outOfRange()
    {
        if (isLeader || playerSwich == null) return false;

    Transform leader = playerSwich.CurrentLeader;
    if (leader == null) return false;
        float distanceToLeader = Vector2.Distance(transform.position, leader.position);
       return(distanceToLeader > lineofsite);
    }
public void TeleportToTarget(Vector3 targetPos)
{

    rb.velocity = Vector2.zero;
    

    transform.position = targetPos;

    if (aIPath != null)
    {
        aIPath.Teleport(targetPos);
    }
    if (leaderHistory != null)
    {
        leaderHistory.frames.Clear();
    }
}

    private void PlayingCharacterState()
    {
        aIPath.enabled = false;
    }

    private void AttackingState()
{
    aIPath.enabled = true;
    LookAtTarget(); 
    if (PlayerAttack != null)
    {
        PlayerAttack.attack(PlayerAttack.attkanimator, PlayerAttack.meleeSpeed);
        if(PlayerAttack.skilluse.CanUseSkill())
       {
       PlayerAttack.skill(PlayerAttack.attkanimator,buffType.normalAttack);
       PlayerAttack.skilluse.useskill();
       }
        if (PlayerAttack.canuseUltimate())
        {
        PlayerAttack.ultimate(PlayerAttack.attkanimator,PlayerAttack.ultimatedmg,buffType.normalAttack);
        }
    }
}

    private void MovingState()
    {
        aIPath.enabled = true;
        LookAtTarget();
    }

    // ===================== JUMP =====================
    void Jump(float dir)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0f);

        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        rb.AddForce(Vector2.right * dir * forwardJumpBoost, ForceMode2D.Impulse);
    }


    // ===================== GROUND =====================
    bool IsGrounded()
    {
        if(Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer))
        return true;
        else
        return false;
    }
public void SetFacing(bool faceRight)
{

    visualRoot.localScale = new Vector3(
        faceRight ? baseScaleX : -baseScaleX,
        visualRoot.localScale.y,
        visualRoot.localScale.z
    );
}


    // ===================== DEBUG =====================
    void OnDrawGizmos()
    {
        if (groundAheadCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundAheadCheck.position,groundAheadCheck.position);

            
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position,AttackRange);
    }

    
    void FlipCheckPoint(float dir) 
    { 
        Vector3 pos = groundAheadCheck.localPosition; pos.x = Mathf.Abs(offsetX) * Mathf.Sign(dir); 
        groundAheadCheck.localPosition = pos; 
    }
void IdleState()
{
    aIPath.enabled = false;
    if (isLeader) return;
    if (playerSwich == null) return;

    Transform leader = playerSwich.CurrentLeader;
    if (leader == null) return;

    leaderHistory = leader.GetComponent<LeaderPositionHistory>();
    if (leaderHistory == null) return;

    if (leaderHistory.frames.Count <= followIndex)
        return;

    LeaderFrame frame = leaderHistory.frames[followIndex];
    Vector2 followPos = frame.position;

    float dir = followPos.x - rb.position.x;
    float moveDir = Mathf.Sign(dir);
    float dist = Mathf.Abs(dir);

    // walk
    if (dist > stopDistance && IsGrounded())
    {
        rb.velocity = new Vector2(moveDir * speed, rb.velocity.y);
    }
    // stand still
    else if (IsGrounded())
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
    if(dir > lineofsite)
        {
            rb.MovePosition(followPos);
        }

    bool faceRight;
if (State.Target != null)
{
    float dirToTarget = State.Target.transform.position.x - rb.position.x;
    faceRight = dirToTarget > 0;
}
else
{
    faceRight = frame.faceRight;
}

SetFacing(faceRight);
FlipCheckPoint(faceRight ? 1 : -1);


    if (frame.isJumping && !lastLeaderJump && IsGrounded())
    {
        Jump(moveDir);
    }

    animator.SetBool("jump", !IsGrounded());
    animator.SetBool("walking", rb.velocity.x != 0);

    lastLeaderJump = frame.isJumping;
}
private void LookAtTarget()
{
    if (target == null) return;
    bool targetIsRight = target.position.x > transform.position.x;
    SetFacing(targetIsRight);
}
}

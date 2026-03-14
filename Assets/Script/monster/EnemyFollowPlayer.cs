using System.Collections;
using System.Collections.Generic;
using Cainos.PixelArtPlatformer_VillageProps;
using JetBrains.Annotations;
using UnityEngine;

public class EnemyFollowPlayer : MonoBehaviour
{
  public  Animator animator;
public bool getTargeted;
public float speed;
public float maxDistance;
public float minDistance;
public float fireRate;
public float nextFireTime;
public float AttackRange;
public Transform target;
public SpriteRenderer srd;
[SerializeField] public Rigidbody2D rb;
public float lineofsite;
public float shootingRange;
public GameObject bullet;
public GameObject bulletParent;
public MonsterTargetFinder targetFinder;
public float jumpPower;
    public float forwardJumpBoost;
    [SerializeField] private float groundAheadDistance;
[SerializeField] private Transform groundCheck;
[SerializeField] private Transform groundAheadCheck;
[SerializeField] private LayerMask groundLayer;
MonsterCurrentState monsterCurrentState;
[SerializeField] float offsetX = 0.6f;

void Start()
    {
        monsterCurrentState = GetComponent<MonsterCurrentState>();
        rb.freezeRotation = true;
        targetFinder = gameObject.GetComponent<MonsterTargetFinder>();
    }

void FixedUpdate()
    {

switch (monsterCurrentState.monsterBotPlayerState)
        { 
            default:
            case MonsterBotPlayerState.Idle:
            idle();
            break;
            case MonsterBotPlayerState.moving:
            moving();
            break;
            case MonsterBotPlayerState.attacking:
            attacking();
            break;
            
        }
        
    }
    void idle()
    {
        
    }
    void moving()
    {
        
        if(targetFinder.Target == null) return;
        target = targetFinder.Target.transform;
        float dir = target.transform.position.x - rb.position.x;
        float moveDir = Mathf.Sign(dir);
        float dist = Mathf.Abs(dir);
        if (target == null) return;
        // ----- MOVE -----
        if (dist > maxDistance && dist < lineofsite)
        {
            if (IsGrounded())
                rb.velocity = new Vector2(moveDir * speed, rb.velocity.y);
        }
        else if (dist < minDistance && dist < lineofsite)
        {
            if (IsGrounded())
                rb.velocity = new Vector2(-moveDir * speed, rb.velocity.y);
        }
        else
        {
            if (IsGrounded())
                rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        // ----- FLIP -----
        if (srd != null)
        {
         srd.flipX = moveDir > 0;   
        }
      
        if (moveDir > 0)
        {
            FlipCheckPoint(dir);
        }
void FlipCheckPoint(float dir)
{
    Vector3 pos = groundAheadCheck.localPosition;
    pos.x = Mathf.Abs(offsetX) * Mathf.Sign(dir);
    groundAheadCheck.localPosition = pos;
}


        

        // ----- JUMP (ก่อนถึงเหว) -----
        if (IsGrounded() && IsLedgeAhead())
        {
            Jump(moveDir);
        }

    }
    void attacking()
    {
        float dir = target.position.x - rb.position.x;
        float dist = Mathf.Abs(dir);
        // norattack
        
        // skill attck
        //ultimateattack
        // ----- FIRE -----
        if(bullet != null && bulletParent != null){
        if (dist <= shootingRange && Time.time > nextFireTime && dist < lineofsite)
        {
            Fire();
        }
        }
    }

    // ===================== JUMP =====================
    void Jump(float dir)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0f);

        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        rb.AddForce(Vector2.right * dir * forwardJumpBoost, ForceMode2D.Impulse);
    }

    // ===================== FIRE =====================
    void Fire()
    {
        animator.SetTrigger("atk");
        GameObject _bullet = Instantiate(bullet, bulletParent.transform.position, Quaternion.identity);
        BulletScript __bullet = _bullet.GetComponent<BulletScript>();
        __bullet.Target = target;
        __bullet.StartGoing();
        nextFireTime = Time.time + fireRate;
    }

    // ===================== GROUND =====================
    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    bool IsLedgeAhead()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            groundAheadCheck.position,
            Vector2.down,
            groundAheadDistance,
            groundLayer
        );

        return !hit;
    }

    // ===================== DEBUG =====================
    void OnDrawGizmos()
    {
        if (groundAheadCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                groundAheadCheck.position,
                groundAheadCheck.position + Vector3.down * groundAheadDistance
            );
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position,AttackRange);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.DrawWireSphere(transform.position, lineofsite);
            if (groundCheck == null) return;

    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
    }

}
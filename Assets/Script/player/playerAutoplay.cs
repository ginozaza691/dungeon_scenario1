using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAutoplay : MonoBehaviour
{
public Animator animator;
public int followIndex = 10;
LeaderPositionHistory leaderHistory;
public float speed;
bool lastLeaderJump;
[SerializeField] private Transform visualRoot;


public float maxDistance;
public float minDistance;
public float fireRate;
public float nextFireTime;
public Transform target;
public SpriteRenderer srd;
[SerializeField] public Rigidbody2D rb;
public float lineofsite;
public bool isLeader;
public float shootingRange;
public GameObject bullet;
public GameObject bulletParent;
public playerSwich playerSwich;
public float jumpPower;
public float forwardJumpBoost;
[SerializeField] private float groundAheadDistance;
[SerializeField] private Transform groundCheck;
[SerializeField] private Transform groundAheadCheck;
[SerializeField] private LayerMask groundLayer;
[SerializeField] float offsetX = 0.6f;
[SerializeField]float stopDistance = 0.1f;

void Start()
{
    rb.freezeRotation = true;
}


void FixedUpdate()
{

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

    // FLIP
SetFacing(frame.faceRight);

    FlipCheckPoint(frame.faceRight ? 1 : -1);

if (frame.isJumping && !lastLeaderJump && IsGrounded())
{
    Jump(moveDir);
    animator.SetBool("jump",true);
}
else
        {
            animator.SetBool("jump",false);
        }
if(rb.velocity.x != 0 )
        {
            animator.SetBool("walking",true);
        }
        else
        {
            animator.SetBool("walking",false);
        }


lastLeaderJump = frame.isJumping;

        // ----- FIRE -----
        if(bullet != null && bulletParent != null){
        if (dist <= shootingRange && Time.time > nextFireTime && dist < lineofsite)
        {
            Fire();
        }}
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
    void SetFacing(bool faceRight)
{
    Vector3 scale = visualRoot.localScale;
    scale.x = Mathf.Abs(scale.x) * (faceRight ? 1 : -1);
    visualRoot.localScale = scale;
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
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
        Gizmos.DrawWireSphere(transform.position, maxDistance);
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.DrawWireSphere(transform.position, lineofsite);
    }
    void FlipCheckPoint(float dir) 
    { 
        Vector3 pos = groundAheadCheck.localPosition; pos.x = Mathf.Abs(offsetX) * Mathf.Sign(dir); groundAheadCheck.localPosition = pos; 
        }

}

using System.Collections;
using System.Collections.Generic;
using Cainos.PixelArtPlatformer_VillageProps;
using JetBrains.Annotations;
using Pathfinding;
using UnityEngine;

public class EnemyFollowPlayer : MonoBehaviour
{
    public bool fly;
    public Animator animator;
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
    [SerializeField]MonsterCurrentState monsterCurrentState;
    [SerializeField] MonsterAttack monsterAttack;
    [SerializeField] AIPath aIPath;
    
    // 🌟 เก็บ moveDir ไว้เป็น float เหมือนเดิม
    public float moveDir; 
    
    // 🌟 เพิ่ม isFacingRight เพื่อให้สคริปต์อื่นนำไปใช้ต่อได้ ( monsterMove.isFacingRight ? 1f : -1f; )
    public bool isFacingRight = true;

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
        animator.SetBool("walk", false);
    }
    
    void moving()
    {
        // 🌟 ดึงเป้าหมายมาคำนวณทิศทางและการหันหน้า "เสมอ" ไม่ว่าจะเดินพื้นหรือบิน
        if (targetFinder.Target == null) return;
        target = targetFinder.Target.transform;

        float dir = target.position.x - rb.position.x;
        
        moveDir = Mathf.Sign(dir); 
        isFacingRight = moveDir > 0;

        // เรียกให้หันหน้าหาผู้เล่น
        FacePlayer();

        if(!fly)
        {
            // --- LOGIC สำหรับมอนสเตอร์เดินพื้น ---
            aIPath.enabled = false;

            float dist = Mathf.Abs(dir);
            float horizontalVelocity = 0;

            if (dist < lineofsite)
            {
                if (dist > maxDistance) 
                {
                    horizontalVelocity = moveDir * speed;
                    animator.SetBool("walk", true);
                }
                else if (dist < minDistance) 
                {
                    horizontalVelocity = -moveDir * speed;
                    animator.SetBool("walk", true);
                }
                else 
                {
                    animator.SetBool("walk", false);
                }
            }
            else if(target.name == "fakeTarget")
            {
                horizontalVelocity = moveDir * speed;
                animator.SetBool("walk", true);
            }

            rb.velocity = new Vector2(horizontalVelocity, rb.velocity.y);

            if (IsGrounded() && IsLedgeAhead() && horizontalVelocity != 0)
            {
                Jump(moveDir);
            }
        }
        else
        {
            // --- LOGIC สำหรับมอนสเตอร์บิน ---
            aIPath.enabled = true;
            aIPath.canMove = true; // เปิดให้เดิน
            
            // 🌟 อัปเดตเป้าหมายให้ A* บินไปหาด้วย
            aIPath.destination = target.position; 
            
            // ถ้ามีแอนิเมชันบิน สามารถสั่ง set bool ตรงนี้ได้เลยครับ (ถ้าใช้ parameter "walk" ร่วมกันก็เปิดไว้ได้)
            animator.SetBool("walk", true);
        }
    }

   void attacking()
    {
        if (targetFinder.Target == null) return;
        target = targetFinder.Target.transform;

        float dir = target.position.x - rb.position.x; 

        // 🌟 วัดระยะห่างจริงๆ แบบวงกลม (ใช้ทั้งแกน X และ Y)
        float dist = Vector2.Distance(rb.position, target.position);

        moveDir = Mathf.Sign(dir); 
        isFacingRight = moveDir > 0;

        FacePlayer();
        
        // ถ้าเป็นมอนสเตอร์บิน ให้สั่งหยุดเดินผ่าน A* ชั่วคราวตอนกำลังง้างตี
        if (fly && aIPath != null)
        {
            aIPath.canMove = false; 
        }

        // ❌ เอาบรรทัดนี้ออกไปเลยครับ (float dist = Mathf.Abs(dir);) เพื่อไม่ให้ค่าทับกัน

        if (monsterAttack != null)
        {
            monsterAttack.attack(monsterAttack.attkanimator, monsterAttack.meleeSpeed);
            if(monsterAttack.skilluse.CanUseSkill())
            {
                monsterAttack.skill(monsterAttack.attkanimator, buffType.normalAttack);
                monsterAttack.skilluse.useskill();
            }
            if (monsterAttack.canuseUltimate())
            {
                monsterAttack.ultimate(monsterAttack.attkanimator, buffType.normalAttack);
                monsterAttack.skilluse.useUltimate();
            }
        }

        // ----- FIRE -----
        if(bullet != null && bulletParent != null){
            // เงื่อนไขยิง: ระยะเป้าหมายต้องอยู่ในระยะยิง, คูลดาวน์พร้อม, และไม่เกินระยะมองเห็น
            if (dist <= shootingRange && Time.time > nextFireTime && dist < lineofsite)
            {
                Fire();
            }
        }
    }

    // ===================== เพิ่มฟังก์ชันนี้เข้าไปใหม่ =====================
    void FacePlayer()
    {
        if (srd != null)
        {
            // ถ้า Sprite วาดต้นฉบับหันไปทางซ้าย ให้ใช้: srd.flipX = isFacingRight;
            // ถ้า Sprite วาดต้นฉบับหันไปทางขวา ให้ใช้: srd.flipX = !isFacingRight;
            
            srd.flipX = !isFacingRight; 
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
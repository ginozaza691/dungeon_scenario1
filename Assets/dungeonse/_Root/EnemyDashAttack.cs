using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] // สคริปต์นี้ต้องการ rb ของตัวเองเพื่อเคลื่อนที่ตาม
public class DashAndFollow : MonoBehaviour
{
    [Header("ตั้งค่าการค้นหามอนสเตอร์")]
    public float detectRadius = 30f;    // รัศมีการสแกนหาผู้เล่น
    public LayerMask layerMask;         // เลือก Layer ของผู้เล่น (ถ้าตั้งไว้)
    public string enemyTag = "Enemy";   // Tag ของมอนสเตอร์

    [Header("ตั้งค่าการตามมอนสเตอร์")]
    public float followSpeed = 25f;      // ความเร็วในการตาม (ควรมากกว่า dashSpeed)
    public float stopFollowDistance = 1f; // ระยะที่จะหยุดตาม

    [Header("ตั้งค่าการพุ่งโจมตี")]
    public float dashSpeed = 20f;       // ความเร็วตอนพุ่ง
    public float dashDuration = 0.3f;   // ระยะเวลาที่พุ่ง (วินาที)
    public float dashCooldown = 5f;     // คูลดาวน์ก่อนพุ่งครั้งต่อไป

    [Header("ตั้งค่าดาเมจ")]
    public float damageAmount = 450f;    // ดาเมจที่จะทำกับผู้เล่น
    public string playerTag = "Player"; // Tag ของผู้เล่น

    private Rigidbody2D selfRb;         // Rigidbody ของตัวเอง (เพื่อตามมอน)
    private Rigidbody2D targetRb;       // Rigidbody ของมอนสเตอร์ (เพื่อสั่งพุ่ง)
    private Transform targetTransform;  // Transform ของมอนสเตอร์ (เพื่อหาทิศทาง)
    
    private bool isFollowing = false;
    public bool isDashing { get; private set; }
    private bool canDash = true;

    // 🌟 ดึง Rigidbody ของตัวเองตั้งแต่เริ่มเกมไปเลย
    void Start()
    {
        selfRb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 🌟 1. ค้นหามอนสเตอร์ที่ใกล้ที่สุด (ถ้ายังไม่มีเป้าหมาย)
        if (targetRb == null && canDash)
        {
            Collider2D coll = Physics2D.OverlapCircle(transform.position, detectRadius, layerMask);
            if (coll != null && coll.CompareTag(enemyTag))
            {
                targetRb = coll.GetComponent<Rigidbody2D>();
                targetTransform = coll.transform;
            }
        }

        // 🌟 2. สั่งพุ่ง
        if (targetRb != null)
        {
            TriggerDash();
        }

        // 🌟 3. เคลื่อนที่ตามมอนสเตอร์ (ถ้ากำลังตามอยู่)
        if (isFollowing && targetTransform != null)
        {
            FollowTarget();
        }
    }

    // ฟังก์ชันสั่งพุ่งแบบที่คุณเคยมี
    public void TriggerDash()
    {
        if (canDash && !isDashing && targetRb != null)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;
        isFollowing = true; // 🌟 เริ่มตามทันทีที่มอนพุ่ง

        // เก็บแรงโน้มถ่วงเดิม ปิดไว้ชั่วคราว
        float originalGravity = targetRb.gravityScale;
        targetRb.gravityScale = 0f;

        // เช็คทิศทางหันหน้าจาก localScale ของมอนสเตอร์
        float facingDirection = Mathf.Sign(targetTransform.localScale.x);

        // ใส่แรงพุ่ง
        targetRb.linearVelocity = new Vector2(facingDirection * dashSpeed, 0f);

        // รอจนหมดเวลาพุ่ง
        yield return new WaitForSeconds(dashDuration);

        // หยุดพุ่ง คืนค่าแรงโน้มถ่วง
        if (targetRb != null)
        {
            targetRb.linearVelocity = Vector2.zero;
            targetRb.gravityScale = originalGravity;
        }
        isDashing = false;

        // รอคูลดาวน์ก่อนพุ่งรอบต่อไป
        yield return new WaitForSeconds(dashCooldown);
        
        // 🌟 ล้างค่าเป้าหมาย เพื่อให้สแกนหาตัวใหม่ได้
        targetRb = null;
        targetTransform = null;
        canDash = true;
    }

    // 🌟 เพิ่มฟังก์ชันนี้เข้าไปใหม่ เพื่อตามมอนสเตอร์
    private void FollowTarget()
    {
        // คำนวณระยะห่าง
        float distance = Vector2.Distance(transform.position, targetTransform.position);

        // ถ้าใกล้พอแล้ว ให้หยุดตาม
        if (distance <= stopFollowDistance)
        {
            StopFollowing();
            return;
        }

        // เคลื่อนที่ rb ของตัวเองไปหา rb ของมอนสเตอร์
        // ใช้ velocity เพื่อความปลอดภัยในการชน
        Vector2 targetPosition = targetTransform.position;
        selfRb.linearVelocity = (targetPosition - (Vector2)transform.position).normalized * followSpeed;
    }

    private void StopFollowing()
    {
        selfRb.linearVelocity = Vector2.zero;
        isFollowing = false;
        Destroy(this.gameObject);
    }

    // ===================================================
    // ⚠️ ข้อควรระวังเรื่องการทำดาเมจ
    // ===================================================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 🌟 ถ้าระบบเลือด Player เป็น trigger ให้ใช้ OnTriggerEnter2D แทนครับ
        if (isDashing && collision.gameObject.CompareTag(playerTag))
        {
            DealDamageToPlayer(collision.gameObject);
        }
    }

    private void DealDamageToPlayer(GameObject player)
    {
        // ดึงคอมโพเนนต์ HealthManager ของผู้เล่น (เปลี่ยนให้ตรงกับสคริปต์ของคุณ)
        if (player.TryGetComponent(out HealthManager healthManager))
        {
            // healthManager.TakeDamage(damageAmount); // ปลดคอมเมนต์แล้วเปลี่ยนให้ตรงกับระบบเลือดของคุณ
            
            Debug.Log("พุ่งชนผู้เล่น! ทำดาเมจ: " + damageAmount);
            
            // เพื่อไม่ให้มอนพุ่งทะลุตัวผู้เล่นไปไกลหลังจากชนโดน ให้หยุดพุ่งทันที
            StopDashEarly(); 
        }
    }

    private void StopDashEarly()
    {
        // หยุดความเร็วของมอนสเตอร์เมื่อชนโดนเป้าหมาย
        if (targetRb != null) targetRb.linearVelocity = Vector2.zero;
        isDashing = false;
        StopFollowing(); // หยุดตามทันที
    }
}
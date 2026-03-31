using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [Header("ตั้งค่ากระสุน")]
    public float speed = 5f;          // ความเร็วกระสุน
    public float rotateSpeed = 200f;  // ความไวในการหันหน้าเลี้ยวตามผู้เล่น
    public float lifeTime = 5f;  
    public float damage;     // เวลาที่จะทำลายตัวเองถ้าไม่โดนอะไรเลย (วินาที)
    
    // 🌟 ตัวแปรที่ EnemyFollowPlayer ส่งค่ามาให้
    public Transform Target;          

    private bool isGoing = false;
    private Rigidbody2D rb;

    void Awake()
    {
        // ดึง Rigidbody2D ของกระสุนมาใช้
        rb = GetComponent<Rigidbody2D>();
    }

    // 🌟 ฟังก์ชันที่ EnemyFollowPlayer สั่งให้กระสุนเริ่มทำงาน
    public void StartGoing()
    {
        isGoing = true;
        
        // สั่งให้กระสุนทำลายตัวเองเมื่อหมดเวลา (กันกระสุนล้นฉาก)
        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        // ถ้ายังไม่สั่งยิง หรือไม่มีเป้าหมาย ให้หยุดทำงาน
        if (!isGoing || Target == null) return;

        // 1. คำนวณทิศทางจากกระสุน ไปหา ผู้เล่น
        Vector2 direction = (Vector2)Target.position - rb.position;
        direction.Normalize();

        // 2. คำนวณการหมุนเพื่อเลี้ยวหัวกระสุนไปหาผู้เล่น (Homing)
        float rotateAmount = Vector3.Cross(direction, transform.right).z;
        rb.angularVelocity = -rotateAmount * rotateSpeed;

        // 3. พุ่งไปข้างหน้าตามทิศทางที่หันหน้าอยู่
        rb.velocity = transform.right * speed;
    }

    // ===================== ตรวจจับการชน =====================
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // ถ้าชนมอนสเตอร์ตัวที่ยิงมันออกมา ให้ข้ามไป (ไม่ทำลายตัวเอง)
        // ** อย่าลืมไปตั้ง Tag มอนสเตอร์ให้เป็น "Enemy" ด้วยนะครับ **
        if (hitInfo.CompareTag("Enemy")) return;

        // ถ้าชนผู้เล่น
        if (hitInfo.CompareTag("Player"))
        {
            hitInfo.GetComponent<HealthManager>().takingDamage(damage);

            Destroy(gameObject); // ทำลายกระสุน
        }
        // ถ้าชนกำแพง หรือ พื้น (Layer "Ground")
        else if (hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject); // ชนกำแพงแล้วระเบิดทิ้ง
        }
    }
}
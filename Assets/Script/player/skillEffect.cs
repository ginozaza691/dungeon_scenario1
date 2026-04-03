using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skillEffect : MonoBehaviour
{
    public string SanderName;
    public Transform Target;
    public float speed;
    private Rigidbody2D rb;
    public Animator animator;
    public float rocketTime;
    [SerializeField] float timeBeforeDispear;
    public float rocketDamage;
    public float skillRange;
    public float Yoffset;
    public float Xoffset;

    [Tooltip("องศาที่ต้องการให้พุ่งเฉียงลง (เช่น 45 คือเฉียงลง 45 องศาพอดี)")]
    public float rotation; // ตอนนี้ตัวแปรนี้จะคุมทั้งทิศทางและภาพ
    
    private float _direction = 1f;

    public void SetDirection(float dir)
    {
        _direction = dir;
        
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // 🟢 1. คำนวณเวกเตอร์ทิศทางจากองศา (rotation)
        // เปลี่ยนองศาให้เป็น เรเดียน เพื่อใช้กับ Math (Unity 2D มุม 0 คือทิศขวา)
        // เนื่องจากต้องการ "เฉียงลง" เราจะติดลบที่มุม
        float angleInRadian = -rotation * Mathf.Deg2Rad; 

        // คำนวณค่า X และ Y ตามหลักตรีโกณมิติ
        float moveX = Mathf.Cos(angleInRadian) * _direction; // คูณ direction เพื่อหันซ้าย/ขวา
        float moveY = Mathf.Sin(angleInRadian); // ค่า sin ของมุมลบ จะได้ค่าลบ (พุ่งลง) เสมอ

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

        // เซ็ตความเร็ว RigidBody ตามทิศทางที่คำนวณได้
        rb.velocity = moveDirection * speed;

        // 🟢 2. หมุนหัวสไปรท์ให้สอดคล้องกับทิศทาง (หมุนแกน Z สำหรับ 2D)
        // ถ้าหันขวา ให้หมุนติดลบ (Rotation ทิ่มลง), ถ้าหันซ้าย ให้หมุนค่าบวก (Rotation ทิ่มขึ้นในแกน Z แต่ภาพจะทิ่มลงซ้าย)
        float zRotation = (_direction > 0) ? -rotation : rotation;
        transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // เซ็ตให้ทำลายตัวเองตามเวลาที่กำหนด
        Destroy(gameObject, timeBeforeDispear);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(rocketDamage);
            Sstatic.Instance.TotalDmg(rocketDamage, SanderName);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(this.transform.position, skillRange);
    }
}
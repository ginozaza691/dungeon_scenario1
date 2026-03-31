using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kingultimate : MonoBehaviour
{
    [Header("Settings")]
    public Vector3 offset = new Vector3(0, 0, 0); // เผื่ออยากให้วาร์ปไปอยู่เหนือหัวหรือกลางตัว
    public LayerMask kingLayer; // แนะนำให้เลือก Layer จาก Inspector (ใช้ 1 << 9)
    
    [SerializeField]private Transform king;

    void Start()
{
    if (king == null)
    {
        // 1. ค้นหา Collider ทั้งหมดในระยะ 100f ที่อยู่ใน kingLayer
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 100f, kingLayer);

        // 2. วนลูปเช็คว่าตัวไหนชื่อ "King"
        foreach (var hit in hits)
        {
            if (hit.name == "King")
            {
                king = hit.transform;
                break; // เจอแล้วให้หยุดลูปทันที
            }
        }
    }

    // 3. ถ้าเจอ King แล้ว (ไม่ว่าจะจากลูปหรือมีค่าอยู่แล้ว) ให้วาร์ปไปหาทันที
    if (king != null)
    {
        transform.position = king.position + (Vector3)offset;
    }
}
    private void Update()
    {
        // 1. หาเป้าหมาย King ถ้ายังไม่เจอ
        if (king == null)
        {
            // ระยะ 2 หน่วย, Layer ที่ตั้งไว้
            Collider2D hit = Physics2D.OverlapCircle(transform.position, 30f, kingLayer);
            
            if (hit != null && hit.name == "King")
            {
                king = hit.transform;
                
                // (Option) ถ้าอยากให้เป็นลูกของ King ไปเลยเพื่อให้หมุนตามกัน
                // transform.SetParent(king); 
            }
        }
    }

    // ใช้ LateUpdate เพื่อให้การติดตาม "นิ่ง" ที่สุด
    private void LateUpdate()
    {
        if (king != null)
        {
            // วาร์ปติดตัวทันที พร้อมบวกค่า Offset
            transform.position = king.position + offset;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}
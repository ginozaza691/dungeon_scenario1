using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainbowColor : MonoBehaviour
{

    [Header("ตั้งค่าความเร็ว")]
    [Tooltip("ความเร็วในการเปลี่ยนสี (ยิ่งมากยิ่งไว)")]
    public float speed = 1.0f;

    [Header("ตั้งค่าความสดของสี")]
    [Range(0f, 1f)]
    [Tooltip("ความสดของสี (1 = สีสดมาก, 0 = สีโทนเทา)")]
    public float saturation = 1.0f;

    [Range(0f, 1f)]
    [Tooltip("ความสว่างของสี (1 = สว่างสุด, 0 = ดำสนิท)")]
    public float value = 1.0f;

    [SerializeField]private SpriteRenderer spriteRenderer;
    private float currentHue = 0f;

    void Update()
    {
        // 1. คำนวณค่า Hue ใหม่ตามเวลาและความเร็ว
        // Time.deltaTime ทำให้การเปลี่ยนสีลื่นไหลไม่ขึ้นกับ Frame Rate
        currentHue += speed * Time.deltaTime;

        // 2. ทำให้ค่า Hue วนลูปอยู่ระหว่าง 0 ถึง 1 เสมอ
        // (ในทางคณิตศาสตร์ 0.0 และ 1.0 คือสีแดงเหมือนกัน มันจะวนครบรอบพอดี)
        if (currentHue > 1.0f)
        {
            currentHue -= 1.0f;
        }

        // 3. แปลงค่า HSV ให้เป็น RGB (Red, Green, Blue) ที่ Unity ใช้
        // เราคงค่า Saturation และ Value ไว้ตามที่ตั้งค่า
        Color finalColor = Color.HSVToRGB(currentHue, saturation, value);

        // 4. นำสีที่ได้ไปใส่ใน SpriteRenderer
        spriteRenderer.color = finalColor;
    }
}


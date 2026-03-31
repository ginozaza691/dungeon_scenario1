using UnityEngine;

public class UISlotSpawner : MonoBehaviour
{
    [Header("ตั้งค่าการสร้าง UI Slot")]
    [Tooltip("ลาก Prefab ของช่อง UI Slot มาใส่ตรงนี้")]
    public GameObject slotPrefab;
    
    [Tooltip("ลาก Panel หรือ Layout Group ที่ต้องการให้ Slot ไปเรียงอยู่ข้างในมาใส่")]
    public Transform slotParent;

    /// <summary>
    /// ฟังก์ชันรับค่า CharacterSO มาเพื่อสร้าง Slot ใหม่ 1 อัน
    /// </summary>
    void Start()
    {
        for (int i = 0;i < playerspwner.Instance.allplayerspawner.Count; i++)
        {
            SpawnCharacterSlot(playerspwner.Instance.allplayerspawner[i]);
        }
    }
    public void SpawnCharacterSlot(CharacterSO characterData)
    {
        // ป้องกัน Error กรณีลืมลากของมาใส่
        if (slotPrefab == null || slotParent == null)
        {
            Debug.LogError("กรุณาใส่ Slot Prefab และ Slot Parent ให้ครบถ้วนใน Inspector ครับ!");
            return;
        }

        // 1. เสก UI Slot Prefab ไปเป็นลูกของ slotParent ทันที
        GameObject newSlot = Instantiate(slotPrefab, slotParent);

        // 2. ค้นหาสคริปต์ 'cha' บน UI Slot ที่เพิ่งเสกขึ้นมา
        if (newSlot.TryGetComponent<cha>(out cha chaScript))
        {
            // 3. ยัดค่า characterData ลงไปในตัวแปร charecter
            chaScript.characterSO = characterData;
            
            // 💡 แนะนำเพิ่มเติม: ถ้าในสคริปต์ cha มีฟังก์ชันสำหรับอัปเดตพวกรูปภาพ/ชื่อ 
            // ให้เรียกใช้ตรงนี้ได้เลย เช่น chaScript.UpdateSlotUI();
        }
        else
        {
            Debug.LogWarning("สร้าง UI Slot สำเร็จ แต่ไม่พบสคริปต์ 'cha' บน Prefab ตัวนี้ครับ!");
        }
    }
}
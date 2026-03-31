using System.Collections.Generic;
using UnityEngine;

public class SelectCharecterUI : MonoBehaviour
{
    [Header("ลิสต์ตัวละครทั้งหมด (อิงตาม Index 0, 1, 2...)")]
    public List<CharacterSO> allPlayer_;

    [Header("ตำแหน่งในทีมที่กำลังจัดอยู่")]
    [Tooltip("0 = หัวหน้าทีม, 1 = ลูกทีม 1, 2 = ลูกทีม 2")]
    public int currentSlotIndex = 0;

    /// <summary>
    /// ฟังก์ชันสำหรับกำหนดว่าจะเลือกตัวละครลง "ตำแหน่งไหน" ในทีม
    /// (เช่น กดปุ่มเพื่อบอกว่าจะเปลี่ยนตัวหัวหน้าทีมนะ)
    /// </summary>
    void Start()
    {
        allPlayer_ = playerspwner.Instance.allplayerspawner;
    }
    public void SetTeamSlot(int slotIndex)
    {
        currentSlotIndex = slotIndex;
        Debug.Log($"กำลังเลือกตัวละครให้ช่องที่: {currentSlotIndex}");
    }

    /// <summary>
    /// ฟังก์ชันสำหรับเลือกตัวละครเข้าทีม
    /// (ผูกกับปุ่มรูปตัวละครแต่ละตัว)
    /// </summary>
    /// <param name="characterIndex">Index ของตัวละครในลิสต์ allPlayer</param>
    public void SelectCharacterForTeam(int characterIndex)
    {
        // 1. เช็คความปลอดภัยกัน Error
        if (TeamManager.Instance == null)
        {
            Debug.LogError("หา TeamManager ไม่เจอครับ! ลืมวางไว้ในฉากหรือเปล่า?");
            return;
        }

        if (characterIndex < 0 || characterIndex >= allPlayer_.Count)
        {
            Debug.LogWarning("Index ตัวละครไม่ถูกต้องครับ! ไม่มีใน allPlayer");
            return;
        }

        // 2. ดึงลิสต์ของ TeamManager มาจัดการ
        List<int> teamIDs = TeamManager.Instance.selectedCharacterIDs;

        // ถ้าช่องใน List ยังมีไม่พอ ให้ Add เพิ่มไปก่อน (ป้องกัน Out of Range)
        while (teamIDs.Count <= currentSlotIndex)
        {
            teamIDs.Add(0); // ใส่ 0 เป็นค่า Default ไปก่อน
        }

        // 3. เซ็ตค่า Index ตัวละครที่เลือก ลงไปในช่องที่กำลังจัดอยู่
        teamIDs[currentSlotIndex] = characterIndex;

        Debug.Log($"บันทึกสำเร็จ: ตำแหน่งที่ {currentSlotIndex} คือตัวละคร {allPlayer_[characterIndex].name} (Index: {characterIndex})");
    }
}
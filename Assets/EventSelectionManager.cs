using UnityEngine;
using UnityEngine.UI;

public enum GameEventType
{
    BishopEvent1,
    BishopEvent2,
    KnightEvent1
}

[System.Serializable]
public struct EventSelectionData
{
    [Tooltip("เลือก Event เพื่อผูกกับตัวแปรใน Save")]
    public GameEventType eventType;

    [Tooltip("ปุ่มของ Event นี้")]
    public Button eventButton;

    [Tooltip("รูปแม่กุญแจ (ถ้ามี)")]
    public GameObject lockImage;
}

public class EventSelectionManager : MonoBehaviour
{
    [Header("ตั้งค่าข้อมูลปุ่ม Event ต่างๆ")]
    public EventSelectionData[] events;

    private void Start()
    {
        // 1. โหลดข้อมูลล่าสุดจากเซฟเกมก่อนเช็ค UI
        if (GameSaveManager.instance != null)
       {
         GameSaveManager.instance.LoadGame();
       }
        
        // 2. อัปเดตสถานะปุ่ม
        CheckEventLocks();
    }

    private void CheckEventLocks()
    {
        for (int i = 0; i < events.Length; i++)
        {
            // เช็คว่า Event นี้ผ่านเงื่อนไขปลดล็อคหรือยัง
            bool isUnlocked = IsEventUnlocked(events[i].eventType);

            // ถ้าปลดล็อคแล้ว ปุ่มจะกดได้ (interactable = true) ถ้ายังก็จะกดไม่ได้
            if (events[i].eventButton != null)
            {
                events[i].eventButton.interactable = isUnlocked;
            }

            // ถ้ายืนยันว่าปลดล็อคแล้ว ให้ปิดรูปแม่กุญแจ (SetActive = false)
            if (events[i].lockImage != null)
            {
                events[i].lockImage.SetActive(!isUnlocked);
            }
        }
    }

    // ฟังก์ชันสำหรับเช็คตัวแปรใน GameSaveManager
    private bool IsEventUnlocked(GameEventType type)
    {
        if (GameSaveManager.instance == null) return false;

        switch (type)
        {
            case GameEventType.BishopEvent1:
                return GameSaveManager.instance.isBishopEvent1Done;
                
            case GameEventType.BishopEvent2:
                return GameSaveManager.instance.isBishopEvent2Done;
                
            case GameEventType.KnightEvent1:
                return GameSaveManager.instance.isKnightEvent1Done;
                
            default:
                return false;
        }
    }
}
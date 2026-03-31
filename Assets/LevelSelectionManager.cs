using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public struct LevelData
{
    [Tooltip("ลาก Button ของด่านนี้มาใส่ (เพื่อสั่งปิดการกดถ้ายังไม่ปลดล็อค)")]
    public Button levelButton;

    [Tooltip("รูปแม่กุญแจล็อค (จะโชว์ถ้าด่านนี้ยังไม่ปลดล็อค - ไม่ใส่ก็ได้)")]
    public GameObject lockImage;

    [Tooltip("รูปภาพไฮไลท์ที่จะเปิดเมื่อกดครั้งแรก")]
    public GameObject highlightImage; 
    
    [Tooltip("ชื่อ Scene ด่านที่จะให้โหลด (ต้องสะกดให้เป๊ะนะ)")]
    public string sceneName; 
}

public class LevelSelectionManager : MonoBehaviour
{
    [Header("ตั้งค่าข้อมูลด่านทั้ง 4 ด่าน")]
    public LevelData[] levels;

    // ตัวแปรจำว่าตอนนี้เลือกด่านไหนอยู่ (-1 คือยังไม่ได้เลือก)
    private int currentlySelectedIndex = -1;

    private void Start()
    {
        // แนะนำให้โหลดข้อมูลเซฟก่อน เพื่อความชัวร์ว่าข้อมูลอัปเดตล่าสุด
        if (GameSaveManager.instance != null)
        {
            GameSaveManager.instance.LoadGame();
        }

        ResetAllHighlights();
        CheckLevelLocks(); // เช็คระบบล็อค/ปลดล็อคตอนเริ่มหน้าต่างนี้
    }

    /// <summary>
    /// ฟังก์ชันเช็คว่าด่านไหนถูกปลดล็อคบ้าง โดยอ่านจาก GameSaveManager
    /// </summary>
    private bool IsLevelUnlocked(int levelIndex)
    {
        // ด่านแรก (Index 0) ให้เล่นได้เสมอ
        if (levelIndex == 0) return true;

        if (GameSaveManager.instance != null)
        {
            // เช็คเงื่อนไขตาม Index ของด่าน 
            // 🚨 คุณสามารถเพิ่มตัวแปร isLevel3Unlocked, isLevel4Unlocked ใน GameSaveManager แล้วมาใส่ตรงนี้ได้
            if (levelIndex == 1) return GameSaveManager.instance.isLevel2Unlocked;
            if (levelIndex == 2) return GameSaveManager.instance.isLevel3Unlocked;
            if (levelIndex == 3) return GameSaveManager.instance.isLevel4Unlocked;
        }

        return false; // ถ้าไม่มีข้อมูล หรือไม่ใช่ด่านที่ปลดล็อคแล้ว ให้ล็อคไว้
    }

    private void CheckLevelLocks()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            // ดึงสถานะการปลดล็อคจากฟังก์ชันด้านบน
            bool isUnlocked = IsLevelUnlocked(i);

            // 1. เปิด/ปิด การคลิกปุ่ม
            if (levels[i].levelButton != null)
            {
                levels[i].levelButton.interactable = isUnlocked;
            }

            // 2. แสดง/ซ่อน รูปล็อคกุญแจ
            if (levels[i].lockImage != null)
            {
                // ถ้ายืนยันว่าไม่ได้ปลดล็อค (!isUnlocked) ให้เปิดรูปล็อค
                levels[i].lockImage.SetActive(!isUnlocked);
            }
        }
    }

    public void OnLevelButtonClicked(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length) return;

        // ดับเบิ้ลเช็ค ป้องกันคนแอบกดด่านที่ล็อคอยู่ โดยอิงจาก GameSaveManager
        if (!IsLevelUnlocked(levelIndex))
        {
            Debug.LogWarning("ด่านนี้ยังไม่ปลดล็อค เล่นไม่ได้นะ!");
            return;
        }

        // --- ระบบ Double Click to Confirm ---
        if (levelIndex == currentlySelectedIndex)
        {
            Debug.Log($"กำลังวาร์ปไปด่าน: {levels[levelIndex].sceneName}");
            SceneManager.LoadScene(levels[levelIndex].sceneName);
        }
        else
        {
            currentlySelectedIndex = levelIndex;
            ResetAllHighlights();
            if (levels[levelIndex].highlightImage != null)
            {
                levels[levelIndex].highlightImage.SetActive(true);
            }
        }
    }

    private void ResetAllHighlights()
    {
        foreach (var lvl in levels)
        {
            if (lvl.highlightImage != null)
            {
                lvl.highlightImage.SetActive(false);
            }
        }
    }

    // ==========================================
    // ฟังก์ชันพิเศษสำหรับเทสต์เกม
    // ==========================================

    [ContextMenu("Reset Save Data (ลบเซฟ)")]
    public void ResetSaveData()
    {
        if (GameSaveManager.instance != null)
        {
            // 🚨 สั่งรีเซ็ตค่าใน GameSaveManager (ต้องไปเพิ่มฟังก์ชัน ResetData() ในนั้น หรือแก้ค่าเองตรงนี้)
            GameSaveManager.instance.isLevel2Unlocked = false;
            // GameSaveManager.instance.isLevel3Unlocked = false;
            // GameSaveManager.instance.isLevel4Unlocked = false;
            
            GameSaveManager.instance.SaveGame();
        }
        
        CheckLevelLocks();
        Debug.Log("รีเซ็ตข้อมูลด่านกลับไปเริ่มใหม่หมดแล้ว!");
    }
}
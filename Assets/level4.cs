using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class level4 : MonoBehaviour
{public static level4 Instance; 
    public level4_ CurrentState;
    bool opend;
    [SerializeField] GameObject opendEnd;
    // Start is called before the first frame update
    private void Awake() {
        Instance = this;
    }
    void Start()
    {
        Time.timeScale = 1;
        if (TeamManager.Instance != null && TeamManager.Instance.selectedCharacterIDs.Count > 0)
        {
            for (int i = 0; i < TeamManager.Instance.selectedCharacterIDs.Count; i++)
            {
                int charID = TeamManager.Instance.selectedCharacterIDs[i];
                    playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[charID]);
            }
        }
        else 
        {
            Debug.LogWarning("ไม่พบข้อมูลทีม! กำลังเสกตัวละครเริ่มต้นให้แทน");
            playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[0]);
        }

}
private void Update() {

        // 🌟 ระบบสลับ เปิด/ปิด UI ด้วยปุ่ม Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            opend = !opend; // สลับค่า สลับจาก true เป็น false หรือ false เป็น true

            if (opend) 
            {
                // ถ้าเปิด UI
                if (opendEnd != null) opendEnd.SetActive(true); // เปิดหน้าต่าง UI
                End(); // ฟังก์ชันนี้มี Time.timeScale = 0 หยุดเวลาให้อยู่แล้ว
            }
            else 
            {
                // ถ้าปิด UI
                if (opendEnd != null) opendEnd.SetActive(false); // ปิดหน้าต่าง UI
                Time.timeScale = 1f; // ให้เกมกลับมาเดินปกติ
            }
        }
    switch (CurrentState)
    {
        
        case(level4_.Start):
        Starthandle();
        break;
        case(level4_.End):
        Endhandle();
        break;
            }
    
}

    private void Endhandle()
    {
        End();
    }

    private void Starthandle()
    {
        int currentDeadCount = 0;
        if (currentDeadCount >= playerSwich.Instance.countplayer && playerSwich.Instance.countplayer > 0)
        {
            CurrentState = level4_.End;
        
        }
    }
    public void End()
    {
        levelEnd.Instance.SortAndDisplayLeaderboard(1000);
        GameSaveManager.instance.money += 1000;
        GameSaveManager.instance.SaveGame();
    }
    }

public enum level4_
{
    Start,
    End
}


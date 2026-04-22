using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class level3State : MonoBehaviour
{
    bool monterallded;
    bool opend;
    public static level3State Instance;
    public GameObject[] monsters;
    public level3State_ds currentState3;
    [SerializeField] GameObject opendEnd;
    [SerializeField] checkbox[] checkbox;
    [SerializeField] GameObject Boss;
    [SerializeField] bool[] startdialog;
    [SerializeField] GameObject barrier;
    private void Awake() {
        Instance = this;
    }
    void Update()
    {
       if (!monterallded)
        {
            CheckAllMonstersDead();
        }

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
        switch (currentState3)
        {
            case level3State_ds.Start3:
                Start3Handle();
                break;
            case level3State_ds.Boss3:
                Boss3Handle();
                break;
            case level3State_ds.end3:
                End3Handle();
                break;
        }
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
    private void Start3Handle()
    {
        // เช็คว่าแตะ Checkbox[0] หรือยัง และ มอนสเตอร์ตายหมดไหม
        if (checkbox != null && checkbox.Length > 0 && checkbox[0].hit == true)
        {
            if (monterallded)
            {
                currentState3 = level3State_ds.Boss3;
                Debug.Log("เงื่อนไขครบ! เปลี่ยน State เป็น Boss3");
                
                // 🌟 สามารถสั่งให้ Boss เปิดการทำงาน (SetActive) หรือ ปิดบาเรีย ตรงนี้ได้
                // เช่น: if (barrier != null) barrier.SetActive(false);
            }
        }
    }

    private void Boss3Handle()
    {
        if (!startdialog[0])
        { startdialog[0] = true; 
        barrier.SetActive(false);
            UIopen.Instance.updateBossHealthBar(Boss.GetComponent<MonsterHealthBar>().healthAmount,Boss.GetComponent<MonsterStatus>().healthMonster,Boss.GetComponent<MonsterStatus>().monsterName,Boss.GetComponent<MonsterStatus>().monsterIcon);   
         UIopen.Instance.BossUI();
        }
        if (CheckBossDead())
        {
            currentState3 = level3State_ds.end3;
            Debug.Log("บอสตายแล้ว! เปลี่ยน State เป็น End3");
        }
    }

    private void End3Handle()
    {
       if(!startdialog[1]){
        startdialog[1] = true;
        End();
        GameSaveManager.instance.isLevel4Unlocked = true;
        GameSaveManager.instance.isKnightEvent1Done = true;
        GameSaveManager.instance.isKnightUnlocked = true;
        GameSaveManager.instance.money += 500;
        GameSaveManager.instance.SaveGame();}
    }

    // ============================================
    // 🔍 ฟังก์ชันเสริม: ตรวจสอบการตาย
    // ============================================

    void CheckAllMonstersDead()
    {

        bool allDead = true; 


        for (int i = 0; i < monsters.Length; i++)
        {
            if (monsters[i] != null && monsters[i].activeInHierarchy)
            {
                allDead = false; 
                break;           
            }
        }
        if (allDead)
        {
            monterallded = true;
}}

    private bool CheckBossDead()
    {

        if (Boss == null) return true; 


        if (Boss.TryGetComponent(out MonsterHealthBar health))
        {
            return health.healthAmount <= 0;
        }

        return false;
    }
    public void End()
    {
        if (levelEnd.Instance != null)
        {
            levelEnd.Instance.SortAndDisplayLeaderboard(500);
        }
        Time.timeScale = 0;
    }
}

public enum level3State_ds
{
    Start3,
    Boss3,
    end3
}

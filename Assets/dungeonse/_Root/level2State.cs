using System.Threading;
using System;
using System.Collections;
using System.Collections.Generic;
using ChristinaCreatesGames.UI;
using UnityEngine;

public class level2State : MonoBehaviour
{public static level2State Instance;
public bool monterallded = false;
public GameObject[] monsters;
    public level2State_ currentState;
    [SerializeField] GameObject opendEnd;
    [SerializeField] checkbox[] checkbox;
    [SerializeField] GameObject Boss;
    [SerializeField] bool[] startdialog;
    [SerializeField] GameObject barrier;
    [SerializeField] OpenCloseWindow openCloseWindow;
    [SerializeField] UIopen uIopen; 
    bool opend;
    private void Awake() {
        Instance = this;
    }
    void Start()
    {
        Time.timeScale = 1;
        StartCoroutine(startUI());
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
    void Update()
    {
        if (!monterallded)
        {
            CheckAllMonstersDead();
        }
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
        switch (currentState)
        {
            case level2State_.Start:
            StartHandle();
            break;
            case level2State_.Boss:
            BossHandle();
            break;
            case level2State_.end:
            endHandle();
            break;
        }
    }

    private void endHandle()
    {if(!startdialog[1]){
        startdialog[1] = true;
        End();
        GameSaveManager.instance.isLevel3Unlocked = true;
        GameSaveManager.instance.money += 500;
        GameSaveManager.instance.SaveGame();}
    }

    private void BossHandle()
    {
       
        if (!startdialog[0])
        { uIopen.BossUI();
            startdialog[0] = true;
         UIopen.Instance.updateBossHealthBar(Boss.GetComponent<MonsterHealthBar>().healthAmount,Boss.GetComponent<MonsterStatus>().healthMonster,Boss.GetComponent<MonsterStatus>().monsterName,Boss.GetComponent<MonsterStatus>().monsterIcon);   
         UIopen.Instance.BossUI();
        }

        if (!Boss)
        {

            GameSaveManager.instance.isBishopEvent2Done = true;
            this.currentState = level2State_.end;
        }
    }

    private void StartHandle()
    {
       if (monterallded && barrier != null && barrier.activeInHierarchy)
        {
            barrier.SetActive(false); 
        }
        else
        {
            this.currentState = level2State_.Boss;
        }
    }
    public void End()
    {
        if (levelEnd.Instance != null)
        {
            levelEnd.Instance.SortAndDisplayLeaderboard(500);
        }
        Time.timeScale = 0;
    }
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
}}IEnumerator startUI()
    {
        openCloseWindow.ToggleOpenClose();
        yield return new WaitForSeconds(2);
        openCloseWindow.ToggleOpenClose();
    }}
public enum level2State_
{
    Start,
    Boss,
    end
}
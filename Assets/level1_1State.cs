using System;
using System.Collections;
using System.Collections.Generic;

using cherrydev;

using UnityEngine;
using UnityEngine.Playables;

public class level1_1State : MonoBehaviour
{
    public static level1_1State Instance;
    bool opendEnd;

    [SerializeField] playerSwich playerSwich_;
    [SerializeField] HealthPotionManager healthPotionManager_;
    [SerializeField] GameSaveManager GameSaveManager_;
    [SerializeField] UIopen fightStarting;
    [Header("chekBox")]
    [SerializeField] public Transform checkboxParent;
    [SerializeField] List<checkbox> checkbox;
    [Header("dialog on state")]
    [SerializeField] private DialogBehaviour dialogBehaviour;
    [SerializeField] private List<DialogNodeGraph> dialogNodeGraph;
    [SerializeField] private List<bool> StartedDialog;

    [Header("State")]
    [SerializeField] GameObject[] wolfPack;
    [SerializeField] GameObject Wolf;
    MonsterHealthBar WolfStatus;
    [SerializeField] GameObject fakeTarget;
    [SerializeField] GameObject swichbar;
    [SerializeField] GameObject swichPoint;
    [SerializeField] SkillDatabaseSO skil;
    [SerializeField] SkillDatabaseSO ultimate;
    [SerializeField] SkillDatabaseSO none;
    public level1_1State_ currentState;
    [SerializeField] Animator KingAnimator;
    [SerializeField] private int potion;
    [SerializeField] private bool Bn1;
    [SerializeField] private bool Bn2;
    [SerializeField] private int my;

    [Header("Timeline")]
    [SerializeField] PlayableDirector Timeline;
    [SerializeField] PlayableDirector Timeline2;
    [Header("spawner")]
    [SerializeField] Transform allPlayer;

    [Header("barrier")]
    [SerializeField] GameObject barrier1;
    [SerializeField] GameObject barrier2;
    [Header("Health Manager")]
    [SerializeField] GameObject opended;
    [SerializeField] GameObject[] UIthatnotshow = new GameObject[6];
    [SerializeField] PlayerMovement KingplayerMovement;
    [SerializeField] playerAttack kingattack;
    [SerializeField] Rigidbody2D kingrb;
    [SerializeField] HealthManager kinghealthManager;
    private void Awake()
    {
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
                

                if (i == 0)
                {
                    playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[charID]);
                    Transform newlySpawnedKing = playerspwner.Instance.spwanpoint.GetChild(playerspwner.Instance.spwanpoint.childCount - 1);
                    if (newlySpawnedKing.TryGetComponent<playerAttack>(out playerAttack pAttack))
                    {
                        KingAnimator = pAttack.attkanimator;
                    }
                    KingplayerMovement = newlySpawnedKing.GetComponent<PlayerMovement>();
                    kingattack = newlySpawnedKing.GetComponent<playerAttack>();
                    kingrb = newlySpawnedKing.GetComponent<Rigidbody2D>();
                    kinghealthManager = newlySpawnedKing.GetComponent<HealthManager>();
                }
                else
                {

                    float offsetX = 52f + i; 
                    playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[charID], new Vector2(offsetX, -0.9899999f), i + 1,i + 1, playerspwner.Instance.spwanpoint);
                    Transform newlySpawnedPlayer = playerspwner.Instance.spwanpoint.GetChild(playerspwner.Instance.spwanpoint.childCount - 1);
                    
                    if (newlySpawnedPlayer.TryGetComponent<PlayerMovement>(out PlayerMovement playermov))
                    {
                        playermov.enabled = false;
                    }

                    if (newlySpawnedPlayer.TryGetComponent<playerAutoplay>(out playerAutoplay playerauto))
                    {
                        playerauto.enabled = false;
                    }
                }
            }
        }
        else 
        {
            Debug.LogWarning("ไม่พบข้อมูลทีม! กำลังเสกตัวละครเริ่มต้นให้แทน");
            playerspwner.Instance.SpawnCharacter(playerspwner.Instance.allplayerspawner[0]);
        }
        
        playerSwich_ = playerSwich.Instance;
        healthPotionManager_ = HealthPotionManager.Instance;
        GameSaveManager_ = GameSaveManager.instance;

        if (GameSaveManager_ != null)
        {
            potion = GameSaveManager_.currentHealthPotion;
            Bn1 = GameSaveManager_.isBishopUnlocked;
            Bn2 = GameSaveManager_.isKnightUnlocked;
            my = GameSaveManager_.money;
        }

        if (HealthPotionManager.Instance != null)
        {
            HealthPotionManager.Instance.healthPotion = potion;
        }

        if (dialogBehaviour != null)
        {
            dialogBehaviour.BindExternalFunction("pause", pause);
            dialogBehaviour.BindExternalFunction("add_Allies", add_allies);
            dialogBehaviour.BindExternalFunction("End", End);
            dialogBehaviour.BindExternalFunction("unlockPlayer", unlockPlayer);
            dialogBehaviour.BindExternalFunction("lockPlayer", lockPlayer);
        }


        if (dialogBehaviour != null && dialogNodeGraph != null && dialogNodeGraph.Count > 0)
        {
            dialogBehaviour.StartDialog(dialogNodeGraph[0]);
        }
        
        if (StartedDialog != null && StartedDialog.Count > 0) StartedDialog[0] = true;

        if (Wolf != null)
        {
            WolfStatus = Wolf.GetComponent<MonsterHealthBar>();
            if (WolfStatus != null && dialogBehaviour != null)
            {
                dialogBehaviour.SetVariableValue("WolfHealth", WolfStatus.maxHealth);
            }
        }

        if (checkboxParent != null)
        {
            if (checkbox == null) checkbox = new List<checkbox>();
            foreach (Transform child in checkboxParent)
            {
                checkbox cb = child.GetComponent<checkbox>();
                if (cb != null) checkbox.Add(cb);
            }
        }

        if (dialogBehaviour != null)
        {
            dialogBehaviour.SetVariableValue("walked", false);
            dialogBehaviour.SetVariableValue("jump", false);
            dialogBehaviour.SetVariableValue("equip", false);
            dialogBehaviour.SetVariableValue("Useultimate", false);
            dialogBehaviour.SetVariableValue("SwitchPlayer", false);
            dialogBehaviour.SetVariableValue("GetAttackFirst", false);
            dialogBehaviour.SetVariableValue("platform", false);
            dialogBehaviour.SetVariableValue("GetAttackByWolf1", false);
        }
    }

    void Update()
    {


        // 🌟 ระบบสลับ เปิด/ปิด UI ด้วยปุ่ม Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            opendEnd = !opendEnd; // สลับค่า สลับจาก true เป็น false หรือ false เป็น true

            if (opendEnd) 
            {
                // ถ้าเปิด UI
                if (opended != null) opended.SetActive(true); // เปิดหน้าต่าง UI
                End(); // ฟังก์ชันนี้มี Time.timeScale = 0 หยุดเวลาให้อยู่แล้ว
            }
            else 
            {
                // ถ้าปิด UI
                if (opended != null) opended.SetActive(false); // ปิดหน้าต่าง UI
                Time.timeScale = 1f; // ให้เกมกลับมาเดินปกติ
            }
        }
        if (WolfStatus != null && dialogBehaviour != null)
        {
            dialogBehaviour.SetVariableValue("WolfHealth", WolfStatus.healthAmount);
        }
        
        switch (currentState)
        {
            case level1_1State_.howToWalk: 
            HandleHowToWalk(); break;
            case level1_1State_.getAttackByWolf1: HandleGetAttackByWolf1(); break;
            case level1_1State_.howToUseSkill: HandleHowToUseSkill(); break;
            case level1_1State_.howToUseUltimate: HandleHowToUseUltimate(); break;
            case level1_1State_.howtoSwapCharecter: HandleHowToSwapCharecter(); break;
            case level1_1State_.getAttackByWolf2_1: HandleGetAttackByWolf2_1(); break;
            case level1_1State_.getAttackByWolf2_2: HandleGetAttackByWolf2_2(); break;
            case level1_1State_.End: HandleEnd(); break;
        }
    }
    
    private void HandleGetAttackByWolf2_1()
    {
        kinghealthManager.immune = true;
        if (checkbox != null && checkbox.Count > 5 && StartedDialog != null && StartedDialog.Count > 5)
        {
            if (checkbox[5] != null && checkbox[5].hit && !StartedDialog[5])
            {
                StartedDialog[5] = true;
                
                if (wolfPack != null && wolfPack.Length > 4 && wolfPack[4] != null)
                {
                    MonsterStatus monsterStatus = wolfPack[4].GetComponent<MonsterStatus>();
                    MonsterHealthBar wolfpackhealth = wolfPack[4].GetComponent<MonsterHealthBar>();

                    if (fightStarting != null && monsterStatus != null && wolfpackhealth != null)
                    {
                        fightStarting.updateBossHealthBar(wolfpackhealth.healthAmount, wolfpackhealth.maxHealth, monsterStatus.monsterSO.monsterName, monsterStatus.monsterIcon);
                        fightStarting.BossUI();
                    }
                }

                if (barrier2 != null) barrier2.SetActive(true);
                currentState = level1_1State_.howToUseUltimate;
            }
        }
    }

    private void HandleEnd()
    {   if(!StartedDialog[6]){
        UIopen.Instance.closrIngameUI(); 
        if (healthPotionManager_ != null) potion = healthPotionManager_.healthPotion;
        
        if (GameSaveManager_ != null)
        {
            GameSaveManager_.isLevel2Unlocked = true;
            GameSaveManager_.currentHealthPotion = potion;
            GameSaveManager_.money =+500;
            GameSaveManager_.isBishopUnlocked = Bn1;
            GameSaveManager_.isKnightUnlocked = Bn2;
            GameSaveManager_.isBishopEvent1Done = true;
            GameSaveManager_.SaveGame();
        StartedDialog[6] = true;
        }}
    }

    private void HandleGetAttackByWolf2_2()
    {
                                kingattack.enabled =true;
                KingplayerMovement.enabled = true;
        if (StartedDialog != null && StartedDialog.Count > 5 && StartedDialog[5])
        {
            StartedDialog[5] = false;
            Time.timeScale = 0;
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            resume();
            if (wolfPack != null && wolfPack.Length > 4 && wolfPack[4] != null)
            {
                MonsterHealthBar hpBar = wolfPack[4].GetComponent<MonsterHealthBar>();
                if (hpBar != null) hpBar.healthAmount = -1f;
            }
            
            currentState = level1_1State_.End;
        }
    }

    private void HandleHowToSwapCharecter()
    {
        
        if (checkbox != null && checkbox.Count > 4 && dialogBehaviour != null)
        {
            if (checkbox[4] != null && checkbox[4].hit == true)
            {
                dialogBehaviour.SetVariableValue("SwitchPlayer", true);
            }

            if (StartedDialog != null && StartedDialog.Count > 4)
            {
                if (dialogBehaviour.GetVariableValue<bool>("SwitchPlayer") && !StartedDialog[4])
                {
                    if (dialogNodeGraph != null && dialogNodeGraph.Count > 3)
                    {
                        kingattack.enabled = false;
                        KingplayerMovement.enabled = false;
                        dialogBehaviour.StartDialog(dialogNodeGraph[3]);
                    }
                    StartedDialog[4] = true;
                    currentState = level1_1State_.getAttackByWolf2_1;
                }
            }
        }
    }

    private void HandleHowToUseUltimate()
    {
        if (wolfPack != null && wolfPack.Length > 4 && wolfPack[4] != null)
        {
            MonsterHealthBar wolfpackhealth = wolfPack[4].GetComponent<MonsterHealthBar>();
            MonsterStatus status = wolfPack[4].GetComponent<MonsterStatus>();

            if (wolfpackhealth != null && wolfpackhealth.healthAmount <= wolfpackhealth.maxHealth * 0.15)
            {
                if(playerSwich_.playerSwicth()) playerSwich_.SwitchLeader(0);
                if (status != null) status.immune = true;
                
                if (playerSwich_ != null && playerSwich_.playerAttack != null)
                {
                    playerSwich_.playerAttack.Ultimate = ultimate;
                    kingattack.setnewSkill();
                }
                
                if (Timeline2 != null) Timeline2.Play();
                currentState = level1_1State_.getAttackByWolf2_2;
                kingattack.enabled =false;
                KingplayerMovement.enabled = false;
            }
        }
    }

    private void HandleHowToUseSkill()
    {
 
    }

    private void HandleGetAttackByWolf1()
    {


        if (barrier1 != null) barrier1.SetActive(true);

        if (dialogBehaviour != null && StartedDialog != null && StartedDialog.Count > 3)
        {
            if (dialogBehaviour.GetVariableValue<bool>("GetAttackByWolf1") && !StartedDialog[3])
            {
                StartedDialog[3] = true;
                if (Timeline != null) Timeline.Play();
                        if (playerSwich_ != null && playerSwich_.playerAttack != null)
        {
            playerSwich_.playerAttack.Skill = skil;
            playerSwich_.playerAttack.Ultimate = none;
            kingattack.setnewSkill();
        }
                Time.timeScale = 0;
            }
        }

        if (WolfStatus != null && WolfStatus.healthAmount <= (WolfStatus.maxHealth * 0.8))
        {
            MonsterStatus status = WolfStatus.GetComponent<MonsterStatus>();
            if (status != null) status.immune = true;

            if (Wolf != null)
            {
                MonsterTargetFinder finder = Wolf.GetComponent<MonsterTargetFinder>();
                if (finder != null) finder.fakeTarget = fakeTarget;

                EnemyFollowPlayer follow = Wolf.GetComponent<EnemyFollowPlayer>();
                if (follow != null) follow.speed = follow.speed + 10;
            }

            currentState = level1_1State_.howtoSwapCharecter;
            if (barrier1 != null) barrier1.SetActive(false);
        }
    }

    private void HandleHowToWalk()
    {



        if (UIthatnotshow != null)
        {
            for (int i = 0; i < UIthatnotshow.Length; i++)
            {
                if (UIthatnotshow[i] != null)
                {
                    UIthatnotshow[i].SetActive(false);
                }
            }
        }

        if (playerSwich_ != null && playerSwich_.playerAttack != null)
        {
            playerSwich_.playerAttack.Skill = none;
            playerSwich_.playerAttack.Ultimate = none;
            kingattack.setnewSkill();
        }

        if (checkbox != null && checkbox.Count > 3 && StartedDialog != null && StartedDialog.Count > 2 && dialogBehaviour != null)
        {
            if (checkbox[0] != null && checkbox[0].hit == true && !StartedDialog[1])
            {
                StartedDialog[1] = true;
                dialogBehaviour.SetVariableValue("walked", checkbox[0].hit);
                if (dialogNodeGraph != null && dialogNodeGraph.Count > 1)
                {
                    dialogBehaviour.StartDialog(dialogNodeGraph[1]);
                }
            }

            if (checkbox[1] != null && checkbox[1].hit == true)
            {
                dialogBehaviour.SetVariableValue("jump", checkbox[1].hit);
                if (dialogBehaviour.GetVariableValue<bool>("jump") && !StartedDialog[2])
                {
                    StartedDialog[2] = true;
                    if (dialogNodeGraph != null && dialogNodeGraph.Count > 2)
                    {
                        dialogBehaviour.StartDialog(dialogNodeGraph[2]);
                    }
                }
            }

            if (checkbox[2] != null && checkbox[2].hit == true)
            {
                dialogBehaviour.SetVariableValue("platform", true);
            }

            if (checkbox[3] != null && checkbox[3].hit == true)
            {
                dialogBehaviour.SetVariableValue("GetAttackByWolf1", true);
            }

            if (dialogBehaviour.GetVariableValue<bool>("walked") && dialogBehaviour.GetVariableValue<bool>("jump") && dialogBehaviour.GetVariableValue<bool>("GetAttackByWolf1"))
            {
                currentState = level1_1State_.getAttackByWolf1;
            }
        }
    }

    public void setlevel1_1State(level1_1State_ state)
    {
        currentState = state;
    }

    public void add_allies()
    {
        if (UIthatnotshow != null)
        {
            for (int i = 0; i < UIthatnotshow.Length; i++)
            {
                if (UIthatnotshow[i] != null) UIthatnotshow[i].SetActive(true);
            }
        }

        if (allPlayer != null)
        {
            foreach (Transform child in allPlayer)
            {
                if (child.TryGetComponent(out PlayerMovement movement))
                {
                    movement.enabled = true;
                }

                if (child.TryGetComponent(out playerAutoplay autoplay))
                {
                    autoplay.enabled = true;
                }
            }
        }
    }

    public void pause()
    {
        if (Timeline2 != null) Timeline2.Pause();
    }

    public void resume()
    {
        if (Timeline2 != null) Timeline2.Resume();
    }

    public void End()
    {
        if (levelEnd.Instance != null)
        {
            levelEnd.Instance.SortAndDisplayLeaderboard(500);
        }
        Time.timeScale = 0;
    }
    public void unlockPlayer()
    {
                kingattack.enabled = true;
        KingplayerMovement.enabled = true;
    }
    public void lockPlayer()
    {
        kingrb.velocity =new Vector2(0,0) ;
        kingattack.enabled = false;
        KingplayerMovement.enabled = false;
    }
}

public enum level1_1State_
{
    howToWalk,
    getAttackByWolf1,
    howToUseSkill,
    howToUseUltimate,
    howtoSwapCharecter,
    getAttackByWolf2_1,
    getAttackByWolf2_2,
    End
}
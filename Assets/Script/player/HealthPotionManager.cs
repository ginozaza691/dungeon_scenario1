using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System.Linq;
using System;

public class HealthPotionManager : MonoBehaviour
{
    [Header("player")]
    [SerializeField]GameObject allPlayer;
    [SerializeField]GameObject[] allPlayer_ = new GameObject[4];
    public float[] maxHealth = new float[4];
    public float[] healthAmount = new float[4];
    public RectTransform[] health = new RectTransform[4];
    public RectTransform[] border = new RectTransform[4];
    public Image[] healthBar = new Image[4];
    public Image[] subhealth = new Image[4];
    [Header("Enemy")]
    [SerializeField]GameObject allEnemy;
    [SerializeField]List<GameObject> allEnemy_ = new List<GameObject>();
    public float[] EnemyMaxHealth = new float[4];
    public float[] EnemyHealthAmount = new float[4];
    public RectTransform[] EnemyHealth = new RectTransform[4];
    public RectTransform[] EnemyBorder = new RectTransform[4];
    public Image[] EnemyHealthBar = new Image[4];
    public Image[] EnemySubhealth = new Image[4];
    [SerializeField] float lerpSpeed;
    public static HealthPotionManager Instance;
    

    [Header("HealthManager")]
    public int healthPotion;
    public TMP_Text tMP_Text;

    [Header("Portrait (potail)")]
    [Tooltip("Playerpotail / Enemypotail — ถ้าไม่ใส่จะค้นหาในฉากอัตโนมัติ")]
    [SerializeField] Transform playerPotailParent;
    [SerializeField] Transform enemyPotailParent;

    // ─── Caches เพื่อลด GetComponent / SetActive / GetChild ซ้ำทุก frame ───
    private const int MAX_SLOTS = 4;

    private GameObject[] _playerGO = new GameObject[MAX_SLOTS];
    private HealthManager[] _playerHM = new HealthManager[MAX_SLOTS];
    private PlayerStatus_chess[] _playerPC = new PlayerStatus_chess[MAX_SLOTS];
    private PlayerStatus[] _playerPS = new PlayerStatus[MAX_SLOTS];
    private Image[] _playerPotailImg = new Image[MAX_SLOTS];
    private Transform[] _playerPotailSlot = new Transform[MAX_SLOTS];
    private bool[] _playerBarVisible = new bool[MAX_SLOTS];

    private GameObject[] _enemyGO = new GameObject[MAX_SLOTS];
    private MonsterHealthBar[] _enemyMHB = new MonsterHealthBar[MAX_SLOTS];
    private MonsterStatus[] _enemyMS = new MonsterStatus[MAX_SLOTS];
    private Image[] _enemyPotailImg = new Image[MAX_SLOTS];
    private Transform[] _enemyPotailSlot = new Transform[MAX_SLOTS];
    private bool[] _enemyBarVisible = new bool[MAX_SLOTS];

    private void Awake() {
        Instance = this;
    }
    private void Start() {
        // Guard: ในฉาก chess ไม่มี GameSaveManager — กัน NullRef ทำ Update ค้าง
        if (GameSaveManager.instance != null)
            healthPotion = GameSaveManager.instance.currentHealthPotion;
        if (tMP_Text != null)
            tMP_Text.text = healthPotion.ToString();

        // หา potail parent อัตโนมัติถ้ายังไม่ได้ assign
        if (playerPotailParent == null)
        {
            GameObject go = GameObject.Find("Playerpotail");
            if (go != null) playerPotailParent = go.transform;
        }
        if (enemyPotailParent == null)
        {
            GameObject go = GameObject.Find("Enemypotail");
            if (go != null) enemyPotailParent = go.transform;
        }

        // cache potail slots + images (ทำครั้งเดียวใน Start)
        CachePotailSlots(playerPotailParent, _playerPotailSlot, _playerPotailImg);
        CachePotailSlots(enemyPotailParent, _enemyPotailSlot, _enemyPotailImg);

        // ตั้ง visibility cache จากสถานะจริงในฉาก
        for (int i = 0; i < MAX_SLOTS; i++)
        {
            _playerBarVisible[i] = border[i] == null || border[i].gameObject.activeSelf;
            _enemyBarVisible[i] = EnemyBorder[i] == null || EnemyBorder[i].gameObject.activeSelf;
        }
    }

    private void CachePotailSlots(Transform parent, Transform[] slots, Image[] imgs)
    {
        if (parent == null) return;
        for (int i = 0; i < MAX_SLOTS && i < parent.childCount; i++)
        {
            Transform bg = parent.GetChild(i);
            slots[i] = bg;
            if (bg != null && bg.childCount > 0)
                imgs[i] = bg.GetChild(0).GetComponent<Image>();
        }
    }

    public void UpdateCharacterLists()
    {
        if (allPlayer != null)
        {
            int childCount = allPlayer.transform.childCount;

            for (int i = 0; i < MAX_SLOTS; i++)
            {
                GameObject childObj = i < childCount ? allPlayer.transform.GetChild(i).gameObject : null;

                // cache + sync เฉพาะเมื่อ piece เปลี่ยน (ใหม่ / ถูกลบ / สลับตำแหน่ง)
                if (_playerGO[i] != childObj)
                {
                    _playerGO[i] = childObj;
                    allPlayer_[i] = childObj;
                    _playerHM[i] = null;
                    _playerPC[i] = null;
                    _playerPS[i] = null;

                    if (childObj != null)
                    {
                        _playerHM[i] = childObj.GetComponent<HealthManager>();
                        _playerPC[i] = childObj.GetComponent<PlayerStatus_chess>();
                        _playerPS[i] = childObj.GetComponent<PlayerStatus>();
                        SyncPlayerHealth(i);
                    }
                }

                // เปิด/ปิด slot เฉพาะเมื่อสถานะเปลี่ยน (กัน SetActive ซ้ำทุก frame)
                bool visible = childObj != null;
                if (_playerBarVisible[i] != visible)
                {
                    _playerBarVisible[i] = visible;
                    if (border[i] != null) border[i].gameObject.SetActive(visible);
                    if (_playerPotailSlot[i] != null) _playerPotailSlot[i].gameObject.SetActive(visible);
                }
            }
        }

        if (allEnemy != null)
        {
            int childCount = allEnemy.transform.childCount;
            int limit = Mathf.Min(childCount, MAX_SLOTS);

            // Trim list
            while (allEnemy_.Count > limit)
                allEnemy_.RemoveAt(allEnemy_.Count - 1);

            for (int i = 0; i < MAX_SLOTS; i++)
            {
                GameObject childObj = i < limit ? allEnemy.transform.GetChild(i).gameObject : null;

                if (i < limit)
                {
                    if (i >= allEnemy_.Count) allEnemy_.Add(childObj);
                    else if (allEnemy_[i] != childObj) allEnemy_[i] = childObj;
                }

                if (_enemyGO[i] != childObj)
                {
                    _enemyGO[i] = childObj;
                    _enemyMHB[i] = null;
                    _enemyMS[i] = null;

                    if (childObj != null)
                    {
                        _enemyMHB[i] = childObj.GetComponent<MonsterHealthBar>();
                        _enemyMS[i] = childObj.GetComponent<MonsterStatus>();
                        SyncEnemyHealth(i);
                    }
                }

                bool visible = childObj != null;
                if (_enemyBarVisible[i] != visible)
                {
                    _enemyBarVisible[i] = visible;
                    if (EnemyBorder[i] != null) EnemyBorder[i].gameObject.SetActive(visible);
                    if (_enemyPotailSlot[i] != null) _enemyPotailSlot[i].gameObject.SetActive(visible);
                }
            }
        }
    }

    private void SyncPlayerHealth(int i)
    {
        // ตั้งรูป potail จาก CharacterSO — chess mode ใช้ PlayerStatus_chess, mode ปกติใช้ PlayerStatus
        if (_playerPC[i] != null)
            SetPotailIcon(_playerPotailSlot[i], _playerPotailImg[i], _playerPC[i].Icon);
        else if (_playerPS[i] != null)
            SetPotailIcon(_playerPotailSlot[i], _playerPotailImg[i], _playerPS[i].chaIcon);

        if (_playerHM[i] != null)
        {
            maxHealth[i] = _playerHM[i].maxHealth;
            healthAmount[i] = _playerHM[i].healthAmount;
            if (maxHealth[i] > 0 && healthBar[i] != null)
            {
                healthBar[i].fillAmount = healthAmount[i] / maxHealth[i];
                if (subhealth[i] != null) subhealth[i].fillAmount = healthBar[i].fillAmount;
            }
        }
    }

    /// <summary>
    /// ตั้ง sprite ของ potail — ใช้ cache slot/image (ถ้า image ยังไม่เคย cache จะหาให้หนึ่งครั้ง)
    /// </summary>
    private void SetPotailIcon(Transform slot, Image img, Sprite icon)
    {
        if (slot == null || icon == null) return;
        if (img == null)
        {
            if (slot.childCount == 0) return;
            img = slot.GetChild(0).GetComponent<Image>();
        }
        if (img != null)
            img.sprite = icon;
    }

    private void SyncEnemyHealth(int i)
    {
        // ตั้งรูป potail ของศัตรูจาก MonsterSO
        if (_enemyMS[i] != null)
            SetPotailIcon(_enemyPotailSlot[i], _enemyPotailImg[i], _enemyMS[i].monsterIcon);

        if (_enemyMHB[i] != null)
        {
            EnemyMaxHealth[i] = _enemyMHB[i].maxHealth;
            EnemyHealthAmount[i] = _enemyMHB[i].healthAmount;
            if (EnemyMaxHealth[i] > 0 && EnemyHealthBar[i] != null)
            {
                EnemyHealthBar[i].fillAmount = EnemyHealthAmount[i] / EnemyMaxHealth[i];
                if (EnemySubhealth[i] != null) EnemySubhealth[i].fillAmount = EnemyHealthBar[i].fillAmount;
            }
        }
    }
    void Update()
    {
        UpdateCharacterLists();

        // อัปเดตหลอดเลือดทุก frame จาก HP จริงของ piece (จำเป็นใน chess mode ที่ดาเมจผ่าน AttackPiece)
        SyncHealthBars();
        
        if (Input.GetKeyDown(KeyCode.I))
        {
            useHealthPotion();
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            float damageAmount = 10f;
            for (int i = 0; i < allPlayer_.Length; i++)
            {
                if (allPlayer_[i] != null && allPlayer_[i].TryGetComponent(out HealthManager hm))
                {
                    hm.takingDamage(damageAmount);
                    healthAmount[i] -= damageAmount;
                    healthAmount[i] = Mathf.Clamp(healthAmount[i], 0, maxHealth[i]);
                    if (maxHealth[i] > 0 && healthBar[i] != null) 
                    {
                        healthBar[i].fillAmount = healthAmount[i] / maxHealth[i];
                    }
                }
            }
            for (int i = 0; i < allEnemy_.Count; i++)
            {
                if (allEnemy_[i] != null && allEnemy_[i].TryGetComponent(out MonsterHealthBar mhb))
                {
                    mhb.takingDamage(damageAmount);
                    EnemyTakeDamage(damageAmount, i);
                }
            }
        }
        for (int i = 0; i < subhealth.Length; i++)
        {
            if (subhealth[i] != null && healthBar[i] != null)
            {
                lerp(i);
            }
        }
        for (int i = 0; i < EnemySubhealth.Length; i++)
        {
            if (EnemySubhealth[i] != null && EnemyHealthBar[i] != null)
            {
                EnemyLerp(i);
            }
        }
    }
    /// <summary>
    /// อัปเดตหลอดเลือดทุก frame จาก HP จริงของ piece
    /// - ผู้เล่น: HealthManager (mode ปกติ) หรือ PlayerStatus_chess (chess mode)
    /// - ศัตรู : MonsterHealthBar
    /// subhealth จะค่อย ๆ lerp ตาม (delayed bar) ผ่านฟังก์ชัน lerp / EnemyLerp ตามปกติ
    /// </summary>
    private void SyncHealthBars()
    {
        for (int i = 0; i < MAX_SLOTS; i++)
        {
            if (_playerHM[i] != null)
            {
                maxHealth[i] = _playerHM[i].maxHealth;
                healthAmount[i] = _playerHM[i].healthAmount;
            }
            else if (_playerPC[i] != null)
            {
                maxHealth[i] = _playerPC[i].MaxHp;
                healthAmount[i] = _playerPC[i].CurrentHp;
            }
            else continue;

            if (maxHealth[i] > 0 && healthBar[i] != null)
                healthBar[i].fillAmount = Mathf.Clamp01(healthAmount[i] / maxHealth[i]);
        }

        for (int i = 0; i < MAX_SLOTS; i++)
        {
            if (_enemyMHB[i] == null) continue;

            EnemyMaxHealth[i] = _enemyMHB[i].maxHealth;
            EnemyHealthAmount[i] = _enemyMHB[i].healthAmount;

            if (EnemyMaxHealth[i] > 0 && EnemyHealthBar[i] != null)
                EnemyHealthBar[i].fillAmount = Mathf.Clamp01(EnemyHealthAmount[i] / EnemyMaxHealth[i]);
        }
    }

    public bool canUseHealthPotion()
    {
        bool anyPlayerHealthNotFull = false;
        if(healthPotion <= 0) return false;
        for(int index = 0; index < allPlayer_.Length;index++){
        if (healthAmount[index] <= maxHealth[index]) anyPlayerHealthNotFull = true;}
        return anyPlayerHealthNotFull;

    }
    public void heal(float healingAmount)
    {for (int i = 0;i < allPlayer_.Length;i++){
        Transform player = allPlayer_[i].transform;
        
        if (player.TryGetComponent(out HealthManager status))
        {
            if (status.death) return;
            healthAmount[i] += healingAmount;
            healthAmount[i] = Mathf.Clamp(healthAmount[i], 0, maxHealth[i]);
            if (maxHealth[i] > 0) 
            {
                healthBar[i].fillAmount = healthAmount[i] / maxHealth[i];
                subhealth[i].fillAmount = healthBar[i].fillAmount;
            }
            status.healthAmount = healthAmount[i];
        }}
    }
    public void maxHealthUpdate()
{
    for (int i = 0; i < allPlayer_.Length; i++)
    {
        if (i >= maxHealth.Length) break;

        Transform player =allPlayer_[i].transform;
        if (player.gameObject.TryGetComponent(out HealthManager Status))
        {
            this.maxHealth[i] = Status.maxHealth;
            this.healthAmount[i] = Status.maxHealth;
            
            if (healthBar[i] != null) healthBar[i].fillAmount = 1f;
            if (subhealth[i] != null) subhealth[i].fillAmount = 1f;
        }

        if (border[i] != null)
        {
            border[i].sizeDelta = new Vector2(maxHealth[i], border[i].rect.height);
        }
    }
}
    public void useHealthPotion()
    {
        if (canUseHealthPotion())
        {
for(int index = 0;index < allPlayer_.Length;index++){
            float healValue = maxHealth[index] * 0.25f;
            heal(healValue);}

            healthPotion--;
            tMP_Text.text = healthPotion.ToString();

            GameSaveManager.instance.currentHealthPotion = healthPotion;
            GameSaveManager.instance.SaveGame();
        }
    }
    public void buyHealthPotion(int quantity)
    {
        Debug.Log("buyiff");
        int costPerPotion = 50;
        int totalCost = costPerPotion * quantity;


        if (money.Instance.lm(totalCost)) 
        {
            healthPotion += quantity;
            tMP_Text.text = healthPotion.ToString();
            
            GameSaveManager.instance.currentHealthPotion = healthPotion;
            GameSaveManager.instance.SaveGame();
        }
    }
    public void lerp(int i)
    {
        if (subhealth[i].fillAmount > healthBar[i].fillAmount)
        {
            subhealth[i].fillAmount = Mathf.Lerp(subhealth[i].fillAmount, healthBar[i].fillAmount, Time.deltaTime * lerpSpeed);
        }
    }

    // ─── Enemy UI Functions ────────────────────────────────────────────────────

    /// <summary>
    /// ตั้งค่า max HP และรีเซ็ต health bar ของ enemy slot ที่ระบุ
    /// </summary>
    public void EnemyMaxHealthUpdate(float maxHp)
    {for (int i = 0;i < allEnemy_.Count;i++)
        {if (i < 0 || i >= EnemyMaxHealth.Length) return;

        EnemyMaxHealth[i] = maxHp;
        EnemyHealthAmount[i] = maxHp;

        if (EnemyHealthBar[i] != null)    EnemyHealthBar[i].fillAmount = 1f;
        if (EnemySubhealth[i] != null)    EnemySubhealth[i].fillAmount = 1f;

        if (EnemyBorder[i] != null)
            EnemyBorder[i].sizeDelta = new Vector2(EnemyMaxHealth[i], EnemyBorder[i].rect.height);}
    }

    /// <summary>
    /// ลด HP ของ enemy slot ที่ระบุแล้วอัปเดต health bar ทันที (sub-health จะ lerp)
    /// </summary>
    public void EnemyTakeDamage(float damage, int i)
    {
        if (i < 0 || i >= EnemyHealthAmount.Length) return;
        if (EnemyMaxHealth[i] <= 0) return;

        EnemyHealthAmount[i] -= damage;
        EnemyHealthAmount[i] = Mathf.Clamp(EnemyHealthAmount[i], 0, EnemyMaxHealth[i]);

        if (EnemyHealthBar[i] != null)
            EnemyHealthBar[i].fillAmount = EnemyHealthAmount[i] / EnemyMaxHealth[i];
    }

    /// <summary>
    /// ดึง HP ปัจจุบันจาก MonsterHealthBar แล้วอัปเดต health bar ทันที
    /// ใช้เมื่อต้องการ sync UI กับสถานะจริงของ enemy
    /// </summary>
    public void EnemyHealthBarUpdate(float currentHp, float maxHp, int i)
    {
        if (i < 0 || i >= EnemyMaxHealth.Length) return;

        EnemyMaxHealth[i]    = maxHp;
        EnemyHealthAmount[i] = currentHp;

        if (EnemyMaxHealth[i] > 0 && EnemyHealthBar[i] != null)
            EnemyHealthBar[i].fillAmount = EnemyHealthAmount[i] / EnemyMaxHealth[i];
    }

    /// <summary>
    /// Lerp sub-health bar ของ enemy เพื่อให้ animation ลื่นไหล
    /// </summary>
    public void EnemyLerp(int i)
    {
        if (EnemySubhealth[i].fillAmount > EnemyHealthBar[i].fillAmount)
        {
            EnemySubhealth[i].fillAmount = Mathf.Lerp(
                EnemySubhealth[i].fillAmount,
                EnemyHealthBar[i].fillAmount,
                Time.deltaTime * lerpSpeed);
        }
    }
    public void healthBarUpdate()
{
    if(maxHealth.Length != 0)
    {for (int i = 0; i < allPlayer_.Length; i++)
    {
   
        if (i >= maxHealth.Length) break; 
        if (allPlayer_[i] == null) continue;

        Transform player = allPlayer_[i].transform;
        if (player.TryGetComponent(out HealthManager Status))
        {
            maxHealth[i] = Status.maxHealth;
            healthAmount[i] = Status.healthAmount;

            if (maxHealth[i] > 0)
            {
                healthBar[i].fillAmount = healthAmount[i] / maxHealth[i];
            }
        }
    }}
}
    }




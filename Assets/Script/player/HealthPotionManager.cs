using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System.Linq;

public class HealthPotionManager : MonoBehaviour
{
    [Header("player")]
    public float[] maxHealth = new float[4];
    public float[] healthAmount = new float[4];
    public RectTransform[] health = new RectTransform[4];
    public RectTransform[] border = new RectTransform[4];
    public Image[] healthBar = new Image[4];
    public Image[] subhealth = new Image[4];
    [SerializeField] float lerpSpeed;
    public static HealthPotionManager Instance;
    

    [Header("HealthManager")]
    public int healthPotion;
    public TMP_Text tMP_Text;
    [SerializeField] playerSwich playerSwich_;
    private void Awake() {
        Instance = this;
    }
    private void Start() {
        
       playerSwich_ = playerSwich.Instance;
       healthPotion = GameSaveManager.instance.currentHealthPotion;
       tMP_Text.text = healthPotion.ToString();
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            useHealthPotion();
        }
        for (int i = 0; i < subhealth.Length; i++)
        {
            if (subhealth[i] != null && healthBar[i] != null)
            {
                lerp(i);
            }
        }
    }
    public bool canUseHealthPotion()
    {
        if(healthPotion <= 0) return false;
        int index = playerSwich_.leaderIndex;
        if (healthAmount[index] >= maxHealth[index]) return false;
        else return true;

    }
    public void heal(float healingAmount, int i)
    {

        healthAmount[i] += healingAmount;
        healthAmount[i] = Mathf.Clamp(healthAmount[i], 0, maxHealth[i]);


        if (maxHealth[i] > 0) 
        {
            healthBar[i].fillAmount = healthAmount[i] / maxHealth[i];
            subhealth[i].fillAmount = healthBar[i].fillAmount;
        }


        Transform player = playerSwich_.partyMembers[i].transform;
        if (player.TryGetComponent(out HealthManager status))
        {
            status.healthAmount = healthAmount[i]; 
        }
    }
    public void maxHealthUpdate()
{
    for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
    {
        if (i >= maxHealth.Length) break;

        Transform player = playerSwich_.partyMembers[i].transform;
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
            int index = playerSwich_.leaderIndex;

            float healValue = maxHealth[index] * 0.25f;
            heal(healValue, index);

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
    public void healthBarUpdate()
{
    if(maxHealth.Count() != 0)
    {for (int i = 0; i < playerSwich_.partyMembers.Count; i++)
    {
   
        if (i >= maxHealth.Length) break; 

        Transform player = playerSwich_.partyMembers[i].transform;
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




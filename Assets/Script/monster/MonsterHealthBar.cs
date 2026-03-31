using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBar : MonoBehaviour
{
    public RectTransform health;
    public RectTransform border;
    public Image healthBar;
    public float healthAmount;
    public float maxHealth;
    public MonsterStatus monsterStatus;
    [SerializeField] UIopen fightStarting;
    

    IEnumerator Start()
    {
        monsterStatus = GetComponent<MonsterStatus>();
        yield return new WaitForSeconds(0.2f);


        if (monsterStatus != null)
        {
            maxHealth = monsterStatus.healthMonster;
            healthAmount = maxHealth;
            
            if (healthBar != null)
            {
                healthBar.fillAmount = 1f;
            }
            if(monsterStatus.isBoss == true)
            {
                fightStarting = GameObject.Find("fightSceneUI").GetComponent<UIopen>();
            }
        }
    }

    void Update()
    {
        DeathCheck();
    }

    public void takingDamage(float damage)
    {
        if(!monsterStatus.immune)
        {
            healthAmount -= damage;
            healthBar.fillAmount = healthAmount / maxHealth;
            monsterStatus.animatorMonster.SetTrigger("takingDamge");
        }
        
        if (monsterStatus.isBoss)
        {
            if(!fightStarting){fightStarting = GameObject.Find("fightSceneUI").GetComponent<UIopen>();}
            fightStarting.updateBossHealthBar(healthAmount,maxHealth,monsterStatus.monsterSO.monsterName,monsterStatus.monsterIcon);
        }
    }

    public void DeathCheck()
    {
        if(healthAmount <= 0 && !monsterStatus.immune)
        {
            Destroy(gameObject); 
        }
    }
}
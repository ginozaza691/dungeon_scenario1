using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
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
    void Update()
    {
        DeathCheck();
    }
    public void takingDamage(float damage)
    {
        Debug.Log("taking "+damage);
            healthAmount -= damage;
            healthBar.fillAmount = healthAmount / maxHealth;
            monsterStatus.animatorMonster.SetTrigger("takingDamge");
    }
    public void DeathCheck()
    {
        if(healthAmount <= 0)
        {
            Destroy(gameObject); 
        }
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthManger : MonoBehaviour
{

    public RectTransform health;
    public RectTransform border;
    public Image healthBar;
    public float healthAmount;
    public float maxHealth;
void Start() 
    {
        healthAmount = maxHealth;
    }
    public void takingDamage(float damage)
    {
        healthAmount -= damage;
        healthBar.fillAmount = healthAmount/maxHealth;
    }
    public void heal(float healingAmount)
    {
        healthAmount += healingAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0,maxHealth);
        healthBar.fillAmount = healthAmount/maxHealth;
    }
    public void maxHealthUpdate()
    {
        border.sizeDelta = new Vector2(maxHealth,border.rect.height);
    }
    public void allPlayerHealth()
    {

    }
}


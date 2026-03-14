using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{

    public RectTransform health;
    public RectTransform border;
    public Image healthBar;
    public Image subhealth;
    [SerializeField] float lerpSpeed;
    public float healthAmount;
    public float maxHealth;
    private void Start() {
        healthAmount = maxHealth;
    }
    void Update()
    {
        health.sizeDelta = new Vector2(healthAmount, health.rect.height);
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            takingDamage(Random.Range(1, healthAmount/10));
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            heal(Random.Range(1, healthAmount/10));
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {

            maxHealth+=100;
            healthAmount = maxHealth;
            maxHealthUpdate();
        }
        if (subhealth.fillAmount > healthBar.fillAmount)
        {
            subhealth.fillAmount = Mathf.Lerp(subhealth.fillAmount, healthBar.fillAmount, Time.deltaTime * lerpSpeed);
        }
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

}


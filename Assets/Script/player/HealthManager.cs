using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public bool immune;
    public bool death;
    public float healthAmount;
    public float maxHealth;
    [SerializeField] HealthPotionManager HealthPotionManager_;

    [SerializeField] PlayerStatus playerStatus_;
    private void Start() {
        HealthPotionManager_ = HealthPotionManager.Instance;
        playerStatus_ = GetComponent<PlayerStatus>();
        healthAmount = playerStatus_.maxHealth;
        maxHealth = playerStatus_.maxHealth;
    }
    void Update()
    {
        if(healthAmount  <= 0)
        {
            TargetFinder Targetfinder_ = GetComponent<TargetFinder>(); 
            Targetfinder_.ClearCurrentTarget();
            death = true;
            this.gameObject.SetActive(false); 
        }
    }
    public void takingDamage(float damage)
    {if(!immune){
        healthAmount -= damage;
        HealthPotionManager_.healthBarUpdate();}
    }
}


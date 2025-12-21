using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAttack : MonoBehaviour
{
    public float ttime;
    void Update()
    {
       ttime = Time.deltaTime+1;
    }
    float timeUntilMelee;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            
        }
    }
    public void attack(Animator ani,float meleeSpeed,float dmg)
    {
        if (timeUntilMelee <= 0f)
        {
           // Debug.Log("attacked");
            ani.SetTrigger("attack");
            timeUntilMelee = meleeSpeed;
        }
        else
        {
            timeUntilMelee -= this.ttime;
        } 
    }
    public void skill(Animator ani,float dmg,buffType buffType)
    {
        ani.SetTrigger("");
    }
    public void ultimate(Animator ani,float dmg,buffType buffType)
    {
    ani.SetTrigger("");
    }
}
public enum buffType
{
    atkBuff,
    defBuff,
    reduceCooldown,
    walkSpeed,
    numberOfUses,
    normalAttack
}

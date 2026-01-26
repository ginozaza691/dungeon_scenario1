using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAttack : MonoBehaviour
{
    float timeUntilMelee;
    float ttime;
    public PlayerStatus playerbasedamage;
    public Collider2D swordCollider2D;
    public PlayerMovement playerMovement;
    private void Start() {
        playerMovement = GetComponent<PlayerMovement>();
    }
    void Update()
    {
       ttime = Time.deltaTime;
       timeUntilMelee -= this.ttime;
    }
    void OnTriggerEnter2D(Collider2D swordCollider2D)
    {
        if (swordCollider2D.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(playerbasedamage.damge);
            
        }
    }
    public void attack(Animator ani,float meleeSpeed)
    {
        if (timeUntilMelee <= 0f)
        {
            if (!playerMovement.IsGrounded())
            {
             ani.SetTrigger("jumpatk");   
            }
            else
            {
                ani.SetTrigger("attack"); 
            }
            
            timeUntilMelee = meleeSpeed;
        }

    }
    public void skill(Animator ani,float dmg,buffType buffType)
    {
        ani.SetTrigger("skill");
    }
    public void ultimate(Animator ani,float dmg,buffType buffType)
    {

    ani.SetTrigger("ultimate");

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

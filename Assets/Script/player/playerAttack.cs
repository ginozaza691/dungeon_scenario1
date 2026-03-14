using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAttack : MonoBehaviour
{
    public SkillDatabaseSO Skill;
    public SkillDatabaseSO Ultimate;
    CurrentState currentState;
    float timeUntilMelee;
    [SerializeField] public Animator attkanimator;
     public float meleeSpeed;
    public float playerbasedamage;
    public Collider2D swordCollider2D;
    public skilluse skilluse;
    public float ultimatedmg;
    private float ultimatelastSkillTime;
    public float ultimateCoolDown;
    private isGrounded IsGrounded;
    private void Start() {
        IsGrounded = GetComponent<isGrounded>();
        currentState = GetComponent<CurrentState>();
    }
    void Update()
    {
       if (timeUntilMelee > 0f)
        timeUntilMelee -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.J) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
        attack(this.attkanimator,this.meleeSpeed);
        }
        if (Input.GetKeyDown(KeyCode.K) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
            skill(this.attkanimator,buffType.normalAttack);
            skilluse.useskill();
        }
        if (Input.GetKeyDown(KeyCode.L) && currentState.botPlayerState == BotPlayerState.playingcharecter)
        {
            ultimate(attkanimator,0,buffType.atkBuff);
        }
    }
    void OnTriggerEnter2D(Collider2D swordCollider2D)
    {
        if (swordCollider2D.TryGetComponent(out MonsterHealthBar monsterHealth))
        {
            monsterHealth.takingDamage(playerbasedamage);
        }
    }
    public void attack(Animator ani,float meleeSpeed)
    {
        if (timeUntilMelee <= 0f)
        {
            if (!IsGrounded.IsGrounded)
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
    public void skill(Animator ani,buffType buffType)
    {
        ani.SetTrigger("skill");
    }
    public void ultimate(Animator ani,float dmg,buffType buffType)
    {

    ani.SetTrigger("ultimate");
    ultimatelastSkillTime = Time.time;
    }
    public bool canuseUltimate()
    {
        return Time.time >= ultimatelastSkillTime + ultimateCoolDown;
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

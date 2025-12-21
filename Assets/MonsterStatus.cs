using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStatus : MonoBehaviour
{
public float healthMonster;
public float defenseMonster;
public float damgeMonster;
public Sprite spriteMonster;
public Animator animatorMonster;
public MonsterSO monsterSO;
public MonsterHealthBar monsterHealthBar;
private void Start() {
healthMonster = monsterSO.healthMonster;   
monsterHealthBar.maxHealth = healthMonster;
monsterHealthBar.healthAmount = healthMonster;
defenseMonster = monsterSO.defenseMonster;
damgeMonster = monsterSO.damgeMonster;
spriteMonster = monsterSO.spriteMonster;
animatorMonster = monsterSO.animatorMonster;
}
}


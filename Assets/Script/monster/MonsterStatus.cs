using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MonsterStatus : MonoBehaviour
{
public bool isBoss;
public string monsterName;
public bool immune;
public float healthMonster;
public float defenseMonster;
public float damgeMonster;
public float speedMonster;
public float meleeSpeed;
public Sprite spriteMonster;
public Sprite monsterIcon;
public Animator animatorMonster;
public MonsterSO monsterSO;
public MonsterHealthBar monsterHealthBar;
public TMP_Text tMPro;
private void Start() {
tMPro.text = monsterSO.monsterName;
healthMonster = monsterSO.healthMonster;   
monsterHealthBar.maxHealth = healthMonster;
monsterHealthBar.healthAmount = healthMonster;
defenseMonster = monsterSO.defenseMonster;
damgeMonster = monsterSO.damgeMonster;
spriteMonster = monsterSO.spriteMonster;
speedMonster = monsterSO.speedMonster;
isBoss = monsterSO.isBoss;
monsterIcon = monsterSO.monsterIcon;
meleeSpeed = monsterSO.meleeSpeed;
monsterName = monsterSO.monsterName;
}
}


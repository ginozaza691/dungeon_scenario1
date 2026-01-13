using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct CharacterData
{
    public int characterId;
    public float chaDmg;
    public float chaDfs;
    //public ChaSkill chaSkill;
    public CharacterSO characterSO;
}

public class CharacterStatModel
{
    public CharacterData[] characterData;
    public int currentCha;
    public float currentHp; //Shared Hp

    public Action OnStatChange;
    public Action OnPlayerDie;

    public CharacterStatModel(int chaNum, float baseHp)
    {

    }

    public void HpChange(float volume, bool isDecrease)
    {

    }
    public void DamageChange(float volume, bool isDecrease)
    {

    }
    //public void SkillChange(ChaSkill skill)
    //{

    //}

    public void SwitchCharacter(int characterId)
    {

    }

    private bool IsPlayerDie()
    {
        return false;
    }
}

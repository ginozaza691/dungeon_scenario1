using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

public struct CharacterData
{
    public int chaIndex;
    public GameObject chaModel;
    public string chaName;
    public float chaDmg;
    public float chaDfs;
    //public ChaSkill chaSkill;
    public CharacterSO characterSO;
    public WeaponSO weaponData;
    public ArmorSO armorData;
    public PlayerMovement playerMovement;
}

public class CharacterStatModel
{
    private List<CharacterData> characterData = new(); //all character dataInModel in the scene
    public float currentHp; //Shared Hp
    public float baseHp;

    public Action OnStatChange;
    public Action OnPlayerDie;

    public void SetUpHp(float _baseHp)
    {
        baseHp = _baseHp;
        currentHp = baseHp;
    }

    public void AssignBaseStat(CharacterSO characterSO, ActiveCharacterSO activeCharacterSO, GameObject spawndCha)
    {
        Debug.Log(activeCharacterSO.characterData.Count);
        CharacterData chaData = new CharacterData();

        chaData.chaIndex = characterData.Count;
        chaData.chaModel = spawndCha;
        chaData.chaName = characterSO.chaName;
        chaData.chaDmg = characterSO.chaBaseDmg;
        chaData.chaDfs = characterSO.chaBaseDfs;
        chaData.characterSO = characterSO;
        chaData.weaponData = null;
        chaData.armorData = null;
        chaData.playerMovement = chaData.chaModel.GetComponent<PlayerMovement>();

        characterData.Add(chaData);
        activeCharacterSO.characterData.Add(chaData);
    }

    public void HpChange(float volume, bool isDecrease)
    {
        if (IsPlayerDie() == true) return;

        if (isDecrease == true) currentHp -= volume;
        else currentHp += volume;

        if (currentHp > baseHp) currentHp = baseHp;
        OnStatChange?.Invoke();
    }

    public void DamageChange(float volume, bool isDecrease, ActiveCharacterSO activeCha)
    {
        //Update value in both model and ActiveCharacterSO

        if (isDecrease == true)
        {
            CharacterData dataInModel = characterData[activeCha.chaIndex];
            float newDmg = dataInModel.chaDmg - volume;
            dataInModel.chaDmg = newDmg;

            CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
            dataInContainer.chaDmg = newDmg;

            characterData[activeCha.chaIndex] = dataInModel;
            activeCha.characterData[activeCha.chaIndex] = dataInContainer;

        }
        else 
        {
            CharacterData dataInModel = characterData[activeCha.chaIndex];
            float newDmg = dataInModel.chaDmg + volume;
            dataInModel.chaDmg = newDmg;
            Debug.Log(characterData[activeCha.chaIndex].chaDmg);

            CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
            dataInContainer.chaDmg = newDmg;

            characterData[activeCha.chaIndex] = dataInModel;
            activeCha.characterData[activeCha.chaIndex] = dataInContainer;
        }

        OnStatChange?.Invoke();
    }

    public void DefenseChange( float volume, bool isDecrease, ActiveCharacterSO activeCha)
    {
        if (isDecrease == true)
        {
            CharacterData dataInModel = characterData[activeCha.chaIndex];
            float newDfs = dataInModel.chaDfs - volume;
            dataInModel.chaDfs = newDfs;

            CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
            dataInContainer.chaDfs = newDfs;

            characterData[activeCha.chaIndex] = dataInModel;
            activeCha.characterData[activeCha.chaIndex] = dataInContainer;
        }

        else 
        {
            CharacterData dataInModel = characterData[activeCha.chaIndex];
            float newDfs = dataInModel.chaDfs + volume;
            dataInModel.chaDfs = newDfs;

            CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
            dataInContainer.chaDfs = newDfs;

            characterData[activeCha.chaIndex] = dataInModel;
            activeCha.characterData[activeCha.chaIndex] = dataInContainer;
        }
        OnStatChange?.Invoke();
    }

    public void WeaponChange(WeaponSO weapon, ActiveCharacterSO activeCha)
    {
        CharacterData dataInModel = characterData[activeCha.chaIndex];
        dataInModel.weaponData = weapon;

        CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
        dataInContainer.weaponData = weapon;

        characterData[activeCha.chaIndex] = dataInModel;
        activeCha.characterData[activeCha.chaIndex] = dataInContainer;
    }

    public void ArmorChange(ArmorSO armor, ActiveCharacterSO activeCha)
    {
        CharacterData dataInModel = characterData[activeCha.chaIndex];
        dataInModel.armorData = armor;

        CharacterData dataInContainer = activeCha.characterData[activeCha.chaIndex];
        dataInContainer.armorData = armor;

        characterData[activeCha.chaIndex] = dataInModel;
        activeCha.characterData[activeCha.chaIndex] = dataInContainer;
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}


    public bool IsPlayerDie()
    {
        bool isDie = false;
        if (currentHp <= 0)
        {
            isDie = true;
            OnPlayerDie?.Invoke();
        }
        return isDie;
    }

    public CharacterData GetDataOfCurrentCharacter(ActiveCharacterSO activeCharacterSO)
    {
        return characterData[activeCharacterSO.chaIndex];
    }

    public void SetSelectedCharacter(int chaIndex)
    {
        for(int i = 0; i < characterData.Count; i++)
        {
            if (characterData[i].chaIndex == chaIndex) characterData[i].playerMovement.enabled = true;
            else characterData[i].playerMovement.enabled = false;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

public struct CharacterData
{
    public GameObject chaModel;
    public string chaName;
    public float chaDmg;
    public float chaDfs;
    //public ChaSkill chaSkill;
    public CharacterSO characterSO;
    public WeaponSO weaponData;
    public ArmorSO armorData;
}

public class CharacterStatModel
{
    private CharacterData[] characterData; //all character data in the scene
    public int currentCha; //current playing character (id of character)
    public float currentHp; //Shared Hp
    public float baseHp;

    public Action OnStatChange;
    public Action OnPlayerDie;
    public Action<GameObject, Vector2, int> OnCharacterSpawn;

    public CharacterStatModel(float _baseHp, CharacterSO[] characters)
    {
        characterData = new CharacterData[characters.Length];
        currentHp = _baseHp;
        baseHp = _baseHp;

        //Assign Data to the character
        for (int i = 0; i < characterData.Length; i++)
        {
            characterData[i].characterSO = characters[i];
            characterData[i].chaName = characterData[i].characterSO.chaName;
            characterData[i].chaDmg = characterData[i].characterSO.chaBaseDmg;
            characterData[i].chaDfs = characterData[i].characterSO.chaBaseDfs;
            //characterData[i].chaSkill = characterData[i].characterSO.chaSkill;
            characterData[i].chaModel = characterData[i].characterSO.chaModel;
            characterData[i].weaponData = null;
            characterData[i].armorData = null;

            //Select the first character to play
            if (characterData[i].characterSO.chaId == ChaId.King) currentCha = i; 
        }

        OnStatChange?.Invoke();
    }

    public void HpChange(float volume, bool isDecrease)
    {
        if (isDecrease == true) currentHp -= volume;
        else currentHp += volume;

        if (currentHp > baseHp) currentHp = baseHp;
        OnStatChange?.Invoke();
    }
    public void DamageChange(float volume, bool isDecrease)
    {
        if(isDecrease == true) characterData[currentCha].chaDmg -= volume;
        else characterData[currentCha].chaDmg += volume;
        OnStatChange?.Invoke();
    }

    public void DefenseChange( float volume, bool isDecrease)
    {
        if (isDecrease == true) characterData[currentCha].chaDfs -= volume;
        else characterData[currentCha].chaDfs += volume;
        OnStatChange?.Invoke();
    }

    public void WeaponChange(WeaponSO weapon)
    {
        characterData[currentCha].weaponData = weapon;
    }

    public void ArmorChange(ArmorSO armor)
    {
        characterData[currentCha].armorData = armor;
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}

    public Transform SwitchCharacter(int characterId)
    {
        Transform camPos = characterData[currentCha].chaModel.transform;

        //if try to select the unavailable character
        if (characterId > characterData.Length - 1) return camPos; // camera position = same character position
        else
        {
            //New Selected Character
            currentCha = characterId;

            //Find the new Position for camera
            //new camera position = character position
            camPos = characterData[characterId].chaModel.transform;

            //Make the stat ui update
            OnStatChange?.Invoke();
        }

        return camPos; //return the new position of camera
    }

    public void SpawnPlayer(Vector2 center)
    {
        Vector2 originPos = center;

        //Spawn left to right
        for(int i = 0; i < characterData.Length; i++)
        {
            originPos.x += i;
            OnCharacterSpawn?.Invoke(characterData[i].chaModel, originPos, i);
        }
    }

    public void AssignNewChaInstantiate(GameObject character , int chaId)
    {
        characterData[chaId].chaModel = character;
    }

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

    public CharacterData GetDataOfCurrentCharacter()
    {
        return characterData[currentCha];
    }
}

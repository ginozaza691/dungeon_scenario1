using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

[Serializable]
public struct CharacterData
{
    public string chaId;
    public GameObject chaModelInScene;
    public float chaDmg;
    public float chaDfs;
    //public ChaSkill chaSkill;
    public CharacterSO characterSO;
    public WeaponSO weaponData;
    public ArmorSO armorData;
}

[Serializable]
public class CharacterStatModel
{
    private List<CharacterData> characterData = new(); //all character dataInModel in the scene
    public float CurrentHp { get; private set; } //Shared Hp
    private float baseHp;
    private ActiveCharacterSO activeCharacterSO;
    private CharacterData[] saveData;

    public Action OnStatChange;
    public Action OnPlayerDie;
    public Action<WeaponSO, ArmorSO> OnLoadEquipment;

    public CharacterStatModel(float baseHp, ActiveCharacterSO activeCharacterSO, CharacterData[] saveData)
    {
        CurrentHp = baseHp;
        this.baseHp = baseHp;
        this.activeCharacterSO = activeCharacterSO;
        this.saveData = saveData;
    }

    public void AssignBaseStat(CharacterSO characterSO, GameObject spawnedCha )
    {
        CharacterData chaData = new CharacterData();

        chaData.chaId = characterData.Count.ToString();
        chaData.chaModelInScene = spawnedCha;
        chaData.chaDmg = characterSO.chaBaseDmg;
        chaData.chaDfs = characterSO.chaBaseDfs;
        chaData.characterSO = characterSO;
        chaData.weaponData = null;
        chaData.armorData = null;

        characterData.Add(chaData);
        activeCharacterSO.characterData.Add(chaData);
    }

    public void HpChange(float volume, bool isDecrease)
    {
        if (IsPlayerDie() == true) return;

        if (isDecrease == true) CurrentHp -= volume;
        else CurrentHp += volume;

        if (CurrentHp > baseHp) CurrentHp = baseHp;
        OnStatChange?.Invoke();
    }

    public void DamageChange(float volume, bool isDecrease)
    {
        //Update value in both model and ActiveCharacterSO

        int indexDataInModel = characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));
        int indexDataInContainer = activeCharacterSO.characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));

        CharacterData dataInModel = characterData[indexDataInModel];
        CharacterData dataInContainer = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);

        if (isDecrease == true)
        {
            float newDmg = dataInModel.chaDmg - volume;
            dataInModel.chaDmg = newDmg;
            dataInContainer.chaDmg = newDmg;
        }
        else 
        {
            float newDmg = dataInModel.chaDmg + volume;
            dataInModel.chaDmg = newDmg;
            dataInContainer.chaDmg = newDmg;
        }

        characterData[indexDataInModel] = dataInModel;
        activeCharacterSO.characterData[indexDataInContainer] = dataInContainer;

        OnStatChange?.Invoke();
    }

    public void DefenseChange( float volume, bool isDecrease)
    {
        int indexDataInModel = characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));
        int indexDataInContainer = activeCharacterSO.characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));

        CharacterData dataInModel = characterData[indexDataInModel];
        CharacterData dataInContainer = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);

        if (isDecrease == true)
        {
            float newDfs = dataInModel.chaDfs - volume;
            dataInModel.chaDfs = newDfs;
            dataInContainer.chaDfs = newDfs;
        }

        else 
        {
            float newDfs = dataInModel.chaDfs + volume;
            dataInModel.chaDfs = newDfs;
            dataInContainer.chaDfs = newDfs;
        }

        characterData[indexDataInModel] = dataInModel;
        activeCharacterSO.characterData[indexDataInContainer] = dataInContainer;

        OnStatChange?.Invoke();
    }

    public void WeaponChange(WeaponSO weapon)
    {
        int indexDataInModel = characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));
        int indexDataInContainer = activeCharacterSO.characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));

        CharacterData dataInModel = characterData[indexDataInModel];
        CharacterData dataInContainer = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);

        dataInModel.weaponData = weapon;
        dataInContainer.weaponData = weapon;

        characterData[indexDataInModel] = dataInModel;
        activeCharacterSO.characterData[indexDataInContainer] = dataInContainer;

        OnStatChange?.Invoke();
    }

    public void ArmorChange(ArmorSO armor)
    {
        int indexDataInModel = characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));
        int indexDataInContainer = activeCharacterSO.characterData.IndexOf(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId));

        CharacterData dataInModel = characterData[indexDataInModel];
        CharacterData dataInContainer = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);

        dataInModel.armorData = armor;
        dataInContainer.armorData = armor;

        characterData[indexDataInModel] = dataInModel;
        activeCharacterSO.characterData[indexDataInContainer] = dataInContainer;

        OnStatChange?.Invoke();
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}


    public bool IsPlayerDie()
    {
        bool isDie = false;
        if (CurrentHp <= 0)
        {
            isDie = true;
            OnPlayerDie?.Invoke();
        }
        return isDie;
    }

    public CharacterData GetDataOfCurrentCharacter()
    {
        return activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);
    }

    public CharacterData GetDataOfSelectCharacter(string characterId)
    {
        return activeCharacterSO.GetDataFromId(characterId);
    }

    public void SetSelectedCharacter()
    {
        for(int i = 0; i < characterData.Count; i++)
        {
            if (characterData[i].chaId == activeCharacterSO.CurrentChaId) characterData[i].chaModelInScene.GetComponentInChildren<PlayerMovement>().enabled = true;
            else characterData[i].chaModelInScene.GetComponentInChildren<PlayerMovement>().enabled = false;
        }

        //Load Equipment of the switching character
        CharacterData currentCharacter = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);
        OnLoadEquipment?.Invoke(currentCharacter.weaponData, currentCharacter.armorData);

        //Update UI
        OnStatChange?.Invoke();
    }

    public void LoadCharacterDataFromSave()
    {
        for (int i = 0; i < saveData.Length; ++i)
        {
            string idToSearch = saveData[i].chaId;
            if(characterData.Find(data => data.chaId == idToSearch).chaId == idToSearch)
            {
                CharacterData dataInModel = characterData[i];
                dataInModel.weaponData = saveData[i].weaponData;
                dataInModel.armorData = saveData[i].armorData;

                characterData[i] = dataInModel;            
            }

            //Make Save Equipment show in UI of current character
            CharacterData currentCharacter = activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId);
            OnLoadEquipment?.Invoke(currentCharacter.weaponData, currentCharacter.armorData);

            //Update UI
            OnStatChange?.Invoke();
        }
    }
}

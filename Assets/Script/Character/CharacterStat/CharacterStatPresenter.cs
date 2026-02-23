using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterStatPresenter : IDisposable
{
    private CharacterStatModel characterStatModel; //Model
    private CharacterStatView characterStatView; //View
    public Action<WeaponSO, ArmorSO> OnLoadEquipmentRequest;

    public CharacterStatPresenter(CharacterStatModel model, CharacterStatView view)
    {
        characterStatModel = model;
        characterStatView = view;
    }

    public void SetupEvent()
    {
        //Model Event
        characterStatModel.OnStatChange += OnStatChangeHandler;
        characterStatModel.OnPlayerDie += OnPlayerDieHandler;
        characterStatModel.OnLoadEquipment += OnLoadEquipmentHandler;
    }

    public void Dispose()
    {
        //Model Event
        characterStatModel.OnStatChange -= OnStatChangeHandler;
        characterStatModel.OnPlayerDie -= OnPlayerDieHandler;
        characterStatModel.OnLoadEquipment -= OnLoadEquipmentHandler;
    }

    public void AssignBaseStat(CharacterSO character, GameObject spawnedModel)
    {
        characterStatModel.AssignBaseStat(character, spawnedModel);
    }

    public void HpChange(float volume, bool isDecrease)
    {
        characterStatModel.HpChange(volume, isDecrease);
        characterStatModel.IsPlayerDie();
    }
    public void DamageChange(float volume, bool isDecrease)
    {
        characterStatModel.DamageChange(volume, isDecrease);
    }
    public void DefenseChange(float volume, bool isDecrease)
    {
        characterStatModel.DefenseChange(volume, isDecrease);
    }

    public void WeaponChange(WeaponSO weapon)
    {
        characterStatModel.WeaponChange(weapon);
    }

    public void ArmorChange(ArmorSO armor)
    {
        characterStatModel.ArmorChange(armor);
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}

    public void LoadCharacterDataFromSave()
    {
        characterStatModel.LoadCharacterDataFromSave();
    }

    public void ShowSelectCharacterStat(string characterId)
    {
        characterStatView.UpdateUI(characterStatModel.GetDataOfSelectCharacter(characterId), characterStatModel.CurrentHp);
    }

    public void SetSelectedCharacter()
    {
        characterStatModel.SetSelectedCharacter();
    }


    private void OnStatChangeHandler()
    {
        characterStatView.UpdateUI(characterStatModel.GetDataOfCurrentCharacter(),
                                   characterStatModel.CurrentHp);
    }

    private void OnPlayerDieHandler()
    {
        //Do something when player is dead (hp <= 0)
    }

    private void OnLoadEquipmentHandler(WeaponSO weapon, ArmorSO armor)
    {
        OnLoadEquipmentRequest?.Invoke(weapon, armor);
    }
}

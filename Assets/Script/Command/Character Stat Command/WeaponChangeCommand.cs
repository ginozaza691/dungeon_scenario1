using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponChangeCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private WeaponSO weaponSO;

    public WeaponChangeCommand(CharacterStatModel characterStatModel,
                               ActiveCharacterSO activeCharacterSO,
                               WeaponSO weaponSO)
    {
        this.characterStatModel = characterStatModel;
        this.activeCharacterSO = activeCharacterSO;
        this.weaponSO = weaponSO;
    }

    public void Execute()
    {
        characterStatModel.WeaponChange(weaponSO, activeCharacterSO);
    }
}

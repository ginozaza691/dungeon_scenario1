using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageChangeCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private float amount;
    private bool isDecrease;

    public DamageChangeCommand(CharacterStatModel characterStatModel,
                               ActiveCharacterSO activeCharacterSO,
                               float amount,
                               bool isDecrease)
    {
        this.characterStatModel = characterStatModel;
        this.activeCharacterSO = activeCharacterSO;
        this.amount = amount;
        this.isDecrease = isDecrease;
    }

    public void Execute()
    {
        characterStatModel.DamageChange(amount, isDecrease, activeCharacterSO);
    }
}

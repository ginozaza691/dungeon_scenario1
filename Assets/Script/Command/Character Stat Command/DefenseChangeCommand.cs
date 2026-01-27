using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefenseChangeCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private float amount;
    private bool isDecrease;

    public DefenseChangeCommand(CharacterStatModel characterStatModel,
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
        characterStatModel.DefenseChange(amount, isDecrease, activeCharacterSO);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpChangeCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private float amount;
    private bool isDecrease;

    public HpChangeCommand(CharacterStatModel characterStatModel, float amount, bool isDecrease)
    {
        this.characterStatModel = characterStatModel;
        this.amount = amount;
        this.isDecrease = isDecrease;
    }

    public void Execute()
    {
        characterStatModel.HpChange(amount, isDecrease);
        characterStatModel.IsPlayerDie();
    }
}

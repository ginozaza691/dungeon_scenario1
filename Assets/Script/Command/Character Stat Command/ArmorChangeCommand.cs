using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorChangeCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private ArmorSO armorSO;

    public ArmorChangeCommand(CharacterStatModel characterStatModel,
                              ActiveCharacterSO activeCharacterSO,
                              ArmorSO armorSO)
    {
        this.characterStatModel = characterStatModel;
        this.activeCharacterSO = activeCharacterSO;
        this.armorSO = armorSO;
    }

    public void Execute()
    {
        characterStatModel.ArmorChange(armorSO, activeCharacterSO);
    }
}

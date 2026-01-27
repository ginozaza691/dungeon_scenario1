using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssignBaseStatCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private CharacterSO characterSO;

    public AssignBaseStatCommand(CharacterStatModel characterStatModel,
                                 ActiveCharacterSO activeCharacterSO,
                                 CharacterSO characterSO)
    {
        this.characterStatModel = characterStatModel;
        this.activeCharacterSO = activeCharacterSO;
        this.characterSO = characterSO;
    }

    public void Execute()
    {
        characterStatModel.AssignBaseStat(characterSO, activeCharacterSO);
    }
}

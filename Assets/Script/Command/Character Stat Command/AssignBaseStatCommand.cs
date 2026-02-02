using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssignBaseStatCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private ActiveCharacterSO activeCharacterSO;
    private CharacterSO characterSO;
    private GameObject spawnedCha;

    public AssignBaseStatCommand(CharacterStatModel characterStatModel,
                                 ActiveCharacterSO activeCharacterSO,
                                 CharacterSO characterSO,
                                 GameObject spawnedCha)
    {
        this.characterStatModel = characterStatModel;
        this.activeCharacterSO = activeCharacterSO;
        this.characterSO = characterSO;
        this.spawnedCha = spawnedCha;
    }

    public void Execute()
    {
        characterStatModel.AssignBaseStat(characterSO, activeCharacterSO, spawnedCha);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadNewCharacterDataCommand : ICommand
{
    private CharacterStatModel characterStatModel;
    private CharacterStatView characterStatView;
    private ActiveCharacterSO activeCharacterSO;

    public LoadNewCharacterDataCommand(CharacterStatModel characterStatModel,
                                       CharacterStatView characterStatView,
                                       ActiveCharacterSO activeCharacterSO)
    {
        this.characterStatModel = characterStatModel;
        this.characterStatView = characterStatView;
        this.activeCharacterSO = activeCharacterSO;
    }

    public void Execute()
    {
        CharacterData data = characterStatModel.GetDataOfCurrentCharacter(activeCharacterSO);
        characterStatView.UpdateUI(data, characterStatModel.currentHp);
    }
}

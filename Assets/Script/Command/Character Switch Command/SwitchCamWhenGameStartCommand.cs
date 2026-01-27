using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchCamWhenGameStartCommand : ICommand
{
    private CharacterSwitchModel characterSwitchModel;
    private ActiveCharacterSO activeCharacterSO;

    public SwitchCamWhenGameStartCommand(CharacterSwitchModel characterSwitchModel,
                                         ActiveCharacterSO activeCharacterSO)
    {
        this.characterSwitchModel = characterSwitchModel;
        this.activeCharacterSO = activeCharacterSO;
    }

    public void Execute()
    {
        characterSwitchModel.SwitchCharacter(0, activeCharacterSO);
    }
}

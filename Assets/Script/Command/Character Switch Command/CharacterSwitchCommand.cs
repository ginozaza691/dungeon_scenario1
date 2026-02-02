using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchCommand : ICommand
{
    private CharacterSwitchModel characterSwitchModel;
    private CharacterSwitchPresenter characterSwitchPresenter;
    private ActiveCharacterSO activeCharacterSO;
    private int chaIndex;

    public CharacterSwitchCommand(CharacterSwitchModel characterSwitchModel, CharacterSwitchPresenter characterSwitchPresenter, ActiveCharacterSO activeCharacterSO, int chaIndex)
    {
        this.characterSwitchModel = characterSwitchModel;
        this.characterSwitchPresenter = characterSwitchPresenter;
        this.activeCharacterSO = activeCharacterSO;
        this.chaIndex = chaIndex;
    }

    public void Execute()
    {
        characterSwitchModel.SwitchCharacter(chaIndex, activeCharacterSO);
        characterSwitchPresenter.OnCharacterSwitchRequest?.Invoke(chaIndex,
                                                                  activeCharacterSO.characterData[activeCharacterSO.chaIndex].weaponData,
                                                                  activeCharacterSO.characterData[activeCharacterSO.chaIndex].armorData);
    }
}

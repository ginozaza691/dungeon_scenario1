using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchModel
{
    private int currentChaIndex;
    public Action<Transform> OnCharacterStartSwitch;

    public void SwitchCharacter(int chaIndex, ActiveCharacterSO activeCharacterSO)
    {
        currentChaIndex = chaIndex;
        activeCharacterSO.chaIndex = currentChaIndex;
        OnCharacterStartSwitch?.Invoke(activeCharacterSO.characterData[chaIndex].chaModel.transform);
    }
}

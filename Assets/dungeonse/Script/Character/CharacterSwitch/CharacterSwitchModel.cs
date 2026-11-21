using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchModel
{
    private ActiveCharacterSO activeCharacterSO;
    public Action<Transform> OnCharacterStartSwitch;

    public CharacterSwitchModel(ActiveCharacterSO activeCharacterSO)
    {
        this.activeCharacterSO = activeCharacterSO;
    }

    public void SwitchCharacter(int chaIndex)
    {
        if (chaIndex > activeCharacterSO.characterData.Count - 1 && activeCharacterSO.characterData.Count != 1) return;

        activeCharacterSO.CurrentChaId = activeCharacterSO.characterData[chaIndex].chaId;
        OnCharacterStartSwitch?.Invoke(activeCharacterSO.GetDataFromId(activeCharacterSO.CurrentChaId).chaModelInScene.transform);
    }
}

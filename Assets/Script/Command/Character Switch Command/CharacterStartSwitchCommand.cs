using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStartSwitchCommand : ICommand
{
    private CharacterSwitchView characterSwitchView;
    private Transform chaTransform;

    public CharacterStartSwitchCommand(CharacterSwitchView characterSwitchView, Transform chaTransform)
    {
        this.characterSwitchView = characterSwitchView;
        this.chaTransform = chaTransform;
    }

    public void Execute()
    {
        characterSwitchView.PanCameraToCharacter(chaTransform);
    }
}

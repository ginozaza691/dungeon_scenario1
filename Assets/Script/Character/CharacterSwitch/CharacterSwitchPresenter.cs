using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchPresenter : IDisposable
{
    private CharacterSwitchModel characterSwitchModel;
    [SerializeField] private CharacterSwitchView characterSwitchView;

    public Action OnCharacterSwitchRequest;

    public CharacterSwitchPresenter(CharacterSwitchModel model, CharacterSwitchView view)
    {
        characterSwitchModel = model;
        characterSwitchView = view;
    }

    public void SetupEvent()
    {
        //Model Event
        characterSwitchModel.OnCharacterStartSwitch += OnCharacterStartSwitchHandler;

        //View Event
        characterSwitchView.OnCharacterSwitch += OnCharacterSwitchHandler;
    }

    public void Dispose()
    {
        //Model Event
        characterSwitchModel.OnCharacterStartSwitch -= OnCharacterStartSwitchHandler;

        //View Event
        characterSwitchView.OnCharacterSwitch -= OnCharacterSwitchHandler;
    }

    public void SwitchToFirstCharacterWhenStartGame()
    {
        characterSwitchModel.SwitchCharacter(0);
        OnCharacterSwitchRequest?.Invoke();
    }

    public void OnCharacterStartSwitchHandler(Transform chaTransform)
    {
        characterSwitchView.PanCameraToCharacter(chaTransform);
    }

    public void OnCharacterSwitchHandler(int chaIndex)
    {
        characterSwitchModel.SwitchCharacter(chaIndex);
        OnCharacterSwitchRequest?.Invoke();
    }

   
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchPresenter : MonoBehaviour
{
    private CharacterSwitchModel characterSwitchModel;
    [SerializeField] private CharacterSwitchView characterSwitchView;
    [SerializeField] private ActiveCharacterSO activeCharacterSO;

    public Action<int> OnCharacterSwitchRequest;

    private void Start()
    {
        //Model Event
        characterSwitchModel.OnCharacterStartSwitch += OnCharacterStartSwitchHandler;

        //View Event
        characterSwitchView.OnCharacterSwitch += OnCharacterSwitchHandler;
    }

    private void OnDestroy()
    {
        //Model Event
        characterSwitchModel.OnCharacterStartSwitch -= OnCharacterStartSwitchHandler;

        //View Event
        characterSwitchView.OnCharacterSwitch -= OnCharacterSwitchHandler;
    }

    public void SwitchToFirstCharacterWhenStartGame()
    {
        ICommand switchCamWhenStartCommand = new SwitchCamWhenGameStartCommand(characterSwitchModel, activeCharacterSO);
        switchCamWhenStartCommand.Execute();
    }
  
    public void OnCharacterStartSwitchHandler(Transform chaTransform)
    {
        ICommand characterStartSwitchCommand = new CharacterStartSwitchCommand(characterSwitchView,
                                                                               chaTransform);
        characterStartSwitchCommand.Execute();
    }

    public void OnCharacterSwitchHandler(int chaIndex)
    {
        ICommand characterSwitchCommand = new CharacterSwitchCommand(characterSwitchModel,
                                                                     this,
                                                                     activeCharacterSO,
                                                                     chaIndex);
        characterSwitchCommand.Execute();
    }
}

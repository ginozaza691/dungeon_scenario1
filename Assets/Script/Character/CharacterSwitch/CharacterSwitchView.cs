using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSwitchView : MonoBehaviour, ICharacterSwitchInput
{
    [SerializeField] private Cinemachine.CinemachineVirtualCameraBase cinemachine;
    public Action<int> OnCharacterSwitch;

    private void Update()
    {
        SwitchPlayerByKey();
    }

    public void PanCameraToCharacter(Transform chaPosition)
    {
        cinemachine.Follow = chaPosition;
    }

    public void SwitchPlayerByKey()
    {
        if (Input.anyKeyDown)
        {
            string pressedKey = Input.inputString;

            switch (pressedKey)
            {
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                    OnCharacterSwitch?.Invoke(int.Parse(pressedKey) - 1); //Ex 1-1 = index 0, 2-1 = index 1
                    break;

                default:
                    break;
            }
        }
    }
}

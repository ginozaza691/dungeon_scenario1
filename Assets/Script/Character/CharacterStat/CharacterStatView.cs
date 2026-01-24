using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CharacterStatView : MonoBehaviour, IChaSwitchByKey
{
    [SerializeField] private TMP_Text chaNameText;
    [SerializeField] private TMP_Text chaHpText;
    [SerializeField] private TMP_Text chaDmgText;
    [SerializeField] private TMP_Text chaDfsText;
    //[SerializeField] private TMP_Text chaSkillText;
    [SerializeField] private Slider chaHpBar;
    [SerializeField] private Cinemachine.CinemachineVirtualCamera cinemachine;


    public Action<int> OnChaSwitch;
    public Action<GameObject, int> OnNewChaInstantiate; //Use the action to tell the model ref new character instantiate

    public void SetSliderHpValue(float baseHp)
    {
        chaHpBar.maxValue = baseHp;
        chaHpBar.value = baseHp;
    }

    private void Update()
    {
        SwitchPlayerByKey();
    }

    public void UpdateUI(CharacterData characterData, float hp)
    {
        chaNameText.text = characterData.chaName;
        chaHpText.text = hp.ToString();
        chaDmgText.text = characterData.chaDmg.ToString();
        chaDfsText.text = characterData.chaDfs.ToString();
        chaHpBar.value = Mathf.Clamp(hp, 0, chaHpBar.maxValue);
    }

    public void SpawnCharacterModel(GameObject character, Vector2 positionToSpawn, int chaId)
    {
        GameObject newCharacter = Instantiate(character, positionToSpawn, Quaternion.identity);
        OnNewChaInstantiate?.Invoke(newCharacter, chaId);
    }

    public void PanCamToCharacter(Transform chaPosition)
    {
        cinemachine.Follow = chaPosition;
    }

    public void SwitchPlayerByKey()
    {
        //Key that can switch character 1,2,3,4,5,6,7,8,9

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
                    OnChaSwitch?.Invoke(int.Parse(pressedKey) - 1); //Ex 1-1 = index 0, 2-1 = index 1
                    break;

                default:
                    break;
            }
        }
    }
}

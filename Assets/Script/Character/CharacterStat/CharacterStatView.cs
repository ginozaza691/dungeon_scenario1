using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterStatView : MonoBehaviour, IChaSwitchByKey
{
    [SerializeField] private TMP_Text chaHpText;
    [SerializeField] private TMP_Text chaDmgText;
    [SerializeField] private TMP_Text chaDfsText;
    //[SerializeField] private TMP_Text chaSkillText;
    [SerializeField] private Camera cam;

    public Action<int> OnChaSwitch;


    private void Update()
    {
        SwitchPlayerByKey();
    }

    public void UpdateUI(CharacterData characterData, float hp)
    {
        chaHpText.text = hp.ToString();
        chaDmgText.text = characterData.chaDmg.ToString();
        chaDfsText.text = characterData.chaDfs.ToString();
    }

    public void SpawnCharacterModel(GameObject character, Vector2 positionToSpawn)
    {
        Instantiate(character, positionToSpawn, Quaternion.identity);
    }

    public void PanCamToCharacter(Vector2 chaPosition)
    {
        cam.transform.position = chaPosition;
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

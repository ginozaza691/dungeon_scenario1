using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CharacterStatView : MonoBehaviour
{
    [SerializeField] private TMP_Text chaNameText;
    [SerializeField] private TMP_Text chaHpText;
    [SerializeField] private TMP_Text chaDmgText;
    [SerializeField] private TMP_Text chaDfsText;
    //[SerializeField] private TMP_Text chaSkillText;
    [SerializeField] private Slider chaHpBar;

    public void SetSliderHpValue(float baseHp)
    {
        chaHpBar.maxValue = baseHp;
        chaHpBar.value = baseHp;
    }

    public void UpdateUI(CharacterData characterData, float hp)
    {
        chaNameText.text = characterData.characterSO.chaName;
        chaHpText.text = hp.ToString();
        chaDmgText.text = characterData.chaDmg.ToString();
        chaDfsText.text = characterData.chaDfs.ToString();
        chaHpBar.value = Mathf.Clamp(hp, 0, chaHpBar.maxValue);
    }
}

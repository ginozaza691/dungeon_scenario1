using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterStatView : MonoBehaviour, IChaSwitchByKey
{
    [SerializeField] private TMP_Text chaHpText;
    [SerializeField] private TMP_Text chaDmgText;
    [SerializeField] private TMP_Text chaDfsText;
    //[SerializeField] private TMP_Text chaSkillText;

    public Action<int> OnChaSwitch;


    private void Update()
    {
        
    }

    public void UpdateUI(CharacterData characterData)
    {

    }

    public void SwitchPlayerByKey()
    {
        throw new System.NotImplementedException();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatPresenter : MonoBehaviour
{
    public static CharacterStatPresenter Instance;
    [SerializeField] private float baseHp;
    private CharacterStatModel characterStatModel;
    [SerializeField] private CharacterStatView characterStatView;

    private void Start()
    {
        
    }

    private void BindEventAndMethod()
    {

    }

    public void HpChange(float volume, bool isDecrease)
    {

    }
    public void DamageChange(float volume, bool isDecrease)
    {

    }
    public void DefenseChange(float volume, bool isDecrease)
    {

    }
    //public void SkillChange(ChaSkill skill)
    //{

    //}
    private void OnStatChangeHandler()
    {

    }

    private void OnPlayerDieHandler()
    {

    }

    private void OnChaSwitchHandler(int characterId)
    {

    }

    
}

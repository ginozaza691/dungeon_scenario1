using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatPresenter : MonoBehaviour
{
    [SerializeField] private float baseHp;
    private CharacterStatModel characterStatModel; //Model
    [SerializeField] private CharacterStatView characterStatView; //View
    [SerializeField] private ActiveCharacterSO activeCharacterSO;

    private void Awake()
    {
        characterStatModel = new();

        //Model Event
        characterStatModel.OnStatChange += OnStatChangeHandler;
        characterStatModel.OnPlayerDie += OnPlayerDieHandler;

        //Set Value of Hp Slider in View and Model
        characterStatModel.SetUpHp(baseHp);
        characterStatView.SetSliderHpValue(baseHp);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            HpChange(1, true);
        }   
    }

    private void OnDestroy()
    {
        //Model Event
        characterStatModel.OnStatChange -= OnStatChangeHandler;
        characterStatModel.OnPlayerDie -= OnPlayerDieHandler;
    }

    public void AssignBaseStat(CharacterSO character, GameObject spawnedModel)
    {
        Debug.Log("Start Assign Stat");

        ICommand assignBStatCommand = new AssignBaseStatCommand(characterStatModel, activeCharacterSO, character, spawnedModel);
        assignBStatCommand.Execute();
    }

    public void SetSelectedCharacter(int chaIndex)
    {
        characterStatModel.SetSelectedCharacter(chaIndex);
    }

    public void HpChange(float volume, bool isDecrease)
    {
        ICommand hpChangeCommand = new HpChangeCommand(characterStatModel, volume, isDecrease);
        hpChangeCommand.Execute();
    }
    public void DamageChange(float volume, bool isDecrease)
    {
        ICommand damageChangeCommand = new DamageChangeCommand(characterStatModel,
                                                               activeCharacterSO,
                                                               volume,
                                                               isDecrease);
        damageChangeCommand.Execute();
    }
    public void DefenseChange(float volume, bool isDecrease)
    {
        ICommand defenseChangeCommand = new DefenseChangeCommand(characterStatModel,
                                                                 activeCharacterSO,
                                                                 volume,
                                                                 isDecrease);
        defenseChangeCommand.Execute();
    }

    public void WeaponChange(WeaponSO weapon)
    {
        ICommand weaponChangeCommand = new WeaponChangeCommand(characterStatModel,
                                                               activeCharacterSO,
                                                               weapon);
        weaponChangeCommand.Execute();
    }

    public void ArmorChange(ArmorSO armor)
    {
        ICommand armorChangeCommand = new ArmorChangeCommand(characterStatModel,
                                                             activeCharacterSO,
                                                             armor);
        armorChangeCommand.Execute();
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}

    public void LoadNewCharacterData()
    {
        ICommand loadNewDataCommand = new LoadNewCharacterDataCommand(characterStatModel,
                                                                      characterStatView,
                                                                      activeCharacterSO);
        loadNewDataCommand.Execute();
    }

    private void OnStatChangeHandler()
    {
        characterStatView.UpdateUI(characterStatModel.GetDataOfCurrentCharacter(activeCharacterSO),
                                   characterStatModel.currentHp);
    }

    private void OnPlayerDieHandler()
    {
        //Do something when player is dead (hp <= 0)
    }
}

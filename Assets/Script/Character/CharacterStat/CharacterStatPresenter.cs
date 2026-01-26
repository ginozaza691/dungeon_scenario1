using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatPresenter : MonoBehaviour
{
    public static CharacterStatPresenter Instance;
    [SerializeField] private float baseHp;
    [SerializeField] public CharacterStatModel characterStatModel; //Model
    [SerializeField] private CharacterStatView characterStatView; //View

    [SerializeField] public CharacterSO[] characters;
    [SerializeField] private Transform centerSpawnPoint;

    private void Start()
    {
        Instance = this;

        //Define the number of character and its base hp
        characterStatModel = new(baseHp, characters);

        BindEventAndMethod();

        //Spawn Chatacter
        characterStatModel.SpawnPlayer(centerSpawnPoint.position);

        //Pan Camera to the main character
        characterStatModel.SwitchCharacter(characterStatModel.currentCha);
    }

    private void BindEventAndMethod()
    {
        //Model Event
        characterStatModel.OnCharacterSpawn += OnCharacterSpawnHandler;
        characterStatModel.OnStatChange += OnStatChangeHandler;
        characterStatModel.OnPlayerDie += OnPlayerDieHandler;

        //View Event
        characterStatView.OnChaSwitch += OnChaSwitchHandler;
        characterStatView.OnNewChaInstantiate += OnNewChaInstantiateHandler;
    }

    public void HpChange(float volume, bool isDecrease)
    {
        //Check if the hp of player below than zero
        if (characterStatModel.IsPlayerDie() == true) return;

        //Tell Model to change the hp
        characterStatModel.HpChange(volume, isDecrease);

    }
    public void DamageChange(float volume, bool isDecrease)
    {
        //Check if the hp of player below than zero
        if (characterStatModel.IsPlayerDie() == true) return;

        //Tell the model to change damage
        characterStatModel.DamageChange(volume, isDecrease);
    }
    public void DefenseChange(float volume, bool isDecrease)
    {
        //Check if the hp of player below than zero
        if (characterStatModel.IsPlayerDie() == true) return;

        //Tell The Model to change defense
        characterStatModel.DefenseChange(volume, isDecrease);
    }

    //public void SkillChange(ChaSkill skill)
    //{

    //}

    private void OnStatChangeHandler()
    {
        characterStatView.UpdateUI(characterStatModel.GetDataOfCurrentCharacter(),
                                   characterStatModel.currentHp);
    }

    private void OnPlayerDieHandler()
    {
        //Do something when player is dead (hp <= 0)
    }

    private void OnChaSwitchHandler(int characterId)
    {
        Vector2 newCamPos = characterStatModel.SwitchCharacter(characterId);
        characterStatView.PanCamToCharacter(newCamPos);
    }

    private void OnCharacterSpawnHandler(GameObject character, Vector2 positionToSpawn, int chaId)
    {
        characterStatView.SpawnCharacterModel(character, positionToSpawn, chaId);
    }

    private void OnNewChaInstantiateHandler(GameObject character, int chaId)
    {
        //Tell the model to add new character instantiate
        characterStatModel.AssignNewChaInstantiate(character, chaId);
    }
}

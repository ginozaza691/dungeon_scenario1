using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnPresenter : MonoBehaviour
{
    [SerializeField] private CharacterSO[] characters;
    [SerializeField] private Transform spawnPoint;
    private CharacterSpawnModel characterSpawnModel;
    [SerializeField] private CharacterSpawnView characterSpawnView;

    public Action<CharacterSO, GameObject> OnCharacterStatAssignRequest;
    public Action OnSelectFirstCharacterRequest;

    private void Start()
    {
        characterSpawnModel = new CharacterSpawnModel(characters);

        //Model Event
        characterSpawnModel.OnCharacterSpawn += OnCharacterSpawnHandler;
        characterSpawnModel.OnAllFinishSpawn += OnAllFinishSpawnHandler;

        //View Event
        characterSpawnView.OnNewCharacterSpawn += OnNewCharacterSpawnHandler;

        //Tell Model to start spawn character
        characterSpawnModel.StartSpawnCharacter(spawnPoint);
    }

    private void OnDestroy()
    {
        //Model Event
        characterSpawnModel.OnCharacterSpawn -= OnCharacterSpawnHandler;
        characterSpawnModel.OnAllFinishSpawn -= OnAllFinishSpawnHandler;

        //View Event
        characterSpawnView.OnNewCharacterSpawn -= OnNewCharacterSpawnHandler;
    }

    public void OnCharacterSpawnHandler(CharacterSO character, Vector2 positionToSpawn)
    {
        //Tell View to spawn character model into a scene
        characterSpawnView.SpawnCharacter(character, positionToSpawn);
    }

    public void OnAllFinishSpawnHandler()
    {
        //Tell Mediator to communicate with CharacterSwitchPresenter to start select character
        OnSelectFirstCharacterRequest?.Invoke();
    }

    public void OnNewCharacterSpawnHandler(CharacterSO character, GameObject spawnedCha)
    {
        OnCharacterStatAssignRequest?.Invoke(character, spawnedCha);
    }
}

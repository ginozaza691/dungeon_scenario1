using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnPresenter : IDisposable
{
    private CharacterSpawnModel characterSpawnModel;
    [SerializeField] private CharacterSpawnView characterSpawnView;

    public Action<CharacterSO, GameObject> OnCharacterStatAssignRequest;
    public Action OnSelectFirstCharacterRequest;
    public Action OnLoadSaveCharacterDataRequest;

    public CharacterSpawnPresenter(CharacterSpawnModel model, CharacterSpawnView view)
    {
        characterSpawnModel = model;
        characterSpawnView = view;
    }

    public void SetupEvent()
    {
        //Model Event
        characterSpawnModel.OnCharacterSpawn += OnCharacterSpawnHandler;
        characterSpawnModel.OnAllFinishSpawn += OnAllFinishSpawnHandler;

        //View Event
        characterSpawnView.OnNewCharacterSpawn += OnNewCharacterSpawnHandler;
    }

    public void Dispose()
    {
        //Model Event
        characterSpawnModel.OnCharacterSpawn -= OnCharacterSpawnHandler;
        characterSpawnModel.OnAllFinishSpawn -= OnAllFinishSpawnHandler;

        //View Event
        characterSpawnView.OnNewCharacterSpawn -= OnNewCharacterSpawnHandler;
    }

    public void StartSpawnCharacter()
    {
        characterSpawnModel.StartSpawnCharacter();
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

    public void OnLoadSaveCharacter()
    {
        OnLoadSaveCharacterDataRequest?.Invoke();
    }
}

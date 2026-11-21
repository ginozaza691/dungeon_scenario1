using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnFactory : MonoBehaviour, IFactory
{
    private CharacterSpawnModel model;
    [SerializeField] private CharacterSpawnView view;
    public CharacterSpawnPresenter Presenter { get; private set;}

    [HideInInspector] public CharacterSO[] AllCharacterToSpawn { get; set; }
    [SerializeField] private CharacterSO defaultCharacter;
    [SerializeField] private CharacterDatabase characterDatabase;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform dummySpawnPoint;

    public void InstantiateFactory()
    {
        SetupModel();
        SetupPresenter();
    }

    private void OnDestroy()
    {
        Presenter?.Dispose();
    }

    public void SetupModel(/*bool isThisHQ*/)
    {
        bool isThisHQ = GameStateManager.Instance.isThisHQ;
        SelectedCharacterData selectedCharacterData = SaveManager.Instance.LoadManagement<SelectedCharacterData>("SelectedCharacterData");
        CharacterSO[] allCharacter = null;
        if( selectedCharacterData != null)
        {
            for (int i = 0; i < selectedCharacterData.selectedCharacters.Length; i++)
            {
                allCharacter[i] = selectedCharacterData.selectedCharacters[i].characterSO;
            }
        }

        if (isThisHQ == true)
        {
            model = new CharacterSpawnModel(characterDatabase, defaultCharacter, spawnPoint, dummySpawnPoint, isThisHQ); 
        }

        else
        {
            model = new CharacterSpawnModel(allCharacter, defaultCharacter, spawnPoint, isThisHQ);
        }
    }

    public void SetupPresenter()
    {
        Presenter = new CharacterSpawnPresenter(model, view);
        Presenter.SetupEvent();
    }
}

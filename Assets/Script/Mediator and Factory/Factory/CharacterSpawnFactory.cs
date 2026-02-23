using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnFactory : MonoBehaviour
{
    private CharacterSpawnModel model;
    [SerializeField] private CharacterSpawnView view;
    public CharacterSpawnPresenter Presenter { get; private set;}

    [HideInInspector] public CharacterSO[] AllCharacterToSpawn { get; set; }
    [SerializeField] private CharacterSO defaultCharacter;
    [SerializeField] private CharacterDatabase characterDatabase;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform dummySpawnPoint;

    private void Start()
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

        if(isThisHQ == true)
        {
            model = new CharacterSpawnModel(characterDatabase, defaultCharacter, spawnPoint, dummySpawnPoint, isThisHQ); 
        }

        else
        {
            model = new CharacterSpawnModel(AllCharacterToSpawn, defaultCharacter, spawnPoint, isThisHQ);
        }
    }

    public void SetupPresenter()
    {
        Presenter = new CharacterSpawnPresenter(model, view);
        Presenter.SetupEvent();
        Presenter.OnLoadSaveCharacter();
        //Presenter.StartSpawnCharacter();
    }
}

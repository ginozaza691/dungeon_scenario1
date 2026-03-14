using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class CharacterMediator : MonoBehaviour
{
    public static CharacterMediator Instance { get; private set;}

    [SerializeField] private EquipmentFactory equipmentFactory;
    [SerializeField] private CharacterStatFactory characterStatFactory;
    [SerializeField] private CharacterSpawnFactory characterSpawnFactory;
    [SerializeField] private CharacterSwitchFactory characterSwitchFactory;
    [SerializeField] private SelectCharacterFactory selectCharacterFactory;

    private void Awake()
    {
        Instance = this;
    }

    public void SetupEvent()
    {
        #region Character Stat Event
        characterStatFactory.OnRetrieveSaveCharacterFromJsonRequest += HandleRetrieveSaveCharacterDataRequest;
        characterStatFactory.Presenter.OnLoadEquipmentRequest += HandleLoadEquipmentRequest;
        #endregion

        #region Character Spawn Event
        characterSpawnFactory.Presenter.OnCharacterStatAssignRequest += HandleCharacterStatAssignRequest;
        characterSpawnFactory.Presenter.OnSelectFirstCharacterRequest += HandleSelectFirstCharacterRequest;
        characterSpawnFactory.Presenter.StartSpawnCharacter();
        #endregion

        #region Character Switch Event
        characterSwitchFactory.Presenter.OnCharacterSwitchRequest += HandleCharacterSwitchRequest;
        #endregion

        #region Select Character Event
        selectCharacterFactory.OnGetLevelProgressionRequest += HandleGetLevelProgressionRequest;
        selectCharacterFactory.Presenter.OnShowCharacterStatRequest += HandleOnShowCharacterStatRequest;
        #endregion
    }

    public void InstantiateFactory()
    {
        characterStatFactory.InstantiateFactory();
        characterSpawnFactory.InstantiateFactory();
        characterSwitchFactory.InstantiateFactory();
        selectCharacterFactory.InstantiateFactory();
    }

    private void OnDestroy()
    {
        #region Character Stat Event
        characterStatFactory.OnRetrieveSaveCharacterFromJsonRequest -= HandleRetrieveSaveCharacterDataRequest;
        #endregion

        #region Character Spawn Event
        characterSpawnFactory.Presenter.OnCharacterStatAssignRequest -= HandleCharacterStatAssignRequest;
        characterSpawnFactory.Presenter.OnSelectFirstCharacterRequest -= HandleSelectFirstCharacterRequest;
        #endregion

        #region Character Switch Event
        characterSwitchFactory.Presenter.OnCharacterSwitchRequest -= HandleCharacterSwitchRequest;
        #endregion

        #region Select Character Event
        selectCharacterFactory.OnGetLevelProgressionRequest -= HandleGetLevelProgressionRequest;
        selectCharacterFactory.Presenter.OnShowCharacterStatRequest -= HandleOnShowCharacterStatRequest;
        #endregion
    }

    #region Character Stat Handle Logic
    private CharacterData[] HandleRetrieveSaveCharacterDataRequest()
    {
        SelectedCharacterData selectedCharacterData = SaveManager.Instance.LoadManagement<SelectedCharacterData>("SelectedCharacterLoad");
        CharacterData[] data = selectedCharacterData.selectedCharacters;
        return data;
    }

    private void HandleLoadEquipmentRequest(WeaponSO weapon, ArmorSO armor)
    {
        if (equipmentFactory == null) return;
        equipmentFactory.Presenter.LoadNewEquipment(weapon, armor);
    }
    #endregion

    #region Character Spawn Handle Logic
    private void HandleCharacterStatAssignRequest(CharacterSO characterSO, GameObject spawnModel)
    {
        if (characterStatFactory == null) return;

        //Tell CharacterStatPresenter save the spawned character
        characterStatFactory.Presenter.AssignBaseStat(characterSO, spawnModel);
    }

    private void HandleSelectFirstCharacterRequest()
    {
        if (characterSwitchFactory == null) return;
        
        //Tell CharacterSwitchPresenter switch camera to the first character
        characterSwitchFactory.Presenter.SwitchToFirstCharacterWhenStartGame();
        characterStatFactory.Presenter.SetSelectedCharacter();
    }

    private void HandleLoadSaveCharacterDataRequest()
    {
        SelectedCharacterData selectedCharacterData = SaveManager.Instance.LoadManagement<SelectedCharacterData>("SelectedCharacterLoad");
        CharacterSO[] allCharacter = null;
        for(int i = 0; i < selectedCharacterData.selectedCharacters.Length; i++)
        {
            allCharacter[i] = selectedCharacterData.selectedCharacters[i].characterSO;
        }
        characterSpawnFactory.AllCharacterToSpawn = allCharacter;
    }
    #endregion

    #region Character Switch Handle Logic
    private void HandleCharacterSwitchRequest()
    {
        if (characterStatFactory == null) return;
        characterStatFactory.Presenter.SetSelectedCharacter();
    }

    #endregion

    #region Select Character Handle Logic
    private string HandleGetLevelProgressionRequest()
    {
        GameProgressData gameProgressData = SaveManager.Instance.LoadManagement<GameProgressData>("GameProgressLoad");
        string data = gameProgressData.level;
        return data;
    }

    private void HandleOnShowCharacterStatRequest(string characterId)
    {
        if(characterStatFactory == null) return;
        characterStatFactory.Presenter.ShowSelectCharacterStat(characterId);
    }
    #endregion
}

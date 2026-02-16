using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMediator : MonoBehaviour
{
    [SerializeField] private CharacterStatFactory characterStatFactory;
    [SerializeField] private CharacterSpawnFactory characterSpawnFactory;
    [SerializeField] private CharacterSwitchFactory characterSwitchFactory;
    [SerializeField] private SelectCharacterFactory selectCharacterFactory;

    private void Start()
    {
        #region Character Stat Event
        characterStatFactory.OnRetrieveSaveCharacterFromJsonRequest += HandleRetrieveSaveCharacterDataRequest;
        #endregion

        #region Character Spawn Event
        characterSpawnFactory.Presenter.OnCharacterStatAssignRequest += HandleCharacterStatAssignRequest;
        characterSpawnFactory.Presenter.OnSelectFirstCharacterRequest += HandleSelectFirstCharacterRequest;
        characterSpawnFactory.Presenter.OnLoadSaveCharacterDataRequest += HandleLoadSaveCharacterDataRequest;
        #endregion

        #region Character Switch Event
        characterSwitchFactory.Presenter.OnCharacterSwitchRequest += HandleCharacterSwitchRequest;
        #endregion

        #region Select Character Event
        selectCharacterFactory.OnGetLevelProgressionRequest += HandleGetLevelProgressionRequest;
        selectCharacterFactory.Presenter.OnShowCharacterStatRequest += HandleOnShowCharacterStatRequest;
        #endregion
    }

    private void OnDestroy()
    {
        #region Character Stat Event
        characterStatFactory.OnRetrieveSaveCharacterFromJsonRequest -= HandleRetrieveSaveCharacterDataRequest;
        #endregion

        #region Character Spawn Event
        characterSpawnFactory.Presenter.OnCharacterStatAssignRequest -= HandleCharacterStatAssignRequest;
        characterSpawnFactory.Presenter.OnSelectFirstCharacterRequest -= HandleSelectFirstCharacterRequest;
        characterSpawnFactory.Presenter.OnLoadSaveCharacterDataRequest -= HandleLoadSaveCharacterDataRequest;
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
        CharacterData[] data = null;
        return data;
    }
    #endregion

    #region Character Spawn Handle Logic
    private void HandleCharacterStatAssignRequest(CharacterSO characterSO, GameObject spawnModel)
    {

    }

    private void HandleSelectFirstCharacterRequest()
    {

    }

    private void HandleLoadSaveCharacterDataRequest()
    {

    }
    #endregion

    #region Character Switch Handle Logic
    private void HandleCharacterSwitchRequest()
    {

    }

    #endregion

    #region Select Character Handle Logic
    private string HandleGetLevelProgressionRequest()
    {
        return null;
    }

    private void HandleOnShowCharacterStatRequest(string characterId)
    {

    }
    #endregion
}

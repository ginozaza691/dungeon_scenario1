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
        
    }

    private void OnDestroy()
    {
        
    }

    private void HandleCharacterStatAssignRequest(CharacterSO characterSO, GameObject spawnModel)
    {

    }

    private void HandleSelectFirstCharacterRequest()
    {

    }

    private void HandleCharacterSwitchRequest()
    {

    }

    private void HandleLoadSaveCharacterDataRequest()
    {

    }

    private void HandleRetrieveSaveCharacterDataRequest()
    {

    }

    private string HandleGetLevelProgressionRequest()
    {
        return null;
    }

    private void HandleOnShowCharacterStatRequest()
    {

    }
}

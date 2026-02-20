using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStatMediator : MonoBehaviour
{
    [SerializeField] private InventoryFactory inventoryFactory;
    [SerializeField] private CharacterSpawnFactory characterSpawnFactory;

    private void Start()
    {
        #region Game State Manager Event
        GameStateManager.Instance.OnGameStartRequest += HandelGameStartRequest;
        GameStateManager.Instance.OnGameVictoryRequest += HandleGameVictoryRequest;
        GameStateManager.Instance.OnGameOverRequest += HandleGameOverRequest;
        GameStateManager.Instance.OnGameExitFromHQRequest += HandleGameExitFromHQRequest;
        #endregion
    }

    private void OnDestroy()
    {
        #region Game State Manager Event
        GameStateManager.Instance.OnGameStartRequest -= HandelGameStartRequest;
        GameStateManager.Instance.OnGameVictoryRequest -= HandleGameVictoryRequest;
        GameStateManager.Instance.OnGameOverRequest -= HandleGameOverRequest;
        GameStateManager.Instance.OnGameExitFromHQRequest -= HandleGameExitFromHQRequest;
        #endregion
    }

    private void HandelGameStartRequest(bool isThisHQ)
    {
        if (inventoryFactory == null) return;

        //Instantiate Inventory
        inventoryFactory.SetupModel();
        inventoryFactory.SetupView();
        inventoryFactory.SetupPresenter();

        //Instantiate Character Spawn
        characterSpawnFactory.SetupModel(isThisHQ);
        characterSpawnFactory.SetupPresenter();
    }

    private void HandleGameVictoryRequest()
    {

    }

    private void HandleGameOverRequest()
    {

    }

    private void HandleGameExitFromHQRequest()
    {

    }
}

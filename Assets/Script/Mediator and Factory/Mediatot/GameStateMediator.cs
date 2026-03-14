using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class GameStateMediator : MonoBehaviour
{
    public static GameStateMediator Instance { get; private set;}

    private void Awake()
    {
        Instance = this;
    }

    public void SetupEvent()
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
        //Set up the Inventory and Character when the game is start

        Debug.Log("Game has started");
        InventoryMediator.Instance.InstantiateFactory();
        CharacterMediator.Instance.InstantiateFactory();
        InventoryMediator.Instance.SetupEvent();
        CharacterMediator.Instance.SetupEvent();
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

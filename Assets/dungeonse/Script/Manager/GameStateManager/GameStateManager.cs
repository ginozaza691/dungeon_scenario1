using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    Start, Playing, Victory, GameOver, Pause, ExitFromHQ
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    public bool isThisHQ;
    private GameState currentState;

    public Action<bool> OnGameStartRequest;
    public Action OnGameVictoryRequest;
    public Action OnGameOverRequest;
    public Action OnGamePauseRequest;
    public Action OnGameExitFromHQRequest;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameStateMediator.Instance.SetupEvent();
        SetState(GameState.Start);
    }

    public void SetState(GameState newState)
    {
        currentState = newState;
        HandleStateLogic(currentState);
    }

    public void HandleStateLogic(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Start:
                OnGameStartRequest?.Invoke(isThisHQ);
                break;

            case GameState.Playing:
                break;

            case GameState.Victory:
                OnGameVictoryRequest.Invoke();
                break;

            case GameState.GameOver:
                OnGameOverRequest?.Invoke();
                break;

            case GameState.Pause:
                OnGamePauseRequest?.Invoke();
                break;

            case GameState.ExitFromHQ:
                OnGameExitFromHQRequest?.Invoke();
                break;

            default:
                Debug.Log($"No Match Game State, state : {gameState}");
                break;
        }
    }
}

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
    private bool isThisHQ;
    private GameState currentState;

    public Action<bool> OnGameStartRequest;
    public Action OnGameVictoryRequest;
    public Action OnGameOverRequest;
    public Action OnGamePauseRequest;
    public Action OnGameExitFromHQRequest;

    private void Awake()
    {
        
    }

    public void SetState(GameState newState)
    {

    }

    public void HandleStateLogic(GameState gameState)
    {

    }

}

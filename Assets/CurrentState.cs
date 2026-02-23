using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BotPlayerState
{
    Idle,
    ready,
    moving,
    attacking
}

public class CurrentState : MonoBehaviour
{
    [SerializeField] BotPlayerState botPlayerState;
    public GameObject Target;
    CurrentState currentState;
    void Start()
    {
        currentState = GetComponent<CurrentState>();
    }
    void Update()
    {
        Target = currentState.Target;
        if (Target)
        {
            botPlayerState = BotPlayerState.ready;
        }
        switch (botPlayerState)
        { 
            default:
            case BotPlayerState.Idle:
            break;
            case BotPlayerState.ready:
            break;
            case BotPlayerState.moving: 
            break;
            case BotPlayerState.attacking:
            break;
           
        }
    }
}

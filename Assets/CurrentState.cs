using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public enum BotPlayerState
{
    Idle,
    ready,
    moving,
    attacking,
    playingcharecter
}

public class CurrentState : MonoBehaviour
{
   [SerializeField] AIPath aIPath;
   [SerializeField] playerAutoplay playerAutoplay;
   [SerializeField] PlayerMovement playerMovement;
    ABPath ai;
    [SerializeField] public BotPlayerState botPlayerState;
    public GameObject Target;
    [SerializeField] TargetFinder TargetFinder;
    void Update()
    {
        Target = TargetFinder.Target;
        if (Target && playerAutoplay.AttackRange < Target.transform.position.x - playerAutoplay.rb.position.x)
        {
            botPlayerState = BotPlayerState.moving;
        }
        else if(Target&&playerAutoplay.AttackRange >= Target.transform.position.x - playerAutoplay.rb.position.x)
        {
            botPlayerState = BotPlayerState.attacking;
        }
        else
        {
            botPlayerState = BotPlayerState.Idle;
        }
        
        switch (botPlayerState)
        { 
            default:
            case BotPlayerState.Idle:
            break;
            case BotPlayerState.moving:
            break;
            case BotPlayerState.attacking:
            break;
            case BotPlayerState.playingcharecter:
            break;
           
        }
    }
    public void ChangeState(BotPlayerState newState)
{
    botPlayerState = newState;
}
}

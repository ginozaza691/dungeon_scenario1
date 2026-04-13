using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;

public enum BotPlayerState
{
    Idle,
    ready,
    moving,
    attacking,
    playingcharecter
}
public enum skillState
{
    cooldown,
    ready
}

public class CurrentState : MonoBehaviour
{
   [SerializeField] AIPath aIPath;
   [SerializeField] playerAutoplay playerAutoplay;
   [SerializeField] PlayerMovement playerMovement;
 public BotPlayerState botPlayerState;
    public skillState skillState;
    public GameObject Target;
    [SerializeField] TargetFinder TargetFinder;
    void Update()
    {
    //AutoplayerState
        Target = TargetFinder.Target;
    if (playerAutoplay.isLeader)
    {
        botPlayerState = BotPlayerState.playingcharecter;
            Debug.Log($"{transform.name} State = {botPlayerState}");
        return;
    }
    if (Target != null)
    {
        float distance = Mathf.Abs(Target.transform.position.x - playerAutoplay.rb.position.x);

        if (distance > playerAutoplay.AttackRange)
            botPlayerState = BotPlayerState.moving;
        else
            botPlayerState = BotPlayerState.attacking;
    }
    else
    {
        botPlayerState = BotPlayerState.Idle;
    }
    //skillState
    
    }
    public void ChangeState(BotPlayerState newState)
{
    botPlayerState = newState;
}
public void ChangeSkillState(skillState newState)
{
    skillState = newState;
}
}

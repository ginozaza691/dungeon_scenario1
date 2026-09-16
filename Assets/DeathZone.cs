using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    
 private void OnTriggerEnter2D(Collider2D collision)
{
    playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
    level1_1State level1_1State_2 = GetComponent<level1_1State>();
    if (collision.TryGetComponent(out playerAutoplay playerAutoplay_))
    {
        if(collision.tag == "Player" && !playerAutoplay_.isLeader){
        Transform leader = playerSwich.CurrentLeader;
        if (leader != null) playerAutoplay_.TeleportToTarget(leader.position);
        }
        else if(playerAutoplay_.isLeader)
        {
            level1_1State_2.setlevel1_1State(level1_1State_.End);
            level2State.Instance.End();
            level3State.Instance.End();
            level4.Instance.End();
        }
    }
}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
 private void OnTriggerEnter2D(Collider2D collision)
{
    playerSwich playerSwich = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
    if (collision.TryGetComponent<playerAutoplay>(out playerAutoplay playerAutoplay_))
    {
        if(collision.tag == "Player" && !playerAutoplay_.isLeader){
        Transform leader = playerSwich.CurrentLeader;
        if (leader != null) playerAutoplay_.TeleportToTarget(leader.position);
        }
    }
}
}

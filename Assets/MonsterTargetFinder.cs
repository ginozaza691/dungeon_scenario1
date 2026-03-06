using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class MonsterTargetFinder : MonoBehaviour
{
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    public Transform gfx;
    public String Tag = "Player";
    private EnemyFollowPlayer enemyFollowPlayer;
    playerAutoplay playerAutoplay;
    [SerializeField]AIDestinationSetter aIDestinationSetter;

        private void Start() 
    {
        gfx = GetComponent<Transform>();
        playerAutoplay = GetComponent<playerAutoplay>();
        radius = enemyFollowPlayer.lineofsite;
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
        
    }
    void Update()
    {Collider2D hit = Physics2D.OverlapCircle(gfx.position,radius,entityLayer);
if (hit != null && hit.CompareTag(Tag))
{
    Target = hit.gameObject;
    aIDestinationSetter.target = Target.transform;
}
else if(hit == null)
{
    Target = null;
    aIDestinationSetter.target = null;
}
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(gfx.position,radius);
    }

}

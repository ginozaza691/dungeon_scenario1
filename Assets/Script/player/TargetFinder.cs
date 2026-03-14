using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TargetFinder : MonoBehaviour
{
    public bool Callback;
    public GameObject Target;
    public float radius;
    [SerializeField]LayerMask entityLayer;
    public Transform gfx;
    public String Tag = "Enemy";
    playerAutoplay playerAutoplay;
    [SerializeField]AIDestinationSetter aIDestinationSetter;

        private void Start() 
    {
        gfx = GetComponent<Transform>();
        playerAutoplay = GetComponent<playerAutoplay>();
        radius = playerAutoplay.lineofsite;
        aIDestinationSetter = GetComponent<AIDestinationSetter>();
        
    }
    void Update()
{
        if (playerAutoplay.outOfRange())
        {
            ClearCurrentTarget();
        }
    if (Input.GetKeyDown(KeyCode.F))
    {
        Callback = !Callback;

        if (Callback)
        {
            ClearCurrentTarget();
        }
    }


    if (Callback || playerAutoplay.isLeader)
    {
        return; 
    }


    if (Target == null)
    {
        FindNewTarget();
    }
}


private void ClearCurrentTarget()
{
    if (Target != null)
    {

        if (Target.TryGetComponent(out EnemyFollowPlayer enemy))
        {
            enemy.getTargeted = false;
        }
    }

    Target = null;
    if (aIDestinationSetter != null)
    {
        aIDestinationSetter.target = null;
    }
}


private void FindNewTarget()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(gfx.position, radius, entityLayer);

    foreach (var hit in hits)
    {
        if (!hit.CompareTag(Tag)) continue;

        if (hit.TryGetComponent(out EnemyFollowPlayer enemy))
        {
       
            if (!enemy.getTargeted)
            {
                Target = hit.gameObject;
                aIDestinationSetter.target = Target.transform;
                enemy.getTargeted = true;
                break; 
            }
        }
    }
}
}


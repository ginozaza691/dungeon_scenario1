using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartyMember : MonoBehaviour
{

    public float followSpeed = 5f;
    public float followDistance = 0.5f;

    Transform followTarget;
    bool isLeader;

    public void SetLeader(bool value)
    {
        isLeader = value;
        followTarget = null;
    }

    void Update()
    {
        if (isLeader) return;

        if (followTarget == null)
        {
            int index = PlayerManager.Instance.members.IndexOf(this);
            followTarget = PlayerManager.Instance.members[index - 1].transform;
        }

        float dist = Vector2.Distance(transform.position, followTarget.position);

        if (dist > followDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                followTarget.position,
                followSpeed * Time.deltaTime
            );
        } 
    }
}



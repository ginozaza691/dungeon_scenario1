using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{

    public static PlayerManager Instance;

    public List<PartyMember> members = new List<PartyMember>();
    public int leaderIndex = 0;

    void Awake()
    {
        Instance = this;
    }

    public PartyMember Leader => members[leaderIndex];

    public void ChangeLeader(int newIndex)
    {
        leaderIndex = newIndex;

        for (int i = 0; i < members.Count; i++)
        {
            members[i].SetLeader(i == leaderIndex);
        }
    }
}



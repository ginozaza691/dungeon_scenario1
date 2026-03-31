using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sstatic : MonoBehaviour
{
public static Sstatic Instance;
public playerSwich playerSwich_;
public float[] totalDmg = new float[4];
private void Awake() {
    Instance = this;
    
}
    void Start()
    {
        playerSwich_ = playerSwich.Instance;
    }
    public void TotalDmg(float dmg,string name)
    {
        for (int i = 0;i < TeamManager.Instance.selectedCharacterIDs.Count; i++)
        {
            if(name == playerSwich_.partyMembers[i].GetComponent<PlayerStatus>().Name)
            {
                totalDmg[i] += dmg;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "CharacterDatabase/CharacterSO)")]
public class CharacterSO : ScriptableObject
{
    public string chaId;
    public GameObject chaModel;
    public string chaName;
    public float chaBaseHp;
    public float chaBaseDmg;
    public float chaBaseDfs;
    //public ChaSkill chabaseSkill; 
}

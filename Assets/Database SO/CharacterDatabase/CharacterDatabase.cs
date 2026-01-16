using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;


[CreateAssetMenu(menuName = "CharacterDatabase/Character_Database")]
public class CharacterDatabase : MonoBehaviour
{
    public List<CharacterSO> characters = new();

    public CharacterSO FindDataFromId(ChaId chaId)
    {
        CharacterSO dataToReturn = new();
        foreach(var character in characters)
        {
            if(character.chaId == chaId)
            {
                dataToReturn = character;
                break;
            }
        }
        return dataToReturn;
    }
}

public enum ChaId
{
    Pawn1,
    Pawn2,
    Rook,
    Knight,
    Bishop,
    Queen,
    King
}

[CreateAssetMenu(menuName = "CharacterDatabase/CharacterSO")]
public class CharacterSO : ScriptableObject
{
    public ChaId chaId;
    public GameObject chaModel;
    public string chaName;
    public float chaBaseDmg;
    public float chaBaseDfs;
    //public ChaSkill chabaseSkill; 
}
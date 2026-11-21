using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatPlayers : MonoBehaviour
{
    [SerializeField] private List<StatPlayerSingle> statPlayerSingle = new();
    public static StatPlayers Instance { get; set; }

    private void Awake()
    {
      
    }

    public void UpdateHP(float damage)
    {

    }

    public void UpdateArmor(float armor)
    {

    }

    public void UpdateSkill()
    {

    }

    private void AddPlayerIntoList()
    {

    }

    public void SetSelectedPlayer(StatPlayerSingle statPlayerSingle)
    {

    }
}

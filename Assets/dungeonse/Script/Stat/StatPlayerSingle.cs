using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatPlayerSingle : MonoBehaviour
{
    private bool currentSelectedPlayer;
    public float PlayerDamage { get; set; }
    public float PlayerArmor { get; set; }
    public float PlayerSkill { get; set; }

    public bool IsPlayerSelected()
    {
        return false;
    }
}

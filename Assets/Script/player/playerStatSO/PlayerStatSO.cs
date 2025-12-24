using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu]
public class PlayerStatSO : ScriptableObject
{
public string playerName;
public float playerHP;
public float playerDamge;
public float playerDefense;
public ItemDatabaseSO playerWeaponType;
}

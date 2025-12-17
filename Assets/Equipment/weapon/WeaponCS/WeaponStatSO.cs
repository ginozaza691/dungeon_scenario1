using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Weapon
{
    Sword, Spear, Gun
}

[CreateAssetMenu]
public class WeaponStatSO : ScriptableObject
{
    public string weaponName;
    public float weaponDamage;
    public Sprite weaponSprite;
    public Weapon weaponType;
}

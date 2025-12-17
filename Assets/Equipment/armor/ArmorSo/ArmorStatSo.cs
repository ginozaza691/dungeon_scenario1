using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum armorType
{
    Armor,
}
[CreateAssetMenu]
public class ArmorStatSo : ScriptableObject
{
    public string armorName;
    public float armorDefense;
    public Sprite armorSprite;
    public armorType armorType;
    public SkillStatSO armorSkill;
}

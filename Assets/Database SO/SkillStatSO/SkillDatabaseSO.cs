using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu]
public class SkillDatabaseSO : ScriptableObject
{
   public string skillName;
   public float skillHP;
   public float skillDamge;
   public float skillDefense;
   public Animator skillAnimator;
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu]
public class SkillDatabaseSO : ScriptableObject
{
   public string skillName;
   public Sprite skillIcon;
   public GameObject skillObj;
   public bool ultimate;
}

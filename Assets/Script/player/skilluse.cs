using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class skilluse : MonoBehaviour
{
    public Transform piwpiwShootingPoint;
    public GameObject skill;
    
    public float skillRange;
    public float skillCoolDown;
    private float lastSkillTime;
        public float Yoffset;
    public float Xoffset;

    void Start()
    {
        Yoffset = skill.GetComponent<skillEffect>().Yoffset;
        Xoffset = skill.GetComponent <skillEffect>().Xoffset;
        skillRange = skill.GetComponent<skillEffect>().skillRange;
        skillCoolDown = skill.GetComponent<skillEffect>().rocketTime;
    }
public void useskill()
{
    if (skill == null) return;
    if (!CanUseSkill()) return;

    Instantiate(skill,
        new Vector3(
            piwpiwShootingPoint.position.x + Xoffset,
            piwpiwShootingPoint.position.y + Yoffset,
            piwpiwShootingPoint.position.z),
        Quaternion.identity);

    lastSkillTime = Time.time;
    
}

    public bool CanUseSkill()
{
    return Time.time >= lastSkillTime + skillCoolDown;
}
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(piwpiwShootingPoint.position,skillRange);
    }
}
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class skilluse : MonoBehaviour
{
    public playerAttack playerAttack;
    public Transform piwpiwShootingPoint;
    [Header("Skill")]
    public SkillDatabaseSO skillSo;
    public float skillRange;
    public float skillCoolDown;
    private float lastSkillTime;
    public float Yoffset;
    public float Xoffset;
    [Header("Ultimate")]
    public SkillDatabaseSO ultimate;
    public float ultimateRange;
    public float ultimateCoolDown;
    public float lastUltimateTime;
    public float YoffsetUltimate;
    public float XoffsetUltimate;
    void Start()
    {
        skillSo = playerAttack.Skill;
        Yoffset = skillSo.skillObj.GetComponent<skillEffect>().Yoffset;
        Xoffset = skillSo.skillObj.GetComponent <skillEffect>().Xoffset;
        skillRange = skillSo.skillObj.GetComponent<skillEffect>().skillRange;
        skillCoolDown = skillSo.skillObj.GetComponent<skillEffect>().rocketTime;
        lastSkillTime = -skillCoolDown;

        ultimate = playerAttack.Ultimate;
        YoffsetUltimate = ultimate.skillObj.GetComponent<skillEffect>().Yoffset;
        XoffsetUltimate = ultimate.skillObj.GetComponent <skillEffect>().Xoffset;
        ultimateRange = ultimate.skillObj.GetComponent<skillEffect>().skillRange;
        ultimateCoolDown = ultimate.skillObj.GetComponent<skillEffect>().rocketTime;
        lastUltimateTime = -ultimateCoolDown;
    }
public void useskill()
{
    if (skillSo == null) return;
    if (!CanUseSkill()) return;

    Instantiate(ultimate.skillObj,new Vector3(
            piwpiwShootingPoint.position.x + XoffsetUltimate,
            piwpiwShootingPoint.position.y + YoffsetUltimate,
            piwpiwShootingPoint.position.z),
        Quaternion.identity);

    lastUltimateTime = Time.time; 
}
public void useUltimate()
    {
        if (ultimate == null) return;
        if(!CanUseultimate()) return;
        Instantiate(skillSo.skillObj,new Vector3(
            piwpiwShootingPoint.position.x + Xoffset,
            piwpiwShootingPoint.position.y + Yoffset,
            piwpiwShootingPoint.position.z),
        Quaternion.identity);
    }
public bool CanUseultimate()
    {
        return Time.time >= lastUltimateTime + ultimateCoolDown;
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
public void skillset(SkillDatabaseSO skillSo)
    {
        this.skillSo = skillSo;
    }
}
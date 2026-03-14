using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class infoUIsc : MonoBehaviour
{
[SerializeField] playerSwich playerSwich_;
[Header("Skill")]
[SerializeField] SkillDatabaseSO skillDatabaseSO;
[SerializeField] SkillDatabaseSO ultimateSO;
[SerializeField] Image SkillFrame1;//armorskill
[SerializeField] Image SkillFrame2;//ultimate
[Header("Charecter Swich")]
[SerializeField] public Transform CurrentLeader;
void Start()
{
    playerSwich_ = GameObject.Find("playerSwitcher").GetComponent<playerSwich>();
}
void Update()
{
    skillDatabaseSO = playerSwich_.partyMembers[playerSwich_.leaderIndex].GetComponent<playerAttack>().Skill;
    ultimateSO = playerSwich_.partyMembers[playerSwich_.leaderIndex].GetComponent<playerAttack>().Ultimate;
    if(skillDatabaseSO.skillName != "None"){
    SkillFrame1.sprite = skillDatabaseSO.skillIcon;}
    else
    {
    SkillFrame1.sprite = skillDatabaseSO.skillIcon;
    SkillFrame1.sprite   
    }
    if(ultimateSO.skillName != "None")
        {
        SkillFrame2.sprite = ultimateSO.skillIcon;  
        }
    

}
}

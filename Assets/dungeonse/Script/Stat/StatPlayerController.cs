using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatPlayerController : MonoBehaviour
{
    public void StatChangeByItem(ItemDatabaseSO itemDatabase)
    {
        #region Change Stat by equip weapon
        if (itemDatabase.itemType == Itemtype.sword
            || itemDatabase.itemType == Itemtype.spear
            || itemDatabase.itemType == Itemtype.magic)
        {
            //if player equip weapon
        }
        #endregion

        #region Change Stat by equip armor
        else if (itemDatabase.itemType == Itemtype.armor)
        {

        }
        #endregion

        #region Change Stat by Consume

        #endregion
    }

    public void StatChangeByEnemy(float damage)
    {
       
    }

    public void StatChangeBySkill(SkillDatabaseSO skillDatabase)
    {

    }

    public void SwitchPlayer()
    {

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class ahhhh : MonoBehaviour
{
public float damage;
public MonsterHealthManger mhm;
public item it;
public item it1;

        void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "afrekingstonelizard")
        {
            it1.dropItem();
            it.dropItem(); 
            mhm.takingDamage(damage);
        }
    }
}

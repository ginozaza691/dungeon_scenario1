using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ahhhh : MonoBehaviour
{
public float damage;
public MonsterHealthBar afrekingstonelizard;

        void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "afrekingstonelizard")
        {
            afrekingstonelizard.takingDamage(damage);
        }
    }
}

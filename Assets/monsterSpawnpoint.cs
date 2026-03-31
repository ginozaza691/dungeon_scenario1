using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 🌟 ลบ using System.Linq; ออกได้เลยครับ

public class monsterSpawnpoint : MonoBehaviour
{
    [SerializeField] MonsterSO[] monsterSOs;
    [SerializeField] Transform spawnpoint;
    [SerializeField] Transform spawnpoint2; // 🌟 เติม n ให้แล้วครับ

    private void Start() 
    {
        // 🌟 ใช้ .Length แทน .Count() จะทำงานไวกว่าสำหรับ Array
        for (int i = 0; i < monsterSOs.Length; i++) 
        {
            // กันเหนียวเผื่อช่องไหนใน Inspector ว่างไว้ จะได้ไม่ Error
            if (monsterSOs[i] == null || monsterSOs[i].monsterModel == null) continue;

            if (i <= 2)
            {
                Instantiate(monsterSOs[i].monsterModel, spawnpoint);
            }
            else
            {
                Instantiate(monsterSOs[i].monsterModel, spawnpoint2);
            }
        }
    } 
}
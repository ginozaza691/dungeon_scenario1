using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class money : MonoBehaviour
{
    public static money Instance;
[SerializeField]private int m;
[SerializeField]TMP_Text moneyText;
private void Awake() {
    Instance = this;
}
    void Start()
    {
        m = GameSaveManager.instance.money;
        moneyText.text = m.ToString();
    }

public bool lm(int cost)
    {
        if (m >= cost)
        {
            m -= cost;
            GameSaveManager.instance.money = m;
            moneyText.text = m.ToString();

            GameSaveManager.instance.SaveGame(); 
            return true;
        }
        return false;
    }
public void gm(int cost)
    {
        m = m+cost;
        GameSaveManager.instance.money = m;
        moneyText.text = m.ToString();
        GameSaveManager.instance.SaveGame();
    }
}

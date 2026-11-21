using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatPlayerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text playerHpText;
    [SerializeField] private TMP_Text playerArmorText;
    public static StatPlayerUI Instance { get; set; }

    private void Awake()
    {
        
    }

    public void RefreshUIText()
    {

    }
}

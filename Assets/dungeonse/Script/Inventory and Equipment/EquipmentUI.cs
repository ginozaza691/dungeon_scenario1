using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private List<EquipedSlot> equipmentSlot = new();
    [SerializeField] private List<Image> itemSprite = new();
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescText;
    public static EquipmentUI Instance { get; set; }

    private void Awake()
    {
       
    }

    public void RefreshSpriteUI()
    {

    }

    public void ShowSelectItemDetail(int slotId)
    {

    }
    public void EquipItem(Sprite itemSprite)
    {
        //Equip weapon in hand
    }
}

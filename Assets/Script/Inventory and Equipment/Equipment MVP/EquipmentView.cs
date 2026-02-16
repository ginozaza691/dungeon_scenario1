using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentView : MonoBehaviour, IPointerClickHandler //Attach this script into equipment slot ui
{
    public SlotType slotType; //Manual Assign Set to Weapon or Armor, General is not allow
    public int slotIndex; //Auto Assign
    [SerializeField] private TMP_Text itemNameText; //Manual Assign
    private Button itemSprite; //Auto Assign
    [SerializeField] private TMP_Text itemDescText;//Manual Assign
    [SerializeField] private Image itemDescSprite; //Manual Assign

    public Action<int> OnViewDetail;
    public Action<int> OnUnuseItem;

    public void SetupView(int slotQty)
    {
        slotIndex = slotQty;
        itemSprite = GetComponent<Button>();
    }

    public void UpdateUISlot(ItemData2 itemData)
    {
        Image itemIcon = itemSprite.GetComponent<Image>();

        if(itemData.itemSO == null)
        {
            itemNameText.text = null;
            itemIcon.sprite = null;
            itemDescText.text = null;
            itemDescSprite.sprite = null;
        }

        else
        {
            itemNameText.text = itemData.itemSO.itemName;
            itemIcon.sprite = itemData.itemSO.itemSprite;
            itemDescText.text = itemData.itemSO.itemDesc;
            itemDescSprite.sprite = itemData.itemSO.itemSprite;
        }
    }

    public void UpdateUIWhenSelect(ItemData2 itemData)
    {
        itemNameText.text = itemData.itemSO.itemName;
        itemDescText.text = itemData.itemSO.itemDesc;
        itemDescSprite.sprite = itemData.itemSO.itemSprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Click 1 times at the slot = view item detail
        if (eventData.clickCount == 1)
        {
            OnViewDetail?.Invoke(slotIndex);
        }

        //Click 2 times at the slot = unuse item
        if (eventData.clickCount >= 2)
        {
            OnUnuseItem?.Invoke(slotIndex);
        }
    }
}

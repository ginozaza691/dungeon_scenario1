using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryView : MonoBehaviour, IPointerClickHandler
{
    public int SlotIndex { get; set; }

    [Header("UI")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemQtyText;
    [SerializeField] private Button itemSprite;
    [SerializeField] private TMP_Text itemDescText;

    public event Action<int> OnViewDetail;
    public event Action<int> OnUseItem;
    public event Action<int> OnUnuseItem;

    public void UpdateUI(ItemData2 itemData) //Update only Qty and item icon
    {
        Image itemIcon = itemSprite.GetComponent<Image>();

        itemQtyText.text = itemData.itemQty.ToString();
        itemIcon.sprite = itemData.itemSO.itemSprite;
        
    }
    public void UpdateUIWhenSelect(ItemData2 itemData) //Update only item name, and item description
    {
        itemNameText.text = itemData.itemSO.itemName;
        itemDescText.text = itemData.itemSO.itemDesc;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Click 1 times at the slot = view item detail
        if(eventData.clickCount == 1)
        {
            OnViewDetail?.Invoke(SlotIndex);
        }

        //Click 2 times at the slot = use item
        if(eventData.clickCount >= 2)
        {
            OnUseItem?.Invoke(SlotIndex);
            OnUnuseItem?.Invoke(SlotIndex);
        }
    }
}

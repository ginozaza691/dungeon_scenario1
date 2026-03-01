using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class EquipmentModel
{
    public ItemData2[] itemData;

    public Action<int> OnEquipmentChange;

    public EquipmentModel(int slotQty)
    {
        itemData = new ItemData2[slotQty];
        itemData[0].slotType = SlotType.Weapon;
        itemData[1].slotType = SlotType.Armor;
    }

    public void AddItem(ItemSO itemSO, int slotIndex)
    {
        itemData[slotIndex].itemSO = itemSO;
        itemData[slotIndex].itemQty = 1;
        OnEquipmentChange?.Invoke(slotIndex);
    }

    public void RemoveItem(int slotIndex)
    {
        
        itemData[slotIndex].itemSO = null;
        itemData[slotIndex].itemQty = 0;
        OnEquipmentChange?.Invoke(slotIndex);
    }

    public ItemData2 EquipmentSlotDetail(int slotIndex)
    {
        return itemData[slotIndex];
    }

    public int FindFreeEquipmentSlot(ItemSO itemSO)
    {
        int freeSlotIndex = -1;

        if (itemSO != null)
        { 
            for (int i = 0; i < itemData.Length; i++)
            {
                if (itemData[i].slotType == itemSO.slotType
                    && itemData[i].itemSO == null)
                {
                    freeSlotIndex = i;
                    break;
                }
            }
        }
            
        return freeSlotIndex;
    }
}

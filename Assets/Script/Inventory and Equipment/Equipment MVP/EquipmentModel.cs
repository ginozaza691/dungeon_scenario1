using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentModel
{
    public ItemData2[] itemData;

    public Action<int> OnEquipmentChange;

    public EquipmentModel(int slotQty)
    {
        itemData = new ItemData2[slotQty];
    }

    public void AddItem(ItemSO itemSO, int slotIndex)
    {
        itemData[slotIndex].itemSO = itemSO;
        OnEquipmentChange?.Invoke(slotIndex);
    }

    public void RemoveItem(int slotIndex)
    {
        
        itemData[slotIndex].itemSO = null;
        OnEquipmentChange?.Invoke(slotIndex);
    }

    public ItemData2 EquipmentSlotDetail(int slotIndex)
    {
        return itemData[slotIndex];
    }

    public int FindFreeEquipmentSlot(ItemSO itemSO)
    {
        int freeSlotIndex = -1;

        foreach(var item in itemData)
        {
            if(item.itemSO == null 
               && item.slotItemType == itemSO.slotType)
            {
                freeSlotIndex = item.slotIndex;
            }
        }

        return freeSlotIndex;
    }
}

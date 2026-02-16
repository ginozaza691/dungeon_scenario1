using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SlotType
{
    General, Weapon, Armor
}

[Serializable]
public struct ItemData2
{
    public int slotIndex; //Auto Assign
    public int itemQty;
    public SlotType slotItemType; //Assign one time at start
    public ItemSO itemSO;
}

[Serializable]
public class InventoryModel
{
    public ItemData2[] itemData;
    public event Action<int> OnInventoryChange;

    public InventoryModel(int slotQty)
    {
        itemData = new ItemData2[slotQty];
    }

    public void AddItem(ItemSO itemSO, int itemQty, int slotIndex)
    {
        itemData[slotIndex].itemQty += itemQty;
        itemData[slotIndex].itemSO = itemSO;

        OnInventoryChange?.Invoke(slotIndex);

    }
    public void RemoveItem(int slotIndex, int itemQty)
    {
        itemData[slotIndex].itemQty -= itemQty;

        //if the slot has qty = 0
        if (itemData[slotIndex].itemQty == 0)
        {
            itemData[slotIndex].itemQty = 0;
            itemData[slotIndex].itemSO = null;
        }

        OnInventoryChange?.Invoke(slotIndex);
    }
    public ItemData2 InventorySlotDetail(int slotIndex)
    {
        return itemData[slotIndex];
    }

    public int FindFreeInventorySlot(ItemSO itemSO) //return the inventory slot index
    {
        int freeSlot = -1; //if free slot = -1 means there is no empty inventory slot
        
        //1. Search for each slot
        foreach(var item in  itemData)
        {

            //2. if while searching it found empty slot, the free slot will be this
            if(item.itemSO == null)
            {
                freeSlot = item.slotIndex;
                break;
            }

            //3. if while searching, the slot is not empty but it has the same item and
            //the slot have no item qty exceed the max capacity, the free slot will be this 
            else if (item.itemQty < item.itemSO.itemMax
                    && item.itemSO == itemSO)
            {
                freeSlot = item.slotIndex;
                break;
            }
        }

        return freeSlot;
    }
}

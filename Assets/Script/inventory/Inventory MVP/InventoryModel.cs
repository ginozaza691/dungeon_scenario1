using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ItemData2
{
    public int slotIndex; //Auto Assign
    public int itemQty;
    public bool isThisEquipSlot; //Assign one time at start
    public ItemSO itemSO;
}

public class InventoryModel
{
    public ItemData2[] itemData;
    public event Action<int> OnInventoryChange;

    public InventoryModel(int slotQty)
    {
        itemData = new ItemData2[slotQty];

        //Assign weapon slot index = [slotQty Length - 2]
        itemData[slotQty - 2].isThisEquipSlot = true;

        //Assign armor slot index = [slotQty Length - 1]
        itemData[slotQty - 1].isThisEquipSlot = true;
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

    public int UseItem(int slotIndex)
    {
        int canItemEquip = -1; //-1 = Cannot equip or Consume
                               // 0 = Can Equip (but cannot consume)
                               // 1 = Can Consume (but cannot equip)
  
        // ** Checking that it is a valid item to equip **

        //if use weapon
        if (itemData[slotIndex].itemSO.itemType == Itemtype.sword)
        {
            canItemEquip = 0;
        }   

        //if use armor
        if (itemData[slotIndex].itemSO.itemType == Itemtype.armor)
        {
            canItemEquip = 0;
        }

        //if use consumable item
        if (itemData[slotIndex].itemSO.itemType == Itemtype.usable)
        {
            canItemEquip = 1;
        }

        return canItemEquip;
    }

    public bool UnuseItem(int slotIndex)
    {
        bool canItemUnequip = false;
        //Check if player select the equipment slot
        if(slotIndex == itemData.Length - 1
            || slotIndex == itemData.Length - 2) 
        {
            canItemUnequip = true;
        }
        return canItemUnequip;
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

    public int FindFreeEquipmentSlot(int selectedSlotIndex) //return the equipment slot index
    {
        int freeSlot = -1; //if free slot = -1 means there is no empty equipment slot

        //weapon slot index = [slotQty Length]
        if (itemData[itemData.Length - 2].itemSO == null
            && itemData[selectedSlotIndex].itemSO.itemType == Itemtype.sword) //Checking if the weapon slot is empty
        {
            freeSlot = itemData.Length - 2;
        }

        else if (itemData[itemData.Length - 1].itemSO == null
                && itemData[selectedSlotIndex].itemSO.itemType == Itemtype.armor)
        {
            freeSlot = itemData.Length - 1;
        }

       return freeSlot;
    }
}

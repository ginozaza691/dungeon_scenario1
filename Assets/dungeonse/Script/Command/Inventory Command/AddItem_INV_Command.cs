using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddItem_INV_Command : ICommand
{
    private InventoryModel inventoryModel;
    private ItemSO itemToAdd;
    private int quantity;

    public AddItem_INV_Command(InventoryModel inventoryModel, ItemSO itemToAdd, int quantity)
    {
        this.inventoryModel = inventoryModel;
        this.itemToAdd = itemToAdd;
        this.quantity = quantity;
    }

    public void Execute()
    {
        // Add Item into inventory

        //1. Check free slot in inventory
        //if it = -1 means there is no free slot
        int freeSlotIndex = inventoryModel.FindFreeInventorySlot(itemToAdd);

        //2. Start add item into inventory if freeSlotIndex not -1
        if (freeSlotIndex != -1)
        {
            inventoryModel.AddItem(itemToAdd, quantity, freeSlotIndex);
        }
    }
}

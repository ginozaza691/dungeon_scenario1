using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveItem_INV_Command : ICommand
{
    private InventoryModel inventoryModel;
    private int slotToRemove;
    private int quantity;

    public RemoveItem_INV_Command(InventoryModel inventoryModel, int slotToRemove, int quantity)
    {
        this.inventoryModel = inventoryModel;
        this.slotToRemove = slotToRemove;
        this.quantity = quantity;
    }

    public void Execute()
    {
        // Start Remove Item
        inventoryModel.RemoveItem(slotToRemove, quantity);
    }
}

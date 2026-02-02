using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateSelectUI_INV_Command : ICommand
{
    private InventoryModel inventoryModel;
    private InventoryView inventoryView;
    private int slotIndex;

    public UpdateSelectUI_INV_Command(InventoryModel inventoryModel, InventoryView inventoryView, int slotIndex)
    {
        this.inventoryModel = inventoryModel;
        this.inventoryView = inventoryView;
        this.slotIndex = slotIndex;
    }

    public void Execute()
    {
        //1. Get Data from the model
        ItemData2 itemData = inventoryModel.itemData[slotIndex];

        //2. Check if clicked slot has item
        if (itemData.itemSO == null) return;

        //3. Tell View to update
        inventoryView.UpdateUIWhenSelect(itemData);
    }
}

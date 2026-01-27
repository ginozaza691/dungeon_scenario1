using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateUI_INV_Command : ICommand
{
    private InventoryModel inventoryModel;
    private InventoryView inventoryView;
    private int slotToUpdate;

    public UpdateUI_INV_Command(InventoryModel inventoryModel, InventoryView inventoryView, int slotToUpdate)
    {
        this.inventoryModel = inventoryModel;
        this.inventoryView = inventoryView;
        this.slotToUpdate = slotToUpdate;
    }

    public void Execute()
    {
        //1.Get Item Data from the changed slot
        ItemData2 itemData = inventoryModel.itemData[slotToUpdate];

        //2.Tell View to update
        inventoryView.UpdateUI(itemData);
    }
}

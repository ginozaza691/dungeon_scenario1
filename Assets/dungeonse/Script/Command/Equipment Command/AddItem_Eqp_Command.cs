using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddItem_Eqp_Command : ICommand
{
    private EquipmentModel equipmentModel;
    private ItemSO itemToAdd;

    public AddItem_Eqp_Command(EquipmentModel equipmentModel, ItemSO itemToAdd)
    {
        this.equipmentModel = equipmentModel;
        this.itemToAdd = itemToAdd;
    }

    public void Execute()
    {
        int freeSlotIndex = equipmentModel.FindFreeEquipmentSlot(itemToAdd);

        if (freeSlotIndex == -1) return;
        else
        {
            //Add Item into equipment slot
            equipmentModel.AddItem(itemToAdd, freeSlotIndex);
        }
    }
}

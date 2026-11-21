using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnuseItem_Eqp_Command : ICommand
{
    private EquipmentModel equipmentModel;
    private int slotToRemove;

    public UnuseItem_Eqp_Command(EquipmentModel equipmentModel, int slotToRemove)
    {
        this.equipmentModel = equipmentModel;
        this.slotToRemove = slotToRemove;
    }

    public void Execute()
    {
        //Remove item from equipment
        equipmentModel.RemoveItem(slotToRemove);
    }
}

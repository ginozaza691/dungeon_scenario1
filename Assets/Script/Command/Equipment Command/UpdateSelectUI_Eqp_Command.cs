using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateSelectUI_Eqp_Command : ICommand
{
    private EquipmentView equipmentView;
    private ItemData2 itemData;

    public UpdateSelectUI_Eqp_Command(EquipmentView equipmentView, ItemData2 itemData)
    {
        this.equipmentView = equipmentView;
        this.itemData = itemData;
    }

    public void Execute()
    {
        equipmentView.UpdateUIWhenSelect(itemData);
    }
}

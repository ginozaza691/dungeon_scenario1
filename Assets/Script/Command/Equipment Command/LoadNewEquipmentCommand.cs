using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadNewEquipmentCommand : ICommand
{
    private EquipmentModel equipmentModel;
    private WeaponSO weaponData;
    private ArmorSO armorData;

    public LoadNewEquipmentCommand(EquipmentModel equipmentModel, WeaponSO weaponData, ArmorSO armorData)
    {
        this.equipmentModel = equipmentModel;
        this.weaponData = weaponData;
        this.armorData = armorData;
    }

    public void Execute()
    {
        equipmentModel.AddItem(weaponData, 0);
        equipmentModel.AddItem(armorData, 1);
    }
}

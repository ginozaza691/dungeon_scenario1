using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnuseItem_Eqp_Command : ICommand
{
    private EquipmentModel equipmentModel;
    private EquipmentPresenter equipmentPresenter;
    private int slotToRemove;

    public UnuseItem_Eqp_Command(EquipmentModel equipmentModel, EquipmentPresenter equipmentPresenter, int slotToRemove)
    {
        this.equipmentModel = equipmentModel;
        this.equipmentPresenter = equipmentPresenter;
        this.slotToRemove = slotToRemove;
    }

    public void Execute()
    {
            //Tell the Character Stat to update value
            //1. if the remove item is weapon
            if (equipmentModel.itemData[slotToRemove].slotItemType == SlotType.Weapon)
            {
                //Update Damage by reducing
                WeaponSO weaponSO = equipmentModel.itemData[slotToRemove].itemSO as WeaponSO;
                equipmentPresenter.OnDamageChangeRequest?.Invoke(weaponSO.damage, true);
            }

            //2. if the remove item is armor
            else if (equipmentModel.itemData[slotToRemove].slotItemType == SlotType.Armor)
            {
                //Update Armor by reducing
                ArmorSO armorSO = equipmentModel.itemData[slotToRemove].itemSO as ArmorSO;
                equipmentPresenter.OnDefenseChangeRqquest?.Invoke(armorSO.defense, true);
            }

            //Remove item from equipment
            equipmentModel.UnuseItem(slotToRemove);
    }
}

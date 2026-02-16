using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentPresenter : IDisposable
{
    public EquipmentModel equipmentModel;
    [SerializeField] private EquipmentView[] equipmentViews;

    public Action<ItemSO, int, int> OnUnuseItemRequest;
    public Action<float, bool> OnDamageChangeRequest;
    public Action<float, bool> OnDefenseChangeRequest;
    public Action<Enum> OnSkillChange;

    public EquipmentPresenter(EquipmentModel model, EquipmentView[] view)
    {
        equipmentModel = model;
        equipmentViews = view;
    }

    public void SetupEvent()
    {
        equipmentModel.OnEquipmentChange += OnEquipmentChangeHandler;

        for (int i = 0; i < equipmentViews.Length; i++)
        {
            equipmentViews[i].OnViewDetail += OnViewDetailHandler;
            equipmentViews[i].OnUnuseItem += OnUnuseItemHandler;
        }
    }

    public void Dispose()
    {
        equipmentModel.OnEquipmentChange -= OnEquipmentChangeHandler;

        for (int i = 0; i < equipmentViews.Length; i++)
        {
            equipmentViews[i].OnViewDetail -= OnViewDetailHandler;
            equipmentViews[i].OnUnuseItem -= OnUnuseItemHandler;
        }
    }

    public void AddItemEquipment(ItemSO itemSO)
    {
        ICommand useItemCommand = new AddItem_Eqp_Command(equipmentModel, itemSO);
        useItemCommand.Execute();
    }

    public void RemoveItemEquipment(int slotIndex)
    {
        ICommand unuseItemCommand = new UnuseItem_Eqp_Command(equipmentModel, slotIndex);
        unuseItemCommand.Execute();
    }

    public void LoadNewEquipment(WeaponSO weapon, ArmorSO armor)
    {
        AddItemEquipment(weapon);
        AddItemEquipment(armor);
    }

    public int IsSlotFree(ItemSO itemSO)
    {
        int freeSlot = -1;
        freeSlot = equipmentModel.FindFreeEquipmentSlot(itemSO);
        return freeSlot;
    }

    public void OnEquipmentChangeHandler(int slotIndex)
    {
        ItemData2 itemData = equipmentModel.EquipmentSlotDetail(slotIndex);

        if (itemData.itemSO == null) return;

        equipmentViews[slotIndex].UpdateUISlot(itemData);
    }   

    public void OnViewDetailHandler(int slotIndex)
    {
        ItemData2 itemData = equipmentModel.EquipmentSlotDetail(slotIndex);

        if (itemData.itemSO == null) return;

        equipmentViews[slotIndex].UpdateUIWhenSelect(itemData);
    }

    public void OnUnuseItemHandler(int slotIndex)
    {
        ItemSO itemSO = equipmentModel.itemData[slotIndex].itemSO;
        OnUnuseItemRequest?.Invoke(itemSO, slotIndex,1);
    }

   
}

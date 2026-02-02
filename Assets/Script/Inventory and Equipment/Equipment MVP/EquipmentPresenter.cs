using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentPresenter : MonoBehaviour
{
    public EquipmentModel equipmentModel;
    [SerializeField] private EquipmentView[] equipmentViews;

    public Action<ItemSO, int, int> OnUnuseItemRequest;
    public Action<float, bool> OnDamageChangeRequest;
    public Action<float, bool> OnDefenseChangeRqquest;
    public Action<Enum> OnSkillChange;

    private void Awake()
    {
        //1. Define the size of equipment slot
        equipmentModel = new EquipmentModel(equipmentViews.Length);

        //2. Start to assign slot index and slot type in view and model (slot type only assign in model because in view we manual assign)
        AssignSlotIndex();

        //3. Bind Event and Method
        equipmentModel.OnEquipmentChange += OnEquipmentChangeHandler;
        for(int i = 0; i < equipmentViews.Length; i++)
        {
            equipmentViews[i].OnViewDetail += OnViewDetailHandler;
            equipmentViews[i].OnUnuseItem += OnUnuseItemHandler;
        }
    }

    private void OnDestroy()
    {
        equipmentModel.OnEquipmentChange -= OnEquipmentChangeHandler;
        for (int i = 0; i < equipmentViews.Length; i++)
        {
            equipmentViews[i].OnViewDetail -= OnViewDetailHandler;
            equipmentViews[i].OnUnuseItem -= OnUnuseItemHandler;
        }
    }

    private void AssignSlotIndex()
    {
        for(int i = 0; i < equipmentViews.Length; i++)
        {
            equipmentModel.itemData[i].slotIndex = i; //Assign slot index in model
            equipmentModel.itemData[i].slotItemType = equipmentViews[i].slotType; //Assign slot type in model
            equipmentViews[i].slotIndex = i; //Assign slot index in view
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

    public void LoadNewCharacterEquipment(WeaponSO weapon, ArmorSO armor)
    {
        //Use command to update model
        ICommand loadNewEquipmentCommand = new LoadNewEquipmentCommand(equipmentModel, weapon, armor);
        loadNewEquipmentCommand.Execute();
    }

    public void OnEquipmentChangeHandler(int slotIndex)
    {
        ICommand updateUICommand = new UpdateUI_Eqp_Command(equipmentViews[slotIndex], equipmentModel.itemData[slotIndex]);
        updateUICommand.Execute();
    }   

    public void OnViewDetailHandler(int slotIndex)
    {
        ICommand updateSelectUICommand = new UpdateSelectUI_Eqp_Command(equipmentViews[slotIndex], equipmentModel.itemData[slotIndex]);
        updateSelectUICommand.Execute();
    }

    public void OnUnuseItemHandler(int slotIndex)
    {
        ItemSO itemSO = equipmentModel.itemData[slotIndex].itemSO;
        OnUnuseItemRequest?.Invoke(itemSO, slotIndex,1);
    }
}

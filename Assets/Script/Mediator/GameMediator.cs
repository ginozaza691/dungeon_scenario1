using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class GameMediator : MonoBehaviour
{
    [SerializeField] private InventoryPresenter inventoryPresenter;
    [SerializeField] private EquipmentPresenter equipmentPresenter;
    [SerializeField] private CharacterStatPresenter characterStatPresenter;
    [SerializeField] private CharacterSpawnPresenter characterSpawnPresenter;
    [SerializeField] private CharacterSwitchPresenter characterSwitchPresenter;

    private void Start()
    {
        #region Inventory Presenter Event

        inventoryPresenter.OnUseItemRequest += HandleUseItemLogic;

        #endregion

        #region Equipment Presenter Event

        equipmentPresenter.OnUnuseItemRequest += HandleUnuseItemLogic;
        equipmentPresenter.OnDamageChangeRequest += HandleDamageChangeLogic;
        equipmentPresenter.OnDefenseChangeRqquest += HandleDefenseChangeLogic;
        //equipmentPresenter.OnSkillChange += HandleSkillChangeLogic;

        #endregion

        #region Character Spawn Presenter Event

        characterSpawnPresenter.OnCharacterStatAssignRequest += HandleCharacterStatAssignLogic;
        characterSpawnPresenter.OnSelectFirstCharacterRequest += HandleSelectFirstCharacracterLogic;

        #endregion
    }

    private void OnDestroy()
    {
        #region Inventory Presenter Event

        inventoryPresenter.OnUseItemRequest -= HandleUseItemLogic;

        #endregion

        #region Equipment Presenter Event
        equipmentPresenter.OnUnuseItemRequest -= HandleUnuseItemLogic;
        equipmentPresenter.OnDamageChangeRequest -= HandleDamageChangeLogic;
        equipmentPresenter.OnDefenseChangeRqquest -= HandleDefenseChangeLogic;
        #endregion
    }

    #region Inventory Event Logic
    private void HandleUseItemLogic(ItemData2 itemData, int slotIndex, int itemQuantity)
    {
        if (equipmentPresenter == null) return;
       
        int freeSlot = equipmentPresenter.equipmentModel.FindFreeEquipmentSlot(itemData.itemSO);

        if (freeSlot == -1) return;
        else
        {
            equipmentPresenter.UseItem(itemData.itemSO); //Add item in equipment slot
            inventoryPresenter.RemoveItem(slotIndex, itemQuantity); //Remove item from inventory
        }
        
    }
    #endregion

    #region Equipment Event Logic
    private void HandleUnuseItemLogic(ItemSO itemSO, int slotIndex, int itemQuantity)
    {
        if (inventoryPresenter == null) return;

        int freeSlot = inventoryPresenter.inventoryModel.FindFreeInventorySlot(itemSO);

        if(freeSlot == -1) return;
        else
        {
            inventoryPresenter.AddItemIntoInventory(itemSO, itemQuantity); //Add item back into inventory
            equipmentPresenter.UnuseItem(slotIndex);
        }
    }

    private void HandleDamageChangeLogic(float amount, bool isDecrease)
    {
        if (characterStatPresenter == null) return;

        characterStatPresenter.DamageChange(amount, isDecrease);
    }

    private void HandleDefenseChangeLogic(float amount, bool isDecrease)
    {
        if (characterStatPresenter == null) return;
        
        characterStatPresenter.DefenseChange(amount, isDecrease);
    }

    //private void HandleSkillChangeLogic(Enum skil)
    //{
    //    throw new NotImplementedException();
    //}
    #endregion

    #region Character Spawn Logic
    private void HandleCharacterStatAssignLogic(CharacterSO character, GameObject spawnedCha)
    {
        if (characterStatPresenter == null) return;
        //Tell CharacterStatPresenter save the spawned character
        characterStatPresenter.AssignBaseStat(character, spawnedCha);
    }

    private void HandleSelectFirstCharacracterLogic()
    {
        if (characterSwitchPresenter == null) return;
        //Tell CharacterSwitchPresenter switch camera to the first character
        characterSwitchPresenter.SwitchToFirstCharacterWhenStartGame();
    }
    #endregion

    #region Character Switch Logic

    private void HandleCharacterSwitchLogic(int chaIndex)
    {
        if (characterStatPresenter == null) return;
        characterStatPresenter.LoadNewCharacterData();
    }

    #endregion



}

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

    private void Awake()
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

        #region Character Switch Presenter Event
        characterSwitchPresenter.OnCharacterSwitchRequest += HandleCharacterSwitchLogic;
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

        #region Character Switch Presenter Event
        characterSwitchPresenter.OnCharacterSwitchRequest -= HandleCharacterSwitchLogic;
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
            equipmentPresenter.AddItemEquipment(itemData.itemSO); //Add item in equipment slot
            inventoryPresenter.RemoveItem(slotIndex, itemQuantity); //Remove item from inventory

            //Update Stat

            //if the use item is weapon
            if (itemData.itemSO.itemType == Itemtype.sword)
            {
                WeaponSO weapon = itemData.itemSO as WeaponSO;
                characterStatPresenter.DamageChange(weapon.damage, false);

                //Save Weapon Data
                characterStatPresenter.WeaponChange(weapon);
            }

            //if use armor
            else if (itemData.itemSO.itemType == Itemtype.armor)
            {
                ArmorSO armor = itemData.itemSO as ArmorSO;
                characterStatPresenter.DefenseChange(armor.defense, false);

                //Save Weapon Data
                characterStatPresenter.ArmorChange(armor);
            }

            //if use healing item
            //else if ()
            //{
            //  
            //
            //}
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
            equipmentPresenter.RemoveItemEquipment(slotIndex);

            //Update Stat

            if(itemSO.itemType == Itemtype.sword)
            {
                WeaponSO weapon = itemSO as WeaponSO;
                characterStatPresenter.DamageChange(weapon.damage, true);

                //Remove Save Data
                characterStatPresenter.WeaponChange(null);
            }

            else if(itemSO.itemType == Itemtype.armor)
            {
                ArmorSO armor = itemSO as ArmorSO;
                characterStatPresenter.DefenseChange(armor.defense, true);

                characterStatPresenter.ArmorChange(null);
            }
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

        Debug.Log("Game Mediator Assign Stat");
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

    private void HandleCharacterSwitchLogic(int chaIndex, WeaponSO weapon, ArmorSO armor)
    {
        if (characterStatPresenter == null) return;
        characterStatPresenter.SetSelectedCharacter(chaIndex);
        characterStatPresenter.LoadNewCharacterData();
        equipmentPresenter.LoadNewCharacterEquipment(weapon, armor);
    }

    #endregion

}

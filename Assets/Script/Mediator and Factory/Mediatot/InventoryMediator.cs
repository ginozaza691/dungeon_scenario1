using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class InventoryMediator : MonoBehaviour
{
    public static InventoryMediator Instance { get; private set; }

    [SerializeField] private InventoryFactory inventoryFactory;
    [SerializeField] private EquipmentFactory equipmentFactory;
    [SerializeField] private CharacterStatFactory characterStatFactory;

    private void Awake()
    {
        Instance = this;
    }

    public void SetupEvent()
    {
        #region Inventory Event
        inventoryFactory.Presenter.OnUseItemRequest += HandleUseItemRequest;
        inventoryFactory.Presenter.OnLoadInventoryRequest += HandleLoadInventoryRequest;
        #endregion

        #region Equipment Event
        equipmentFactory.Presenter.OnUnuseItemRequest += HandleUnuseItemRequest;
        equipmentFactory.Presenter.OnDamageChangeRequest += HandleDamageChangeRequest;
        equipmentFactory.Presenter.OnDefenseChangeRequest += HandleDefenseChangeRequest;
        #endregion

        #region Character Stat Event
        characterStatFactory.Presenter.OnLoadEquipmentRequest += HandleLoadEquipmentRequest;
        #endregion
    }

    public void InstantiateFactory()
    {
        inventoryFactory.InstantiateFactory();
        equipmentFactory.InstantiateFactory();
    }

    private void OnDestroy()
    {
        #region Inventory Event
        inventoryFactory.Presenter.OnUseItemRequest -= HandleUseItemRequest;
        inventoryFactory.Presenter.OnLoadInventoryRequest -= HandleLoadInventoryRequest;

        #endregion

        #region Equipment Event
        equipmentFactory.Presenter.OnUnuseItemRequest -= HandleUnuseItemRequest;
        equipmentFactory.Presenter.OnDamageChangeRequest -= HandleDamageChangeRequest;
        equipmentFactory.Presenter.OnDefenseChangeRequest -= HandleDefenseChangeRequest;
        #endregion

        #region Character Stat Event
        characterStatFactory.Presenter.OnLoadEquipmentRequest -= HandleLoadEquipmentRequest;
        #endregion
    }

    #region Inventory Handle Request
    private void HandleUseItemRequest(ItemData2 itemData, int slotIndex, int qty)
    {
        if (equipmentFactory == null || itemData.itemSO == null) return;

        int isSlotFree = equipmentFactory.Presenter.IsSlotFree(itemData.itemSO);

        if (isSlotFree == -1) return;
        else
        {
            equipmentFactory.Presenter.AddItemEquipment(itemData.itemSO); //Add item in equipment slot
            inventoryFactory.Presenter.RemoveItem(slotIndex, qty); //Remove item from inventory

            //Update Stat

            //if the use item is weapon
            if (itemData.itemSO.itemType == Itemtype.sword)
            {
                WeaponSO weapon = itemData.itemSO as WeaponSO;
                characterStatFactory.Presenter.DamageChange(weapon.damage, false);

                //Save Weapon Data
                characterStatFactory.Presenter.WeaponChange(weapon);
            }

            //if use armor
            else if (itemData.itemSO.itemType == Itemtype.armor)
            {
                ArmorSO armor = itemData.itemSO as ArmorSO;
                characterStatFactory.Presenter.DefenseChange(armor.defense, false);

                //Save Weapon Data
                characterStatFactory.Presenter.ArmorChange(armor);
            }

            //if use healing item
            //else if ()
            //{
            //  
            //
            //}
        }
    }

    private void HandleLoadInventoryRequest()
    {
        InventoryData inventoryData = SaveManager.Instance.LoadManagement<InventoryData>("InventoryLoad");
        inventoryFactory.Presenter.LoadInventoryFromSave(inventoryData.items);
    }
    #endregion

    #region Equipment Handle Request
    private void HandleUnuseItemRequest(ItemSO itemSO, int slotIndex, int qty)
    {
        if (inventoryFactory == null || itemSO == null) return;

        int freeSlot = inventoryFactory.Presenter.IsSlotFree(itemSO);

        if (freeSlot == -1) return;
        else
        {
            inventoryFactory.Presenter.AddItemIntoInventory(itemSO, qty); //Add item back into inventory
            equipmentFactory.Presenter.RemoveItemEquipment(slotIndex);

            //Update Stat

            if (itemSO.itemType == Itemtype.sword)
            {
                WeaponSO weapon = itemSO as WeaponSO;
                characterStatFactory.Presenter.DamageChange(weapon.damage, true);

                //Remove Save Data
                characterStatFactory.Presenter.WeaponChange(null);
            }

            else if (itemSO.itemType == Itemtype.armor)
            {
                ArmorSO armor = itemSO as ArmorSO;
                characterStatFactory.Presenter.DefenseChange(armor.defense, true);

                characterStatFactory.Presenter.ArmorChange(null);
            }
        }
    }
    #endregion

    #region Character Stat Handle Request

    private void HandleDamageChangeRequest(float amount, bool isDecrease)
    {
        if (characterStatFactory == null) return;
        characterStatFactory.Presenter.DamageChange(amount, isDecrease);
    }

    private void HandleDefenseChangeRequest(float amount, bool isDecrease)
    {
        if (characterStatFactory == null) return;
        characterStatFactory.Presenter.DefenseChange(amount, isDecrease);
    }

    //private void HandleSkillChangeRequest(Enum skill)
    //{

    //}

    private void HandleLoadEquipmentRequest(WeaponSO weapon, ArmorSO armor)
    {
        if (equipmentFactory == null) return;
        equipmentFactory.Presenter.AddItemEquipment(weapon);
        equipmentFactory.Presenter.AddItemEquipment(armor);
    }

    #endregion
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryController : MonoBehaviour
{
    private StatPlayerController statPlayerController;
    private int currentSelectedInvSlotId;
    private int currentSelectedEqtSlotId;

    public ItemDatabaseSO testData;

    #region Item Add and Remove
    public void InventoryChange(ItemDatabaseSO itemDatabase, int itemQuantity, bool isRemove)
    {
        #region Remvoe Item from inventory
        if (isRemove == true)
        {
            Inventory.Instance.RemoveItemFromInventory(currentSelectedInvSlotId, itemQuantity);
            InventoryUI.Instance.RefreshInventoryUI();
        }
        #endregion

        #region Add Item into inventory
        else
        {
            int freeSlot = Inventory.Instance.CheckFreeSlot();
            Debug.Log($"Free Slot = {freeSlot}");
            if (freeSlot != -1) 
            {
                Inventory.Instance.AddItemIntoInventory(itemDatabase, itemQuantity, freeSlot);
                InventoryUI.Instance.RefreshInventoryUI();
            } 
            else Debug.Log("Inventory is full");
        }
        #endregion
    }

    public void EquipmentChange(ItemDatabaseSO itemDatabase, bool isEquip)
    {
        //Weapon slot id = 1
        //Armor slot id = 2

        #region Remove weapon from equipment slot
        if (itemDatabase.itemType == Itemtype.sword
            || itemDatabase.itemType == Itemtype.spear
            || itemDatabase.itemType == Itemtype.magic
            && isEquip == false)
        {
            //Remove Weapon from equipment slot

            //Remove
            Equipment.Instance.RemoveItemFromEquipment(1);

            //Add back into inventory
            WeaponDatabaseSO weaponDatabase = itemDatabase as WeaponDatabaseSO;
            InventoryChange(weaponDatabase, 1, isEquip);
        }
        #endregion

        #region Add weapon into equipment slot
        else if (itemDatabase.itemType == Itemtype.sword
                 || itemDatabase.itemType == Itemtype.spear
                 || itemDatabase.itemType == Itemtype.magic
                 && isEquip == true)
        {
            //Check Free slot
            bool isSlotFree = Equipment.Instance.CheckFreeSlot(1);
            if (isSlotFree == true)
            {
                //Add into equipment slot
                WeaponDatabaseSO weaponDatabase = itemDatabase as WeaponDatabaseSO;
                Equipment.Instance.AddItemIntoEquipment(weaponDatabase, 1);

                //Remove from inventory
                InventoryChange(itemDatabase, 1, isEquip);

                //Update Player Stat (Damage)
            }
            else Debug.Log("Weapon Slot is full");
        }
        #endregion

        #region Remove armor from equipment slot
        else if (itemDatabase.itemType == Itemtype.armor && isEquip == false)
        {
            //Remove Armor
            //Remove
            Equipment.Instance.RemoveItemFromEquipment(2);

            //Add Back Into inventory
            ArmorDatabaseSO armorDatabase = itemDatabase as ArmorDatabaseSO;
            InventoryChange(armorDatabase, 1, isEquip);
        }
        #endregion

        #region Add armor into equipment slot
        else if (itemDatabase.itemType == Itemtype.armor && isEquip == true)
        {
            //Check Free slot
            bool isSlotFree = Equipment.Instance.CheckFreeSlot(2);
            if (isSlotFree == true)
            {
                //Add into equipment slot
                ArmorDatabaseSO armorDatabase = itemDatabase as ArmorDatabaseSO;
                Equipment.Instance.AddItemIntoEquipment(armorDatabase, 2);

                //Remove from inventory
                InventoryChange(itemDatabase, 1, isEquip);

                //Update Player Stat (Armor, Skill)
            }
            else Debug.Log("Armor Slot is full");
        }
        #endregion
    }
    #endregion

    #region Item Selection and use item from inventory/equipment
    public void UseItem() //Button Listener
    {
        InventorySlot currentSlot = EventSystem.current.currentSelectedGameObject.GetComponent<InventorySlot>();
        int _currentSelectedSlot = currentSlot.itemData.slotId;
        int previousSelectedSlot = currentSelectedInvSlotId;
        currentSelectedInvSlotId = _currentSelectedSlot;

        if (CheckPlayerUseItemInventory(previousSelectedSlot, _currentSelectedSlot) == true)
        {
            //AddItemEquipment

            if(Inventory.Instance.CanPlayerUseItem(currentSlot) == true)
            {
                EquipmentChange(currentSlot.itemData.itemDatabase, true);
            }
        }

        ShowSelectedInventorySlotDetails();
    }

    public void UnuseItem() //Button Listener
    {
        EquipmentSlot currentSlot = EventSystem.current.currentSelectedGameObject.GetComponent<EquipmentSlot>();
        int _currentSelectedSlot = currentSlot.itemData.slotId;
        int previousSelectedSlot = currentSelectedEqtSlotId;
        currentSelectedEqtSlotId = _currentSelectedSlot;

        if (CheckPlayerUseItemEquipment(previousSelectedSlot, _currentSelectedSlot) == true)
        {
            //Use Item
            if (Equipment.Instance.CanPlayerUnequipItem(currentSlot))
            {
                EquipmentChange(currentSlot.itemData.itemDatabase, false);
            }
        }

        ShowSelectedEquipmentSlotDetails(currentSlot.itemData.itemType);
    }

    private bool CheckPlayerUseItemInventory(int previousSelectedSlot, int currentSelectedSlot)
    {
        bool isItemUse = false;
        if (previousSelectedSlot == currentSelectedSlot)
        {
            isItemUse = true;
        }
        return isItemUse;
    }

    private bool CheckPlayerUseItemEquipment(int previousSelectedSlot, int currentSelectedSlot)
    {
        bool isItemUse = false;
        if (previousSelectedSlot == currentSelectedSlot)
        {
            isItemUse = true;
        }
        return isItemUse;
    }

    private void ShowSelectedInventorySlotDetails()
    {
        InventoryUI.Instance.ShowSelectItemDetails(currentSelectedInvSlotId);
    }

    private void ShowSelectedEquipmentSlotDetails(Itemtype currentSelectItemType)
    {
        //1 = weapon
        //2 = armor

        if (currentSelectItemType == Itemtype.magic
            || currentSelectItemType == Itemtype.spear
            || currentSelectItemType == Itemtype.sword) EquipmentUI.Instance.ShowSelectItemDetail(1);
        else if (currentSelectItemType == Itemtype.armor) EquipmentUI.Instance.ShowSelectItemDetail(2);
    }
    #endregion

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            InventoryChange(testData, 1, false);
        }
    }
}
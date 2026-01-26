using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryPresenter : MonoBehaviour
{
    public static InventoryPresenter Instance; //Singleton

    [Header("Model and View")]
    private InventoryModel inventoryModel;
    [SerializeField] private InventoryView[] inventoryView;

    /// <test field>
    public ItemSO itemSO;
    /// 

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //1. Assign the size of itemData[] in InventoryModel by send a parameter to constructor
        //The size is from the length of array inventoryView (Slots)
        inventoryModel = new(inventoryView.Length);

        //2. Assign the slot index of each slots for view and model
        AssignSlotIndex();

        //3. Bind Event and method
        BindEventAndMethod();
    }

    /// <summary>
    /// Test Method
    /// </summary>
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            AddItemIntoInventory(itemSO, 1);
        }
    }

    private void OnDestroy() //Unsubscribe Event
    {
        //Model Event
        inventoryModel.OnInventoryChange -= OnInventorySlotChangeHandler;

        //View Event
        for (int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].OnViewDetail -= OnViewDetailHandler;
            inventoryView[i].OnUseItem -= OnUseItemHandler;
            inventoryView[i].OnUnuseItem -= OnUnuseItemHandler;
        }
    }

    private void AssignSlotIndex()
    {
        for(int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].SlotIndex = i;
            inventoryModel.itemData[i].slotIndex = i;
        }
    }

    private void BindEventAndMethod()
    {
        //1. Inventory Change Event //Model
        inventoryModel.OnInventoryChange += OnInventorySlotChangeHandler;

        //2. Inventory View Detail, Use and Unuse Item Event //View
        for (int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].OnViewDetail += OnViewDetailHandler;
            inventoryView[i].OnUseItem += OnUseItemHandler;
            inventoryView[i].OnUnuseItem += OnUnuseItemHandler;
        }
    }

    public void AddItemIntoInventory(ItemSO itemSO, int itemQty)
    {
        //1. Check the free slot in inventory
        int freeSlot = inventoryModel.FindFreeInventorySlot(itemSO);

        //2. if the free slot is not -1 it means there has free slot
        if(freeSlot != -1)
        {
            //3. Start Add item into inventory
            inventoryModel.AddItem(itemSO, itemQty, freeSlot);
        }
    }
    public void OnInventorySlotChangeHandler(int slotIndex)
    {
        ItemData2 itemData = inventoryModel.itemData[slotIndex];
        inventoryView[slotIndex].UpdateUI(itemData);
    }
    public void OnViewDetailHandler(int slotIndex)
    {
        ItemData2 itemData = inventoryModel.InventorySlotDetail(slotIndex);
        if(itemData.itemSO != null) inventoryView[slotIndex].UpdateUIWhenSelect(itemData);
    }
    public void OnUseItemHandler(int slotIndex)
    {
        //1. Check if the selected item can be use and is there empty equipment slot
        //Check the selected is empty
        int freeSlot = inventoryModel.FindFreeEquipmentSlot(slotIndex);
        

        if (inventoryModel.UseItem(slotIndex) == 0
            && freeSlot != -1)
        {
            //2. Add Item into equipment free slot ** qty of item always be 1 **
            inventoryModel.AddItem(inventoryModel.itemData[slotIndex].itemSO, 1, freeSlot);

            //3. Update Stat
            ItemData2 itemData = inventoryModel.InventorySlotDetail(slotIndex);

                //if it is a weapon
            if (itemData.itemSO.itemType == Itemtype.sword)
            {
                Debug.Log("Update Damage Stat");
                CharacterStatPresenter.Instance.DamageChange(((WeaponSO)itemData.itemSO).damage, false);
                CharacterStatPresenter.Instance.WeaponChange((WeaponSO)itemData.itemSO);
            }

               //if it is an armor
            else if(itemData.itemSO.itemType == Itemtype.armor)
            {
                Debug.Log("Update Defense Stat");
                CharacterStatPresenter.Instance.DefenseChange(((ArmorSO)itemData.itemSO).defense, false);
                CharacterStatPresenter.Instance.ArmorChange((ArmorSO)itemData.itemSO);
            }

            //4. Remove the item from inventory slot ** qty of item always be 1 **
            inventoryModel.RemoveItem(slotIndex, 1);
        }

        else if (inventoryModel.UseItem(slotIndex) == 1)
        {
            //Consume item
            //ApplyEffect call another presenter to apply effect
            //inventoryModel.RemoveItem(slotIndex, 1);
        }

        else
        {
            Debug.Log("Equipment slot is full or item cannot be used");
        }
    }
    public void OnUnuseItemHandler(int slotIndex)
    {
        //Weapon slot = [itemData[] Length - 1]
        //Armor slot = [itemData[] Length - 2]

        if(slotIndex == inventoryModel.itemData[inventoryModel.itemData.Length - 1].slotIndex
            || slotIndex == inventoryModel.itemData[inventoryModel.itemData.Length - 2].slotIndex)
        {
            //1.Check free slot in inventory to unequip
            int freeslot = inventoryModel.FindFreeInventorySlot(inventoryModel.itemData[slotIndex].itemSO);

            //2. if freeslot != -1 means there has a free slot
            if(freeslot != -1)
            {
                //3.Add Item into inventory
                inventoryModel.AddItem(inventoryModel.itemData[slotIndex].itemSO, 1, freeslot);

                //4. Update Stat
                ItemData2 itemData = inventoryModel.InventorySlotDetail(slotIndex);

                     //if it is a weapon
                if (itemData.itemSO.itemType == Itemtype.sword)
                {
                    Debug.Log("Update Damage Stat");
                    CharacterStatPresenter.Instance.DamageChange(((WeaponSO)itemData.itemSO).damage, true);
                    CharacterStatPresenter.Instance.WeaponChange(null);
                }

                     //if it is an armor
                else if (itemData.itemSO.itemType == Itemtype.armor)
                {
                    Debug.Log("Update Defense Stat");
                    CharacterStatPresenter.Instance.DefenseChange(((ArmorSO)itemData.itemSO).defense, true);
                    CharacterStatPresenter.Instance.ArmorChange(null);
                }

                //4.Remove Item from equipment slot
                inventoryModel.RemoveItem(slotIndex, 1);
            }
        }

        else
        {
            Debug.Log("Cannot unequip item because inventory is full");
        }
    }

    public void LoadEquipment() //Use for switching character
    {
        //Weapon slot = [itemData[] Length - 1]
        //Armor slot = [itemData[] Length - 2]

        //Load Weapon
        ItemSO[] item = CharacterStatPresenter.Instance.GetEquipmentData();

        //Clear the old equipment slot
        if (inventoryModel.itemData[inventoryView.Length - 2].itemSO != null) 
               inventoryModel.RemoveItem(inventoryView.Length - 2, 1); //Clear weapon slot

        if (inventoryModel.itemData[inventoryView.Length - 1].itemSO != null)
            inventoryModel.RemoveItem(inventoryView.Length - 1, 1); //Clear armor slot

        //Load Equipment data
        if (item[0] != null) 
            inventoryModel.AddItem(item[0], 1, inventoryView.Length - 2); //Load Weapon

        if (item[1] != null)
            inventoryModel.AddItem(item[1], 1, inventoryView.Length - 1); //Load Armor
    }

}

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryPresenter : MonoBehaviour
{
    [Header("Model and View")]
    public InventoryModel inventoryModel;
    [SerializeField] private InventoryView[] inventoryView;

    public Action<ItemData2, int, int> OnUseItemRequest;

    /// <test field>
    public ItemSO itemSO;
    /// 

    private void Awake()
    {
        //1. Assign the size of itemData[] in InventoryModel by send a parameter to constructor
        //The size is from the length of array inventoryView (Slots)
        inventoryModel = new(inventoryView.Length);

        //2. Assign the slot index of each slots for view and model
        AssignSlotIndex();

        //3. Bind Event and method
        //3.1 Inventory Change Event //Model
        inventoryModel.OnInventoryChange += OnInventorySlotChangeHandler;

        //3.2 Inventory View Detail, Use and Unuse Item Event //View
        for (int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].OnViewDetail += OnViewDetailHandler;
            inventoryView[i].OnUseItem += OnUseItemHandler;
        }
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
        }
    }

    private void AssignSlotIndex()
    {
        for(int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].SlotIndex = i;
            inventoryModel.itemData[i].slotIndex = i;
            inventoryModel.itemData[i].slotItemType = SlotType.General;
        }
    }

    public void AddItemIntoInventory(ItemSO itemSO, int itemQty)
    {
        ICommand addItemCommand = new AddItem_INV_Command(inventoryModel, itemSO, itemQty);
        addItemCommand.Execute();
    }

    public void RemoveItem(int slotIndex, int itemQty)
    {
        ICommand removeItemCommand = new RemoveItem_INV_Command(inventoryModel, slotIndex, itemQty);
        removeItemCommand.Execute();
    }

    public void OnInventorySlotChangeHandler(int slotIndex)
    {
        ICommand updateUICommand = new UpdateUI_INV_Command(inventoryModel, inventoryView[slotIndex], slotIndex);
        updateUICommand.Execute();
    }
    public void OnViewDetailHandler(int slotIndex)
    {
        ICommand updateSelectUICommand = new UpdateSelectUI_INV_Command(inventoryModel, inventoryView[slotIndex], slotIndex);
        updateSelectUICommand.Execute();
    }
    public void OnUseItemHandler(int slotIndex)
    {
        ItemData2 itemData = inventoryModel.itemData[slotIndex];
        if (itemData.itemSO == null) return;
        OnUseItemRequest?.Invoke(itemData, slotIndex, 1);        
    }
}

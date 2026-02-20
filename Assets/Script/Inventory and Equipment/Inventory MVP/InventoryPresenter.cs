using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryPresenter : IDisposable
{
    public InventoryModel inventoryModel;
    [SerializeField] private InventoryView[] inventoryView;

    public Action<ItemData2, int, int> OnUseItemRequest;
    public Action OnLoadInventoryRequest;

    /// <test field>
    public ItemSO itemSO;
    /// 

    public InventoryPresenter(InventoryModel model, InventoryView[] view)
    {
        inventoryModel = model;
        inventoryView = view;
    }

    public void SetupEvent()
    {
        inventoryModel.OnInventoryChange += OnInventorySlotChangeHandler;

        for (int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].OnViewDetail += OnViewDetailHandler;
            inventoryView[i].OnUseItem += OnUseItemHandler;
        }
    }

    public void Dispose()
    {
        inventoryModel.OnInventoryChange -= OnInventorySlotChangeHandler;

        for (int i = 0; i < inventoryView.Length; i++)
        {
            inventoryView[i].OnViewDetail -= OnViewDetailHandler;
            inventoryView[i].OnUseItem -= OnUseItemHandler;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            AddItemIntoInventory(itemSO, 1);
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

    public ItemData2[] StartSaveInventoryData()
    {
        ItemData2[] data;

        data = inventoryModel.itemData;
        
        return data;
    }

    public int IsSlotFree(ItemSO itemSO)
    {
        int freeSlot = -1;
        freeSlot = inventoryModel.FindFreeInventorySlot(itemSO);
        return freeSlot;
    }

    public void LoadInventoryFromSave(ItemData2[] itemData)
    {
        foreach(ItemData2 item in itemData)
        {
            ICommand addItemCommand = new AddItem_INV_Command(inventoryModel, item.itemSO, item.itemQty);
            addItemCommand.Execute();
        }
    }

    public void OnInventorySlotChangeHandler(int slotIndex)
    {
        //1.Get Item Data from the changed slot
        ItemData2 itemData = inventoryModel.itemData[slotIndex];

        //2.Tell View to update
        inventoryView[slotIndex].UpdateUI(itemData);
    }

    public void OnViewDetailHandler(int slotIndex)
    {
        //1. Get Data from the model
        ItemData2 itemData = inventoryModel.itemData[slotIndex];

        //2. Check if clicked slot has item
        if (itemData.itemSO == null) return;

        //3. Tell View to update
        inventoryView[slotIndex].UpdateUIWhenSelect(itemData);
    }
    public void OnUseItemHandler(int slotIndex)
    {
        ItemData2 itemData = inventoryModel.itemData[slotIndex];
        if (itemData.itemSO == null) return;
        OnUseItemRequest?.Invoke(itemData, slotIndex, 1);        
    }

    public void OnLoadInventory()
    {
        OnLoadInventoryRequest?.Invoke();
    }
}

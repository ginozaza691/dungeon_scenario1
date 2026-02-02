using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputSystem_Actions;

public class InventoryUIManager : MonoBehaviour
{
    [SerializeField] private InputSystem_Actions inputActions;
    [SerializeField] private GameObject inventoryUI;

    private void OnEnable()
    {
        inputActions = new();
        inputActions.Inventory.Enable();
        inputActions.Inventory.ToggleInventory.performed += HandleToggleInventory;
    }

    private void OnDisable()
    {
        inputActions.Inventory.Disable();
        inputActions.Inventory.ToggleInventory.performed -= HandleToggleInventory;
    }

    private void HandleToggleInventory(InputAction.CallbackContext context)
    {
        bool isOpen = inventoryUI.activeSelf;
        inventoryUI.SetActive(!isOpen);
    }

    

}

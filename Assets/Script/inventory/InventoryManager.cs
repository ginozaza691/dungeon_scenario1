using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance {get; set;}
    [SerializeField] private List<Button> alLSlot;
    [SerializeField] private Button weaponEquipSlot;
    [SerializeField] private Button armorEquipSlot;

    private void Awake()
    {
        if(Instance != null || Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void UpdateInventorySlot()
    {

    }
    public void UpdateEquipSlot()
    {

    }
    public void DropItem()
    {

    }
}

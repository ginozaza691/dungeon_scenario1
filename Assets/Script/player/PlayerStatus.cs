using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
[SerializeField] public bool armorslotInUse;
[SerializeField] public string armoritemname;
public Sprite armoritemSprite;
public string armoritemDescription;
public Itemtype armoritemtype;
    //
//[SerializeField] public swordChange swordChange;
[SerializeField] public bool weaponslotInUse;
[SerializeField] public string weaponitemname;
public Sprite weaponitemSprite;
public string weaponitemDescription;
public Itemtype weaponitemtype;
[SerializeField] private Sprite EmptySprite;
    //
[SerializeField] EquipedSlot weaponSlot;
[SerializeField] EquipedSlot aromrSlot;
[SerializeField] public int maxHealth;
[SerializeField] public int damge;
[SerializeField] public int defence; 
[SerializeField] public float meleeSpeed;

public inventoryManager inventoryManager;
//public EquipmentSolibray equipmentSolibray;
public void weaponplayerEquipment(Sprite itemSprite, string itemName, string itemDescription,Itemtype itemtype)
    {
    weaponitemname = itemName;
    weaponitemSprite = itemSprite;
    weaponitemtype = itemtype;
    weaponslotInUse = true;
    weaponitemDescription = itemDescription;
}
public void armorplayerEquipment(Sprite itemSprite, string itemName, string itemDescription,Itemtype itemtype)
    {
    armoritemname = itemName;
    armoritemSprite = itemSprite;
    armoritemtype = itemtype;
    armorslotInUse = true;
    armoritemDescription = itemDescription;
}
public void unequipWeaponPlayerEquipment()
    {
        this.weaponitemSprite = EmptySprite;
        weaponslotInUse = false;
        weaponitemname = "";
        weaponitemDescription = "";
    }
public void unequipArmorPlayerEquipment()
    {
        this.armoritemSprite = EmptySprite;
        armorslotInUse = false;
        armoritemname = "";
        armoritemDescription = "";
    }

}


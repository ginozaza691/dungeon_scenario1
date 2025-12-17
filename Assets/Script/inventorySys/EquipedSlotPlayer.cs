using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class EquipedSlotPlayer : MonoBehaviour
{
[SerializeField] public swordChange swordChange;
[SerializeField] private Image slotImage;
private TMP_Text slotName;

[SerializeField] private Itemtype itemtype = new Itemtype();
private Sprite itemSprite;
private string itemName;
private string itemDescription;
[SerializeField]public GameObject selectedPanel;
[SerializeField] public bool thisitemisselected;
[SerializeField] private Sprite enptysprite;
[SerializeField] public bool slotInUse;
public inventoryManager inventoryManager;
public EquipmentSolibray equipmentSolibray;

private void Start() 
{
  inventoryManager = GameObject.Find("inventory").GetComponent<inventoryManager>();
  equipmentSolibray = GameObject.Find("inventory").GetComponent<EquipmentSolibray>();

}
public void setZero()
    {
       this.itemSprite = enptysprite;
        slotImage.sprite = this.enptysprite;
    }

public void equipGear(Sprite itemSprite, string itemName, string itemDescription,Itemtype itemtype)
    {
        if (slotInUse)
        {
            uneqiupedGear();
        }
      this.itemSprite = itemSprite;
      slotImage.sprite = this.itemSprite;
      //slotName.enabled = false;

      this.itemName = itemName;
      this.itemDescription = itemDescription;
      if (itemtype != Itemtype.armor){
        for (int i = 0;i < equipmentSolibray.equipmentSOWeapon.Length;i++)
            {
                if(equipmentSolibray.equipmentSOWeapon[i].itemname == this.itemName)
                {
                    equipmentSolibray.equipmentSOWeapon[i].EquipItem();

                } 
            }
        }
        else
        {
        for (int i = 0;i < equipmentSolibray.equipmentSOArmor.Length;i++)
            {
                if(equipmentSolibray.equipmentSOArmor[i].itemname == this.itemName)
                {
                    equipmentSolibray.equipmentSOArmor[i].EquipItem();
                } 
        } }
      slotInUse = true;  
      swordChange.setGFX(itemSprite);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    private void OnRightClick()
    {
        uneqiupedGear();
    }

    private void OnLeftClick()
    {
        if(thisitemisselected && slotInUse)
        {
            uneqiupedGear();
        }
        else
        {
          inventoryManager.deSelected();
            selectedPanel.SetActive(true);
            thisitemisselected = true;
        }
    }

    private void uneqiupedGear()
    {
      inventoryManager.deSelected();
      inventoryManager.appItem(itemName,0,itemSprite,itemDescription,itemtype);
        this.itemSprite = enptysprite;
        slotImage.sprite = this.enptysprite;
        slotInUse = false;
        if (itemtype != Itemtype.armor){
        for (int i = 0;i < equipmentSolibray.equipmentSOWeapon.Length;i++)
            {
                if(equipmentSolibray.equipmentSOWeapon[i].itemname == this.itemName)
                {
                    equipmentSolibray.equipmentSOWeapon[i].unEquipItem();
                } 
            }
        }
        else
        {
        for (int i = 0;i < equipmentSolibray.equipmentSOArmor.Length;i++)
            {
                if(equipmentSolibray.equipmentSOArmor[i].itemname == this.itemName)
                {
                    equipmentSolibray.equipmentSOArmor[i].unEquipItem();
                } 
        } }
    }
    public void unEquipPlayerSwitch()
    {
        inventoryManager.deSelected();
        this.itemSprite = enptysprite;
        slotImage.sprite = this.enptysprite;
        slotInUse = false;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemDatabase/Item_Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemSO> items = new();

    public ItemSO GetItemById(ItemId itemId)
    {
        ItemSO itemToReturn = new();

        foreach(var item in items)
        {
            if(item.itemId == itemId)
            {
                itemToReturn = item;
                break;
            }
        }

        return itemToReturn;
    }
}

public enum ItemId //Primary Key 
{
    None
}

[CreateAssetMenu(menuName = "ItemSO/ItemDataSO")]
public class ItemSO : ScriptableObject
{
    public ItemId itemId;
    public string itemName;
    public int itemMax;
    public string itemDesc;
    public Sprite itemSprite;
    public Itemtype itemType;
    public SlotType slotType;
}

[CreateAssetMenu(menuName = "ItemSO/WeaponDataSO")]
public class WeaponSO : ItemSO
{
    public float damage;
}

[CreateAssetMenu(menuName = "ItemSO/ArmorDataSO")]
public class ArmorSO : ItemSO
{
    public float defense;
}
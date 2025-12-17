using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class item : MonoBehaviour
{
    [SerializeField] private string iitemName;
    [SerializeField] private int iitemQuatity;
    [SerializeField] private Sprite sspriteItem;
    [TextArea]
    [SerializeField] private string itemDescrition;
    public Itemtype itemtype;

    private inventoryManager im;
    void Start()
    {
        im = GameObject.Find("inventory").GetComponent<inventoryManager>();
    }
    public void dropItem()
    {
            int leftOverItem = im.appItem(iitemName, iitemQuatity, sspriteItem,itemDescrition,itemtype);
            if (leftOverItem <= 0)
            { 
            }
            else
            {
                iitemQuatity = leftOverItem;
            }
    }
}

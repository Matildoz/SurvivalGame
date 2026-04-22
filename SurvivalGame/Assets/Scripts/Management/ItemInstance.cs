using System;
using UnityEngine;

[Serializable]
public class ItemInstance 
{
    public ItemData itemData;
    public int quantity;

    public ItemInstance(ItemData item,int amount)
    {
        this.itemData = item;
        this.quantity = amount;
    }
}

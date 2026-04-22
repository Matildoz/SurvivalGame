using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    public List<ItemInstance> items;
    public UnityEvent OnChanged;
    public void AddItem(ItemInstance item)
    {
        bool gotAdded = false;
       
         for (int i = 0; i < items.Count; i++)
         {
                if (items[i].itemData == item.itemData)
                {
                    items[i].quantity += item.quantity;
                    gotAdded = true;
                }
           
         }
         if (!gotAdded)
         {           
            items.Add(new ItemInstance(item.itemData, item.quantity));
         }       
       
        Debug.Log("Added " + item);
        OnChanged.Invoke();
       
    }
    public void UseItem(int index)
    {       
        ItemInstance item = items[index];
        Debug.Log("Försöker använda " + item.itemData.itemName);
        item.itemData.Use(item,gameObject);
        if(item.quantity <=0)
        {
            RemoveItem(index);           
        }
        OnChanged.Invoke();
    }
    public void RemoveItem(int index)
    {
       items.RemoveAt(index);
        OnChanged.Invoke();
    }

    public void DropItem()
    {

    }
}

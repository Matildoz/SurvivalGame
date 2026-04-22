using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public enum ItemTypes {drinkable, food, equipment,other };
    public ItemTypes type;
    public string itemName;
    public string actionName;
    public Sprite itemIcon;

    public List<UseEffect> useEffects;
    public bool consumedOnUse;
    public void Use(ItemInstance item, GameObject user)
    {
        if(consumedOnUse)
        {
            item.quantity -= 1;
        }
     
        if (useEffects == null || useEffects.Count == 0)
        {
            return;
        }
        for (int i = 0; i < useEffects.Count; i++)
        {
            useEffects[i].Use(item, user);
        }
       
    }
}

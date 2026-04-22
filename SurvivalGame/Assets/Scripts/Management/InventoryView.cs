using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class InventoryView : MonoBehaviour
{
    [SerializeField] Transform gridParent;
    [SerializeField] Inventory inventory;
    [SerializeField] GameObject slotPrefab;
    public List<InventorySlot> slots;
   void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void RedrawInventory()
    {       
        foreach(InventorySlot inventorySlot in slots)
        {
            Destroy(inventorySlot.gameObject);
        }
        slots.Clear();
        Debug.Log("Redraws inventory");
        for(int i = 0; i < inventory.items.Count; i++)
        {
            ItemInstance itemInstance = inventory.items[i];         
            GameObject slot = Instantiate(slotPrefab,gridParent);
            InventorySlot inventorySlot = slot.GetComponent<InventorySlot>();
            inventorySlot.SetUpSlot(itemInstance,this,i);
            slots.Add(inventorySlot);
        }
      
    }

    public void Use(int index)
    {       
        inventory.UseItem(index);
    }
    public void Remove(int index)
    {
         inventory.RemoveItem(index);
    }

}

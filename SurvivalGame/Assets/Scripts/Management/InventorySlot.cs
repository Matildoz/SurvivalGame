using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class InventorySlot : MonoBehaviour
{
    int slotIndex;
    [SerializeField] Image itemIcon;
    [SerializeField] TextMeshProUGUI quantityText;
    InventoryView inventoryView;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void SetUpSlot(ItemInstance item,InventoryView invView,int index)
    {
        inventoryView = invView;
        itemIcon.sprite = item.itemData.itemIcon;
        quantityText.text = item.quantity.ToString();
        slotIndex = index;
      
    }

    public void OnUse()
    {
        inventoryView.Use(slotIndex);
        Debug.Log("Using");
    }
    public void OnDrop()
    {      
       inventoryView.Remove(slotIndex);
        Debug.Log("Dropping");
    }
}

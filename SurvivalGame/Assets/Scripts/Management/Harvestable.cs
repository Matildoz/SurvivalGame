using UnityEngine;

public class Harvestable : MonoBehaviour,IInteractable
{
    [SerializeField] ItemInstance itemInstance;
    public bool CanInteract(GameObject player)
    {
        return true;
    }

    public string GetDescription()
    {
        return itemInstance.itemData.actionName;
    }

    public void Interact(GameObject player)
    {
        Inventory inventory = player.GetComponent<Inventory>();
        inventory.AddItem(itemInstance);      
        Destroy(gameObject);
    }

 
}

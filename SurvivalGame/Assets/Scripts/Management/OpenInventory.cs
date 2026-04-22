using UnityEngine;

public class OpenInventory : MonoBehaviour
{
    [SerializeField] GameObject inventory;
    bool inventoryOn;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void InventoryOpen()
    {
        if (inventoryOn)
        {
            Cursor.lockState = CursorLockMode.Locked;
            inventoryOn = false;         
           // inventory.SetActive(false);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            inventoryOn = true;           
            //inventory.SetActive(true);
        }
    }
    public void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}

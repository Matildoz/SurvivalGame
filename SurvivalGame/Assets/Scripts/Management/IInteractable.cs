using UnityEngine;

public interface IInteractable 
{
    void Interact(GameObject player);
    string GetDescription();
    bool CanInteract(GameObject player);
   
}

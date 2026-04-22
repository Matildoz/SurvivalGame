using UnityEngine;

public class FoodSource : MonoBehaviour, IInteractable
{
    [SerializeField] int foodLeft = 5;
    public int hungerRestored = 25;
    public bool CanInteract(GameObject player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats.CurrentHunger < stats.maxHunger)
        {
             return true;
        }
       return false;
    }

    public string GetDescription()
    {
        if (foodLeft > 0)
        {
            return "Nom nom food";
        }
        return "No Food Left";
    }

    public void Interact(GameObject player)
    {        
        if (foodLeft > 0)
        {
            foodLeft -= 1;
            player.GetComponent<PlayerStats>().AddFullness(hungerRestored);
        }
       
    }

 
}

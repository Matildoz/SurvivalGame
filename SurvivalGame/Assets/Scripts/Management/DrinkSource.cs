using UnityEngine;

public class DrinkSource : MonoBehaviour, IInteractable
{
    [SerializeField] int thirstRestored = 10;
    [SerializeField] int sicknessChance = 25;

    public WaterSickness sickness;
    public bool CanInteract(GameObject player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats.CurrentThirst < stats.maxThirst)
        {
            return true;
        }
        return false;
    }

    public string GetDescription()
    {
        return "drinking";
    }

    public void Interact(GameObject player)
    {
        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        if(sickness.SeeIfSick(sicknessChance))
        {
            playerStats.ReduceHealth(sickness.sicknessDamage);
            playerStats.CurrentThirst -= sickness.sicknessDamage/2;
        }
        else
        {
            player.GetComponent<PlayerStats>().DecreaseThirst(thirstRestored);
        }
       
    }
      
}

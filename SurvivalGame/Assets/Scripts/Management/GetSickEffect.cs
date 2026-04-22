using UnityEngine;
[CreateAssetMenu(menuName = "Survival/use effects/Get Sick")]
public class GetSickEffect : UseEffect
{
    [SerializeField] int damageAmount = 5;
    public override void Use(ItemInstance item, GameObject user)
    {
        PlayerStats playerStats = user.GetComponent<PlayerStats>();
      //  playerStats.ReduceHealth(damageAmount);
        playerStats.DecreaseThirst(damageAmount);
        Debug.Log("Du känner dig sjuk");
    }
}

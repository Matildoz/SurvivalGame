using UnityEngine;
[CreateAssetMenu(menuName = "Survival/use effects/get full")]
public class GetFull : UseEffect
{
    [SerializeField] int fullnessAmount = 2;
    public override void Use(ItemInstance item, GameObject user)
    {
        user.GetComponent<PlayerStats>().AddFullness(fullnessAmount);     
        Debug.Log("Du känner dig mättare");
    }
}

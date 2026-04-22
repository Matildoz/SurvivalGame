using UnityEngine;

public class UseEffect : ScriptableObject
{
    public virtual void Use(ItemInstance item, GameObject user)
    {
        Debug.LogWarning("Du försöker använda en effekt, som inte fått en effekt än");
    }
}

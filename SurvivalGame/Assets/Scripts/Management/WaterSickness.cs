using UnityEngine;

public class WaterSickness : MonoBehaviour
{   
    public int sicknessDamage = 4;
   
    public bool SeeIfSick(int sicknessChance)
    {
        int number = Random.Range(0, 100);
        if(number <= sicknessChance)
        {
            return true;
        }
        return false;
    }
}

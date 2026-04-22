using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RecipeData", menuName = "Scriptable Objects/RecipeData")]
public class RecipeData : ScriptableObject
{
    public string recipeName;   
    public List<ItemInstance> inputItems;
    public List<ItemInstance> outputItems;
}

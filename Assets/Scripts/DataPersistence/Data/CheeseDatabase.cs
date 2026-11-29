using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CheeseDatabase",
    menuName = "Database/Cheese Database")]
public class CheeseDatabase : ScriptableObject
{
    public List<FinalResultCheese> allCheeses;

    public FinalResultCheese GetCheeseByID(string id)
    {
        return allCheeses.Find(
            cheese => cheese.itemID == id
        );
    }
}
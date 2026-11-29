[System.Serializable]
public class CheeseSaveData
{
    //this is for saving cheese data
    public string itemID;
    public int quantity;
    public Quality quality;

    public CheeseSaveData(string id, int amount, Quality quality)
    {
        itemID = id;
        quantity = amount;
        quality = quality;
    }
}
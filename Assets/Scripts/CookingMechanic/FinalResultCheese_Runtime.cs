[System.Serializable]
public class FinalResultCheese_Runtime
{
    //this script is for runtime data that modify quality on FinalResultCheese
    //before being added to inventory
    public FinalResultCheese finalResultCheese;
    public Quality quality;

    public FinalResultCheese_Runtime(FinalResultCheese data, Quality quality)
    {
        finalResultCheese = data;
        this.quality = quality;
    }
}
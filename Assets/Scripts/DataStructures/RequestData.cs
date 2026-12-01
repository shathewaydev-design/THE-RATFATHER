using UnityEngine;


public class RequestData
{
    public CustomerData customer;
    
    public CheeseType requestType;
    public Quality requestQuality;

    public int requestQuantity;
    public int estimatedPay;
    public int dateCreated; // optional usage
    public bool hasBeenViewed;
    //player needs to check phone booth first 
    //before being able to sell during active request

}

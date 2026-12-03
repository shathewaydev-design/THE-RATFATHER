using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;


[System.Serializable]
public class DeliveryItem
{
    //this is used to collect what cheese the player selects
    //evaluates it as 1 submission
    public CheeseInventorySlot inventorySlot;
    public FinalResultCheese_Runtime cheese;
    public int quantity;
}


public class RequestManager : MonoBehaviour
{
    // EVENTS ---------------------------------------------------->>
    public event Action<RequestData> OnRequestCreated;
    public event Action OnRequestCompleted;//player completed a transaction

    // VARIABLES ---------------------------------------------------->>
    public static RequestManager Instance;
    private List<CustomerData> customers = new List<CustomerData>();
    private List<RequestData> activeRequests = new List<RequestData>();
    [SerializeField] private float requestInterval=120f;//time between next request. if reaches 0->generate new request
    [SerializeField] private float requestTimer;
    private bool hasStartedRequestTimer;

    // read only lists for protection
    public IReadOnlyList<CustomerData> Customers => customers;
    public IReadOnlyList<RequestData> ActiveRequests => activeRequests;




    // METHODS ---------------------------------------------------->>

    public void RegisterCustomer(NPCProfile npc) // called after a succesful free sample
    {
        // Prevent registering the same NPC twice.
        foreach (CustomerData customer in customers)
        {
            if (customer.npcProfile == npc)
                return;
        }

        CustomerData newCustomer = new CustomerData
        {
            npcProfile = npc,
            strikeCount = 0,
            isActiveCustomer = true
        };

        customers.Add(newCustomer);

        // First request is generated immediately.
        GenerateRequest(newCustomer);

        // Start the global timer after the first customer registers.
        if (!hasStartedRequestTimer)
        {
            hasStartedRequestTimer = true;
            requestTimer = requestInterval;
        }
    }

    private void GenerateRequest(CustomerData customer) 
    { 
        if (HasActiveRequest(customer))
            return;

        if (!customer.isActiveCustomer)
            return;

        //add a new request!
        RequestData newRequest = new RequestData();
        newRequest.customer = customer;
        newRequest.requestQuantity = UnityEngine.Random.Range(1, 6); // random number between 1 and 5
        newRequest.requestType = customer.npcProfile.typePreference;
        newRequest.requestQuality = customer.npcProfile.qualityPreference;

        // calculate the estimated pay!
        float finalPriceEstimate = newRequest.requestQuantity * customer.npcProfile.basePrice * ReputationManager.Instance.GetReputationMultiplier();
        newRequest.estimatedPay = (int)finalPriceEstimate;

        // add it to the active requests list!
        activeRequests.Add(newRequest);
        // Notify UI that a new request has been created.
        OnRequestCreated?.Invoke(newRequest);
    }

    private void CheckForNewRequests() // checks whether or not customer should generate a request MAY NOT BE NEEDED
    {
        //foreach (CustomerData customer in customers)
        //{


        //}

    } 

    public bool HasActiveRequest(NPCProfile npc)
    {
        foreach(CustomerData customer in customers)
        {

            if (customer.npcProfile == npc)
            {
                return HasActiveRequest(customer);
            }

        }

        return false;
    }

    private bool HasActiveRequest(CustomerData customer) // determines whether a customer already has an active request
    { 
        foreach (RequestData request in activeRequests)
        {
            if (request.customer == customer)
            {
                return true;
            }

        }

        return false;

    }
    public RequestData GetActiveRequest(NPCProfile npc)
    {
        foreach (RequestData request in activeRequests)
        {
            if (request.customer.npcProfile == npc)
                return request;
        }

        return null;
    }

    public RequestResult CompleteRequest(RequestData request, List<DeliveryItem> deliveryItems) 
    // evaluates an attempted request completion >> CAN BE TRIGGERED VIA AN EVENT
    {
        if (request == null || deliveryItems == null || deliveryItems.Count == 0)
        {
            UnityEngine.Debug.LogWarning("Invalid delivery submission.");
            return null;
        }

        // Make sure this request is still active.
        if (!activeRequests.Contains(request))
        {
            UnityEngine.Debug.LogWarning("This request is no longer active.");
            return null;
        }

        int submittedQuantity = 0;

        bool correctType = true;
        bool correctQuality = true;
        bool correctQuantity = true;
        // Calculate points.
        int points = 3;

        foreach (DeliveryItem deliveryItem in deliveryItems)
        {
            if (deliveryItem == null || deliveryItem.cheese == null || deliveryItem.quantity <= 0)
            {
                UnityEngine.Debug.LogWarning("Invalid delivery item.");
                return null;
            }

            submittedQuantity += deliveryItem.quantity;
            
            //if player gives 4 low qualit cheese, this would return 4

            CheeseType submittedType = deliveryItem.cheese.finalResultCheese.cheeseType;

            Quality submittedQuality = deliveryItem.cheese.quality;

            if (submittedType != request.requestType)
            {
                correctType = false;
            }

            // This assumes higher enum values mean better quality.
            if (!IsQualityEnough(submittedQuality, request.requestQuality))
            {
                correctQuality = false;
            }
            
        }
        if (!correctType)
        {
            points--;
            UnityEngine.Debug.Log("incorrect type");
        }
        if (!correctQuality)
        {
            points--;
            UnityEngine.Debug.Log("incorrect quality");
        }

        if(submittedQuantity < request.requestQuantity)
        {
            correctQuantity = false;
            points--;
            UnityEngine.Debug.Log("incorrect quantity");
        }

        RequestResult result = new RequestResult();

        result.correctType = correctType;
        result.correctQuantity = correctQuantity;
        result.correctQuality = correctQuality;
        result.correctRequirements = points;

        // Determine outcome and payment.
        float quantityRatio = Mathf.Clamp01((float)submittedQuantity / request.requestQuantity);

        UnityEngine.Debug.Log("estimated pay: " + request.estimatedPay);
        UnityEngine.Debug.Log("total quantity: " + submittedQuantity);
        UnityEngine.Debug.Log("request quantity " + request.requestQuantity);
        UnityEngine.Debug.Log("quantity ratio: " + quantityRatio);

        //make sure it scales with the submitted quantity of cheese
        switch (points)
        {
            case 3:
                result.outcome = RequestOutcome.Perfect;
                result.paymentEarned = request.estimatedPay;
                ReputationManager.Instance.AddReputation(2);
                break;

            case 2:
                result.outcome = RequestOutcome.Partial;
                result.paymentEarned = Mathf.RoundToInt(request.estimatedPay * quantityRatio * 0.8f);
                ReputationManager.Instance.AddReputation(1);
                break;

            case 1:
                result.outcome = RequestOutcome.Partial;
                result.paymentEarned = Mathf.RoundToInt(request.estimatedPay * quantityRatio * 0.5f);
                ReputationManager.Instance.AddReputation(1);
                break;

            case 0:
                result.outcome = RequestOutcome.Failed;
                result.paymentEarned = 0;
                ReputationManager.Instance.AddReputation(-2);
                result.strikeAdded = true;
                break;
        }

        // Apply consequences.
        ApplyDeliveryResult(request, result);

        return result;
    } 
    private bool IsQualityEnough(Quality submitted, Quality required)
    {
        switch (required)
        {
            case Quality.Low:
                return true;
            case Quality.Medium:
                return submitted == Quality.Medium || submitted == Quality.High;
            case Quality.High:
                return submitted == Quality.High;

            default:
                return false;
        }
    }
    private void ApplyDeliveryResult(RequestData request, RequestResult result)
    {
        CustomerData customer = request.customer;

        // Payment
        if (result.paymentEarned > 0)
        {
            InventorySystem.Instance.AddToCurrency(result.paymentEarned);
        }

        // Strike
        if (result.strikeAdded)
        {
            customer.strikeCount++;

            UnityEngine.Debug.Log(customer.npcProfile.npcName +" received a strike. Total strikes: " +customer.strikeCount);

            if (customer.strikeCount >= 3)
            {
                customer.isActiveCustomer = false;
                // Remove any other active requests belonging to this customer.
                activeRequests.RemoveAll(request => request.customer == customer);
                UnityEngine.Debug.Log(customer.npcProfile.npcName +" is no longer a customer!");
            }
        }
        OnRequestCompleted?.Invoke();
        // This delivery attempt is finished, regardless of outcome.
        RemoveRequest(request);
    }

    public void RemoveRequest(RequestData request) 
    {
        activeRequests.Remove(request);
    }
    public void RemoveCustomer(CustomerData customer) 
    { 
        customers.Remove(customer);
    }
    public int GetActiveRequestCount() 
    { 
        return ActiveRequests.Count; 
    }
    public CustomerData GetCustomer(NPCProfile npc)
    {
        foreach (CustomerData customer in customers)
        {
            if (customer.npcProfile == npc)
                return customer;
        }

        return null;
    }

    public void MarkRequestAsViewed()
    {
        foreach(RequestData activeRequest in activeRequests)
        {
            if(activeRequest == null)
                break;
            activeRequest.hasBeenViewed = true;    
        }
        
    }
    //player needs to check phone booth first 
    //before being able to sell during active request



    // Unity Methods --->
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    private void OnEnable()
    {
        
        PhoneBoothInteractionScript.OnPhoneBoothInteract += MarkRequestAsViewed;
    }
    private void OnDisable()
    {
        
        PhoneBoothInteractionScript.OnPhoneBoothInteract -= MarkRequestAsViewed;
    }

    private void Start() // for testing for now!!!
    {
        //RequestData req1 = new RequestData();
        //CustomerData customer1 = new CustomerData();

        //customer1.npcProfile = new NPCProfile();
        //customer1.npcProfile.basePrice = 1;
        //customer1.npcProfile.npcName = "Judy";
        //customer1.npcProfile.typePreference = CheeseType.Upper;
        //customer1.npcProfile.qualityPreference = Quality.Low;

        //req1.customer = customer1;
        //req1.requestType = customer1.npcProfile.typePreference;
        //req1.requestQuality = customer1.npcProfile.qualityPreference;
        //req1.requestQuantity = 3;
        //req1.estimatedPay = 100;

        //customer1.strikeCount = 1;
        //customer1.isActiveCustomer = true;

        //customers.Add(customer1);
        //activeRequests.Add(req1);

    }

    private void Update()
    {
        if (!hasStartedRequestTimer)
            return;

        if (requestTimer > 0f)
        {
            requestTimer -= Time.deltaTime;
        }

        if (requestTimer <= 0f)
        {
            //check every interval
            //if there are active customer with non active request-> generate request
            foreach (CustomerData customer in customers)
            {
                if (customer.isActiveCustomer && !HasActiveRequest(customer))
                {
                    GenerateRequest(customer);
                }
            }
            
            requestTimer = requestInterval;
            
        }
    }




}

public enum RequestOutcome
{
    Perfect,
    Partial,
    Failed
}

public class RequestResult
{
    public RequestOutcome outcome;
    public int correctRequirements;
    public int paymentEarned;
    public int reputationChange;
    public bool strikeAdded;

    public bool correctType;
    public bool correctQuantity;
    public bool correctQuality;

}

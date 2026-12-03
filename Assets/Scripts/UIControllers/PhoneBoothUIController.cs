using JetBrains.Annotations;
using StarterAssets;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PhoneBoothUIController : MonoBehaviour
{

    //PhoneBoothUIController
    public static PhoneBoothUIController Instance;

    // EVENTS ----------------------------------------------------->


    // VARIABLES ----------------------------------------------------->

    // Lists to populate each section >>> NOW TAKEN FROM OTHER MANAGERS
    //private List<ObjectiveData> objList;
    //private List<RequestData> reqList;
    //private List<CustomerData> custList;

    // Data to populate RepPrefab when Obj button is pressed
    //private ReputationState repstate;

    // References to each UI/Canvas section objects that needs to be altered
    [Header("Main refs")]
    [SerializeField] private GameObject phoneBoothUIPanel;
    [SerializeField] private Transform contentPanel;

    // PREFABS
    [Header("Prefab Templates")]
    [SerializeField] private GameObject repPrefab;
    [SerializeField] private GameObject objPrefab;
    [SerializeField] private GameObject reqPrefab;
    [SerializeField] private GameObject custPrefab;

    // INSTANTIATED OBJECTS
    private List<GameObject> objObjects = new List<GameObject>();
    private List<GameObject> reqObjects = new List<GameObject>();
    private List<GameObject> custObjects = new List<GameObject>();

    // METHODS ----------------------------------------------------->

    // methods will most likely be triggered via events to help with decoupling
    private void EnterPhoneBooth() 
    {  
        phoneBoothUIPanel.SetActive(true);

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Mouse");
        CursorManager.Instance.UnlockCursor();

        PopulateObjectives(); // objectives always pops up first

    }


    // methods SPECIFICALLY for UI buttons
    public void OnObjectivesButton() 
    {
        // clear everything, then populate objectives
        PopulateObjectives();

    
    }
    public void OnRequestsButton() 
    {
        // clear everything, then populate requests
        PopulateRequests();
    }
    public void OnCustomersButton() 
    {
        // clear everything, then populate requests
        PopulateCustomers();

    }
    public void OnExitButton() 
    {
        ExitPhoneBooth();
    }

    // methods to populate each section. REMEBER TO SET THE Z TO 0, FOR SOME REASON IT ISN'T WHEN FIRST INSTANTIATED
    private void PopulateObjectives() // NEEDS TO ADD REP TO THE BEGINING OF LIST >> ALSO NEED NEW OBJ MANAGER 
    {
        // in a loop, instantiate an objective prefab, then call it's
        // methods to fill in the information.
        ClearCustomers();
        ClearObjectives();
        ClearRequests();

        //Debug.Log("Attempting to fill objectives!!!");

        //GameObject reputation = Instantiate(repPrefab, contentPanel);
        //// fill this repPrefab with info from ReputationManager
        //FillReputationPrefab(reputation);
        //objObjects.Add(reputation);

        //// set z = 0
        //RectTransform rect = reputation.GetComponent<RectTransform>();
        //Vector3 pos = rect.localPosition;
        //pos.z = 0;
        //rect.localPosition = pos;

        PopulateReputation();

        // next, fill the UI with the actual objectives
        foreach (ObjectiveData obj in ObjectiveManager.Instance.ActiveObjectives)
        {

            GameObject newObj = Instantiate(objPrefab, contentPanel);

            // set z = 0
            RectTransform rect2 = newObj.GetComponent<RectTransform>();
            Vector3 pos2 = rect2.localPosition;
            pos2.z = 0;
            rect2.localPosition = pos2;

            FillObjectivePrefab(obj, newObj);

            objObjects.Add(newObj);

        }


    } 

    private void PopulateReputation()
    {
        Debug.Log("Attempting to instantiate rep prefab!!!");

        GameObject reputation = Instantiate(repPrefab, contentPanel);
        // fill this repPrefab with info from ReputationManager
        FillReputationPrefab(reputation);

        // set z = 0
        RectTransform rect = reputation.GetComponent<RectTransform>();
        Vector3 pos = rect.localPosition;
        pos.z = 0;
        rect.localPosition = pos;

        objObjects.Add(reputation);

    }

    private void PopulateRequests() 
    {

        ClearCustomers();
        ClearObjectives();
        ClearRequests();



        foreach (RequestData req in RequestManager.Instance.ActiveRequests)
        {
            GameObject newReq = GameObject.Instantiate(reqPrefab, contentPanel);
            
            // fill in the prefab!
            FillRequestPrefab(req, newReq);

            // set z = 0
            RectTransform rect = newReq.GetComponent<RectTransform>();
            Vector3 pos = rect.localPosition;
            pos.z = 0;
            rect.localPosition = pos;


            // add the game object to a list to be able to clear on 
            reqObjects.Add(newReq);


            //newReq.GetComponent<RequestUI>().SetName(req.customer.npcProfile.name);
            //newReq.reqName.text = req.customer.npcProfile.name;
        }


    }
    private void PopulateCustomers() 
    {
        ClearCustomers();
        ClearObjectives();
        ClearRequests();

        foreach (CustomerData cust in RequestManager.Instance.Customers)
        {

            GameObject newCustomer = GameObject.Instantiate(custPrefab, contentPanel);

            FillCustomerPrefab(cust, newCustomer);

            // set z = 0
            RectTransform rect = newCustomer.GetComponent<RectTransform>();
            Vector3 pos = rect.localPosition;
            pos.z = 0;
            rect.localPosition = pos;

            custObjects.Add(newCustomer);


        }


    }

    private void FillReputationPrefab(GameObject repPrefab)
    {

        int repValue = ReputationManager.Instance.GetReputation();
        repPrefab.GetComponent<ReputationUI>().SetRepBar(repValue);

        string repTier = "";
        if (ReputationManager.Instance.GetReputationTier() == ReputationTier.Unknown)
        {
            repTier = "Unknown";
        } 
        else if (ReputationManager.Instance.GetReputationTier() == ReputationTier.Recognized)
        {
            repTier = "Recognized";
        }
        else if (ReputationManager.Instance.GetReputationTier() == ReputationTier.Established)
        {
            repTier = "Established";
        }
        else if (ReputationManager.Instance.GetReputationTier() == ReputationTier.WellKnown)
        {
            repTier = "WellKnown";
        }
        else if (ReputationManager.Instance.GetReputationTier() == ReputationTier.Infamous)
        {
            repTier = "Infamous";
        }
        repPrefab.GetComponent<ReputationUI>().SetTitle(repTier);

        float repMultiplier = ReputationManager.Instance.GetReputationMultiplier();
        repPrefab.GetComponent<ReputationUI>().SetMultiplier(repMultiplier);

    }

    // methods to update prefabs
    //private void FillReputationPrefab(ReputationState repState) { }
    private void FillObjectivePrefab(ObjectiveData obj, GameObject objPrefab) 
    {
        string objType = "";
        Color col = Color.white;
        if (obj.objectiveType == ObjectiveType.MainObjective)
        {
            objType = "Main Objective";
            col = Color.green;
        }
        else if (obj.objectiveType == ObjectiveType.SideObjective)
        {
            objType = "Side Objective";
            col = Color.purple;
        }
        objPrefab.GetComponent<ObjectiveUI>().SetType(objType, col);

        string objTitle = obj.objectiveName;
        objPrefab.GetComponent<ObjectiveUI>().SetTitle(objTitle);

        string objStatus = "";
        if (obj.objectiveStatus == ObjectiveStatus.Incomplete)
        {
            objStatus = "Incomplete";
        }
        else if (obj.objectiveStatus == ObjectiveStatus.Complete)
        {
            objStatus = "Complete";
        }
        objPrefab.GetComponent<ObjectiveUI>().SetStatus(objStatus);

        string objDescription = obj.objectiveDescription;
        objPrefab.GetComponent<ObjectiveUI>().SetDesc(objTitle);

        bool isCall = obj.isCall;
        objPrefab.GetComponent<ObjectiveUI>().SetCallButton(isCall);

    }

    private void FillRequestPrefab(RequestData req, GameObject newReq) 
    {

        newReq.GetComponent<RequestUI>().SetName(req.customer.npcProfile.npcName);

        if (req.requestType == CheeseType.Upper)
        {
            newReq.GetComponent<RequestUI>().SetType("Upper");
        } 
        else if (req.requestType == CheeseType.Downer) 
        {
            newReq.GetComponent<RequestUI>().SetType("Downer");
        }

        newReq.GetComponent<RequestUI>().SetQuantity("" + req.requestQuantity);


        if (req.requestQuality == Quality.Low)
        {
            newReq.GetComponent<RequestUI>().SetQuality("Low");
        }
        else if (req.requestQuality == Quality.Medium)
        {
            newReq.GetComponent<RequestUI>().SetQuality("Medium");

        }
        else if (req.requestQuality == Quality.High)
        {
            newReq.GetComponent<RequestUI>().SetQuality("High");
        }


        //newReq.GetComponent<RequestUI>().SetQuality("Low (placeholder)"); // will be an if statement later!!!

        newReq.GetComponent<RequestUI>().SetPayNum("" + req.estimatedPay);

    }

    private void FillCustomerPrefab(CustomerData cust, GameObject newCustomer) 
    { 

        newCustomer.GetComponent<CustomerUI>().SetName(cust.npcProfile.npcName);

        if (cust.isActiveCustomer)
        {
            newCustomer.GetComponent<CustomerUI>().SetStatus("ACTIVE");
        } 
        else
        {
            newCustomer.GetComponent<CustomerUI>().SetStatus("LOST");
        }

        string custTypePref = "";
        string custQualityPref = "";
        // push through proper cheese type pref
        if (cust.npcProfile.typePreference == CheeseType.Upper)
        {
            custTypePref = "Uppers";
        } 
        else if (cust.npcProfile.typePreference == CheeseType.Downer)
        {
            custTypePref = "Downers";
        }

        // push through proper cheese quality pref
        if (cust.npcProfile.qualityPreference == Quality.Low)
        {
            custQualityPref = "Low+";
        } 
        else if (cust.npcProfile.qualityPreference == Quality.Medium)
        {
            custQualityPref = "Medium+";
        }
        else if (cust.npcProfile.qualityPreference == Quality.High)
        {
            custQualityPref = "High+";
        }

        newCustomer.GetComponent<CustomerUI>().SetPreference(custTypePref, custQualityPref);

        newCustomer.GetComponent<CustomerUI>().SetStrikes("" + cust.strikeCount);


    }

    // methods to update ui lists >>> MAY NOT BE NEEDED ANYMORE!!!
    //public void AddObjective() { } // NEEDS OBJ DATA!
    //public void AddRequest() { } // NEEDS REQ DATA!
    //public void AddCustomer() { } // NEEDS CUSTOMER DATA!
    //public void RemoveObjective() { } // NEEDS OBJ DATA!
    //public void RemoveRequest() { } // NEEDS REQ DATA!
    //public void RemoveCustomer() { } // NEEDS CUSTOMER DATA!


    // methods to clear ui
    private void ClearObjectives() 
    {
        // this may not work--may have to ceate a new method to remove the specific reputation prefab

        foreach (GameObject obj in objObjects)
        {
            Destroy(obj);
        }

        objObjects.Clear();

    }
    private void ClearRequests() 
    {  
        foreach (GameObject req in reqObjects)
        {
            Destroy(req);
        }

        reqObjects.Clear();

    }    
    private void ClearCustomers() 
    {
        foreach (GameObject cust in custObjects)
        {
            Destroy(cust);
        }

        custObjects.Clear();


    }

    public void ExitPhoneBooth()
    {
        ClearCustomers();
        ClearObjectives();
        ClearRequests();
        phoneBoothUIPanel.SetActive(false);

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        CursorManager.Instance.LockCursor();
    }

    public void TemporarilyHidePhoneBoothUI()
    {
        phoneBoothUIPanel.SetActive(false);
    }



    // Unity Methods ----->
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
        PhoneBoothInteractionScript.OnPhoneBoothInteract += EnterPhoneBooth;
        //PhoneBoothInteractionScript.OnPhoneBoothInteract += PopulateRequests;
        //PhoneBoothInteractionScript.OnPhoneBoothInteract += PopulateCustomers;
    }

    private void OnDisable()
    {
        PhoneBoothInteractionScript.OnPhoneBoothInteract -= EnterPhoneBooth;
        //PhoneBoothInteractionScript.OnPhoneBoothInteract -= PopulateRequests;
        //PhoneBoothInteractionScript.OnPhoneBoothInteract -= PopulateCustomers;
    }



}

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Yarn.Unity;
public class NRYLevelManager : MonoBehaviour
{
    // FOR CHARLIE: COULD STORE ALL COMICCUTSCENEDATA FOR THIS SCENE HERE, AND EVEN TRIGGER THEM HERE TOO

    public static NRYLevelManager Instance;
    // handle checks:

    // how much money player has

    // what day it is

    // how many sold to this level

    // current part of main story

    // update main objective

    // boss fight? (rigged poker?)

    [Header("Comic Cutscenes")]
    public ComicCutsceneData renattoGetsALapDance;
    public ComicCutsceneData renattoTakesAVoyage;


    [Header("Bools")]
    public bool hasEnteredClubOnce = false;
    
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private bool tommyHintedAlex = false;
    [SerializeField] private bool tommyHintedHoshi = false;
    [SerializeField] private bool tommyHintedCecilia = false;
    [SerializeField] private bool completedFrancheesquaPhoneCall = false;
    [Header("Objectives")]
    [SerializeField] private int completedSales = 0;
    [SerializeField] private List<ObjectiveData> nryObjectives = new List<ObjectiveData>();

    private void Awake()
    {
        Instance = this;

        dialogueRunner.AddCommandHandler("Tommy_hint_alex", TommyHintAlex);
        dialogueRunner.AddCommandHandler("Tommy_hint_hoshi", TommyHintHoshi);
        dialogueRunner.AddCommandHandler("Tommy_hint_cecilia", TommyHintCecilia);
    }



    private void Start()
    {
        //ObjectiveManager.Instance.pages[0].objectives.Clear();
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");

        //InventorySystem.Instance.AddToCurrency(500);
        Debug.Log("Currency: " + InventorySystem.Instance.GetCurrency() );
        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCompleted += CompletedRequest;
        }

    }

    private void OnEnable()
    {
        StripClubEntrance.OnSCCutsceneTriggered += PrepareForCasinoFight;
    }

    private void OnDisable()
    {
        StripClubEntrance.OnSCCutsceneTriggered -= PrepareForCasinoFight;
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCompleted -= CompletedRequest;
        }
    }


    private void TommyHintAlex()
    {
        tommyHintedAlex = true;
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
    }
    private void TommyHintHoshi()
    {
        tommyHintedHoshi = true;
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
    }
    private void TommyHintCecilia()
    {
        tommyHintedCecilia = true;
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
    }
    private void CompletedRequest()
    {
        completedSales++;
        FrancheesquaPhoneCallCheck();
        
    }
    private void FrancheesquaPhoneCallCheck()
    {
        if (completedSales >= 3)
        {
            if(completedFrancheesquaPhoneCall == false)
            {
                completedFrancheesquaPhoneCall = true;
                ObjectiveManager.Instance.AddObjective(nryObjectives[0]);
            }
            
        }
    }
    private void InformantPhoneCallCheck()
    {
        if (tommyHintedAlex && tommyHintedHoshi && tommyHintedCecilia && completedSales >= 5)
        {
            ObjectiveManager.Instance.AddObjective(nryObjectives[1]);
            //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
            //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
        }
    }
    public void PrepareForCasinoFight()
    {
        //ObjectiveManager.Instance.pages[0].objectives.Add("Make at least 500 chedz to confront the cassino boss.");



    }






}

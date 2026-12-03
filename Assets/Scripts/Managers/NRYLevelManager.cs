using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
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
    public bool startFrancheesquaPhoneCall = false;
    public bool startInformant_First_PhoneCall = false;
    [SerializeField] private bool addFrancheesquaPhoneCallObjective = false;
    [SerializeField] private bool addFirstInformantPhoneCallObjective = false;
    [SerializeField] private bool firstTimeEnterCasino = true;
    [SerializeField] private bool stripclubBasement = false;
    private bool hasEnoughMoney = true;

    [Header("Objectives")]
    [SerializeField] private int completedSales = 0;
    [SerializeField] private List<ObjectiveData> nryObjectives = new List<ObjectiveData>();
    [Header("Scenes")]
    [SerializeField] private string casinoBossScene;

    private void Awake()
    {
        Instance = this;

        dialogueRunner.AddCommandHandler("Tommy_hint_alex", TommyHintAlex);
        dialogueRunner.AddCommandHandler("Tommy_hint_hoshi", TommyHintHoshi);
        dialogueRunner.AddCommandHandler("Tommy_hint_cecilia", TommyHintCecilia);
        dialogueRunner.AddCommandHandler("Rocco_check_money", RoccoCheckMoney);
        dialogueRunner.AddCommandHandler("Rocco_start_challenge",StartRoccoChallenge);
    }



    private void Start()
    {
        ObjectiveManager.Instance.ClearActiveObjectives();
        ObjectiveManager.Instance.AddObjective(nryObjectives[0]);
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");

        InventorySystem.Instance.AddToCurrency(10000);
        Debug.Log("Currency: " + InventorySystem.Instance.GetCurrency() );
        SubscribeToEvents();
        InformantFirstPhoneCallCheck();
    }

    private void SubscribeToEvents()
    {
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCompleted += CompletedRequest;
        }
        //CasinoEntrance.OnEnteredCasino += FirstTimeEnterCasinoCutscene;
        StripClubBasement.OnEnteredBasementStripClub += LapdanceStripclubCutscene;
        ObjectiveCallButton.PhoneCallRequested += PhoneCall;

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
        //CasinoEntrance.OnEnteredCasino -= FirstTimeEnterCasinoCutscene;
        StripClubBasement.OnEnteredBasementStripClub -= LapdanceStripclubCutscene;
        ObjectiveCallButton.PhoneCallRequested -= PhoneCall;
    }


    private void TommyHintAlex()
    {
        tommyHintedAlex = true;
        InformantFirstPhoneCallCheck();
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
    }
    private void TommyHintHoshi()
    {
        tommyHintedHoshi = true;
        InformantFirstPhoneCallCheck();
        //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
        //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
    }
    private void TommyHintCecilia()
    {
        tommyHintedCecilia = true;
        InformantFirstPhoneCallCheck();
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
        if (completedSales >= 1)
        {
            if(addFrancheesquaPhoneCallObjective == false && !startFrancheesquaPhoneCall)
            {
                addFrancheesquaPhoneCallObjective = true;
                ObjectiveManager.Instance.AddObjective(nryObjectives[1]);
            }
            
        }
    }
    private void InformantFirstPhoneCallCheck()
    {
        if (tommyHintedAlex && tommyHintedHoshi && tommyHintedCecilia && completedSales >= 1)
        {
            if(addFirstInformantPhoneCallObjective == false && !startInformant_First_PhoneCall)
            {
                addFirstInformantPhoneCallObjective = true;
                ObjectiveManager.Instance.AddObjective(nryObjectives[2]);
            }
            //ObjectiveManager.Instance.pages[0].objectives.Add("Ask around for Tommy.");
            //ObjectiveManager.Instance.pages[0].objectives.Add("Continue your 'business'.");
        }
    }
    private void PhoneCall()
    {
        if(startFrancheesquaPhoneCall == false)
        {
            DialogueManager.Instance.StartDialogue("Francheesqua_Phone_Call");
            startFrancheesquaPhoneCall = true;
            //ObjectiveManager.Instance.ClearActiveObjectives();
        }
        if(startInformant_First_PhoneCall == false)
        {
            DialogueManager.Instance.StartDialogue("Informant_First_Call");
            startInformant_First_PhoneCall = true;
            //ObjectiveManager.Instance.ClearActiveObjectives();
        }
    }
    // private void FirstTimeEnterCasinoCutscene(Transform transform)
    // {
    //     if(firstTimeEnterCasino)
    //     {
    //         firstTimeEnterCasino = false;
    //         //Casino first Introduction Cutscene
    //     }
    // }
    private void LapdanceStripclubCutscene()
    {
        if(!stripclubBasement && startInformant_First_PhoneCall)
        {
            //Stripclub first Introduction Cutscene
            ComicCutsceneManager.Instance.SetToPlayCutscene(renattoGetsALapDance);
            UnityEngine.Debug.Log("lapdance");
            stripclubBasement = true;
        }
    }
    public void RemoveFrancheesquaObjective()
    {
        
        ObjectiveManager.Instance.RemoveObjective(nryObjectives[1]);
        
    }
    public void RemoveInformant_First_Objective()
    {
        ObjectiveManager.Instance.RemoveObjective(nryObjectives[2]);
    }
    private void RoccoCheckMoney()
    {
        if(InventorySystem.Instance.GetCurrency() >= 10000)
        {
            dialogueRunner.VariableStorage.SetValue("$rocco_has_money",hasEnoughMoney);
            
        }
    }
    private void StartRoccoChallenge()
    {
        if (InventorySystem.Instance.GetCurrency() < 10000)
            return;

        InventorySystem.Instance.AddToCurrency(-10000);

        SceneManager.LoadScene(casinoBossScene);
    }
    public void PrepareForCasinoFight()
    {
        //ObjectiveManager.Instance.pages[0].objectives.Add("Make at least 500 chedz to confront the cassino boss.");
        SceneManager.LoadScene(casinoBossScene);


    }






}

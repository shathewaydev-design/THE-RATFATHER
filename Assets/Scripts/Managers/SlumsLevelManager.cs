using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
using System;

[System.Serializable]
public class SlumsTutorialSaveData
{
    public bool talkedToTommy;
    public bool talkedToFrancheesqua;
    public bool craftedCheese;
    public bool talkedToFrancheesquaAgain;

    public bool IsComplete =>
        talkedToTommy &&
        talkedToFrancheesqua &&
        craftedCheese &&
        talkedToFrancheesquaAgain;
}

public class SlumsLevelManager : MonoBehaviour, IDataPersistence
{
    public static SlumsLevelManager Instance;
    [Header("Tutorial Settings")]
    [SerializeField] private NPCProfile francheesquaProf;
    [SerializeField] private GameObject tutorialDoor;
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private List<ObjectiveData> slumpObjectives = new List<ObjectiveData>();

    [SerializeField] private NPCInteractionScript tommyNPC;
    [SerializeField] private NPCInteractionScript francheesquaNPC;
    SlumsTutorialSaveData tutorialData = new SlumsTutorialSaveData();
    [SerializeField] private bool introCutscenePlayed = false;

    [Header("Level NPCs")]
    [SerializeField] private List<GameObject> levelNPCS = new List<GameObject>();
    [SerializeField] private GameObject remiNPC;

    [Header("Cutscenes")]
    [SerializeField] private List<ComicCutscene> inGameScenes = new List<ComicCutscene>();

    public ComicCutsceneData introCutscene;
    public ComicCutsceneData renattoGetsAGift;
    public ComicCutsceneData renattoSeesAnOldFriend;

    [Header("Level Progression")]

    private int salesCompleted = 0;
    [SerializeField] private bool talkedToRemi = false;
    [SerializeField] private bool spawnedRemi = false;
    [SerializeField] private int moneyToTriggerCutscene = 1000;//actual in game is 25000?
    [SerializeField] private int moneyToPayOffDebt = 50000;
    [SerializeField] private int requiredDayForLevelComplete = 7;

    private bool transitionTriggered = false;
    private bool isSubscribedToCutsceneEvent = false;

    public event Action OnSlumsTutorialComplete;
    public event Action GameOver1;
    public event Action GameEnding1;
    
    private void OnEnable()
    {
        // InventorySystem.OnCurrencyChange += LevelCompCheck;

    }

    private void OnDisable()
    {
        if (ComicCutsceneManager.Instance != null && isSubscribedToCutsceneEvent)
        {
            ComicCutsceneManager.Instance.OnCutsceneFinished -= OnCutsceneFinished;
            
        }
        InventorySystem.OnCurrencyChange -= LevelCompCheck;
        isSubscribedToCutsceneEvent = false;
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCompleted -= RemiCheck;
        }
        if(DayManager.Instance != null)
        {
            DayManager.Instance.OnWeekEnd -= LevelCompCheck;
        }

        
        CookingManager.OnCheeseCrafted -= MarkCheeseCrafted;
        
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        if (dialogueRunner == null)
        {
            Debug.LogError("SlumsLevelManager: DialogueRunner is not assigned.", this);
            return;
        }

        dialogueRunner.AddCommandHandler("talked_to_francheesqua_1", MarkFrancheesquaIntroFinished);
        dialogueRunner.AddCommandHandler("Tommy_finished", MarkTalkedToTommy);
        dialogueRunner.AddCommandHandler("talked_to_francheesqua_2", MarkFrancheesquaFinalFinished);
        dialogueRunner.AddCommandHandler("Renatto_monologue", OnRenattoMonologueFinished);
        dialogueRunner.AddCommandHandler("Talked_to_Remi", TalkedToRemi);
    }

    private void Start()
    {   
        salesCompleted = 6;
        SubscribeToEvents();
        if (francheesquaProf == null || tutorialDoor == null)
        {
            Debug.LogError("SlumsLevelManager: Tutorial references are missing.",this);
            return;
        }
        ApplyTutorialState();
        if (!introCutscenePlayed)
        {
            introCutscenePlayed = true;
            ComicCutsceneManager.Instance.SetToPlayCutscene(introCutscene);
        }
        // InitializeLevel();

        //remiNPC.SetActive(false); 
    }
    public void InitializeLevel(GameData data)
    {
        LoadData(data);
        ApplyTutorialState();

        if (!introCutscenePlayed)
        {
            introCutscenePlayed = true;
            ComicCutsceneManager.Instance.SetToPlayCutscene(introCutscene);
        }
    }
    private void ApplyTutorialState()
    {
        if (tutorialData.IsComplete)
        {
            UnlockTutorialDoor();
            SetLevelNPCsActive(true);
        }
        else
        {
            SetLevelNPCsActive(false);
        }
    }
    private void OnCutsceneFinished()
    {
        DialogueManager.Instance.StartDialogue("Renatto_Introduction");
    }
    private void OnRenattoMonologueFinished()
    {
        Debug.Log("Tutorial: Talk to Tommy.");
    }
    public void MarkTalkedToTommy()
    {
        tutorialData.talkedToTommy = true;
        CheckTutorialCompletion();
    }

    public void MarkFrancheesquaIntroFinished()
    {
        tutorialData.talkedToFrancheesqua = true;
        CheckTutorialCompletion();
    }

    public void MarkCheeseCrafted(FinalResultCheese_Runtime finalResultCheeseRuntime)
    {
        //this is used to listen for tutorial session for now
        tutorialData.craftedCheese = true;
        CheckTutorialCompletion();
    }

    public void MarkFrancheesquaFinalFinished()
    {
        tutorialData.talkedToFrancheesquaAgain = true;
        CheckTutorialCompletion();
    }
    private void CheckTutorialCompletion()
    {
        if (tutorialData.IsComplete)
        {
            CompleteTutorial(); 
        }
    }
    public string GetTutorialDialogueNode(NPCInteractionScript npc)
    {
        if (npc == tommyNPC)
        {
            if (!tutorialData.talkedToTommy)
                return "Tommy_Introduction";

            return null;
        }

        if (npc == francheesquaNPC)
        {
            if (!tutorialData.talkedToFrancheesqua)
                return "Francheesqua_Introduction";
            if (tutorialData.craftedCheese && !tutorialData.talkedToFrancheesquaAgain)
            {
                return "Francheesqua_Slums_Done";
            }

            return "Francheesqua_Tutorial_Reminder";
        }

        return null;
    }
    private void CompleteTutorial()
    {
        UnlockTutorialDoor();
        SetLevelNPCsActive(true);
        ObjectiveData payOffDebtObjective = FindObjective("Pay Off Debt");
        if(ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.AddObjective(payOffDebtObjective);
        }
        OnSlumsTutorialComplete?.Invoke();
        Debug.Log("Slums tutorial completed!");
    }
    //this will be implemented when the tutorial is more fleshed out
    // private void UpdateTutorialObjective()
    // {
    //     ObjectiveData payOffDebtObjective = FindObjective("Pay Off Debt");
    //     if(ObjectiveManager.Instance != null)
    //     {
    //         ObjectiveManager.Instance.AddObjective(payOffDebtObjective);
    //     }
    // }

    private ObjectiveData FindObjective(string objectiveName)
    {
        foreach (ObjectiveData objective in slumpObjectives)
        {
            if (objective == null)
                continue;

            if (objective.objectiveName == objectiveName)
            {
                return objective;
            }
        }

        return null;
    }

    private void SetLevelNPCsActive(bool isActive)
    {
        foreach (GameObject npc in levelNPCS)
        {
            if (npc != null)
            {
                npc.SetActive(isActive);
            }
        }
    }

    //Remi Checks
    private void RemiCheck()
    {
        if (remiNPC == null)
        {
            Debug.LogError("SlumsLevelManager: Remi NPC reference is missing.", this);
            return;
        }
        Debug.Log("RemiCheck: Sales completed = " + salesCompleted);
        salesCompleted++;
        if (salesCompleted >= 5 && !spawnedRemi)
        {
            spawnedRemi = true;
            Debug.Log("Spawn Remi");
            remiNPC.SetActive(true);
            //spawn Remi so player can talk to him and trigger soldato cutscene later
        }
       
    }
    private void TalkedToRemi()
    {
        talkedToRemi = true;
        InventorySystem.Instance.AddToCurrency(100); // Add 100 chedz to the player's inventory
        //player needs to talk to Remi to trigger cutscene and transition to Soldato
    }
    //
    private void LevelCompCheck()
    {
        if (transitionTriggered)
            return;

        if (InventorySystem.Instance == null)
            return;

        if (InventorySystem.Instance.GetCurrency() >= moneyToTriggerCutscene )
        {
            if(DayManager.Instance != null)
            {
                if(DayManager.Instance.currentDay > requiredDayForLevelComplete && talkedToRemi)
                {
                    //player get enough chedz, talked to Remi, end of week
                    // Set this first so the transition cannot trigger more than once.
                    transitionTriggered = true;
                    salesCompleted = 0; // Reset the sales counter
                    TransitionToSoldato();
                }
                else if(DayManager.Instance.currentDay > requiredDayForLevelComplete && !talkedToRemi)
                {
                    //player DIDNT talk to Remi, end of week
                    //game over? player was not able to pay off debt
                    GameOver1?.Invoke();
                }
            }
        }
        else if(InventorySystem.Instance.GetCurrency() >= moneyToPayOffDebt && !talkedToRemi)
        {
            //TODO: does !talkedToRemi is needed?
            GameEnding1?.Invoke();
            //ending 1? player payed off debt but never able to defeat the rat mafia
            //they will come back for you later, but you are safe for now

        }
    }

    private void UnlockTutorialDoor()
    {
        if (tutorialDoor != null)
        {
            tutorialDoor.SetActive(false);
        }
        else
        {
            Debug.LogError("SlumsLevelManager: Tutorial door reference is missing.", this);
        }
    }

    private void TransitionToSoldato()
    {
        if (ComicCutsceneManager.Instance == null)
        {
            Debug.LogError("SlumsLevelManager: ComicCutsceneManager is missing.", this);
            return;
        }

        if (renattoGetsAGift == null)
        {
            Debug.LogError("SlumsLevelManager: Renatto gets a gift cutscene is missing.", this);
            return;
        }

        ComicCutsceneManager.Instance.SetToPlayCutscene(renattoGetsAGift);

        Debug.Log("Playing Renatto gets a gift cutscene and transitioning to Soldato.");
    }
    private void SubscribeToEvents()
    {
        if (ComicCutsceneManager.Instance != null)
        {
            ComicCutsceneManager.Instance.OnCutsceneFinished += OnCutsceneFinished;
            isSubscribedToCutsceneEvent = true;
        }
        else
        {
            Debug.LogError("SlumsLevelManager: ComicCutsceneManager instance is missing.", this);
        }
        if(RequestManager.Instance != null)
        {
            RequestManager.Instance.OnRequestCompleted += RemiCheck;
        }
        else
        {
            Debug.LogError("SlumsLevelManager: RequestManager instance is missing.", this);
        }
        if(DayManager.Instance != null)
        {
            DayManager.Instance.OnWeekEnd += LevelCompCheck;
        }
        else
        {
            Debug.LogError("SlumsLevelManager: DayManager instance is missing.", this);
        }

        CookingManager.OnCheeseCrafted += MarkCheeseCrafted;
        
    }
    public void LoadData(GameData data)
    {
        if (data.slumsTutorialSaveData == null)
        {
            tutorialData = new SlumsTutorialSaveData();
        }
        else
        {
            tutorialData = data.slumsTutorialSaveData;
        }

        introCutscenePlayed = data.introCutscenePlayed;
        }
    public void SaveData(ref GameData data)
    {
        data.slumsTutorialSaveData = tutorialData;
        data.introCutscenePlayed = this.introCutscenePlayed;
    }
}
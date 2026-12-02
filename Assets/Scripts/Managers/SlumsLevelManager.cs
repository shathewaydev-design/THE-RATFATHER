using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
using System;

public enum SlumsTutorialStage
{
    WaitingForIntroCutscene,
    PlayingOpeningMonologue,
    TalkToTommy,
    TalkToFrancheesqua,
    CraftCheese,
    TalkToFrancheesquaAgain,
    Complete
}

public class SlumsLevelManager : MonoBehaviour
{
    public static SlumsLevelManager Instance;
    [Header("Tutorial Settings")]
    [SerializeField] private NPCProfile francheesquaProf;
    [SerializeField] private GameObject tutorialDoor;
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private List<ObjectiveData> slumpObjectives = new List<ObjectiveData>();

    [SerializeField] private SlumsTutorialStage tutorialStage = SlumsTutorialStage.WaitingForIntroCutscene;
    [SerializeField] private NPCInteractionScript tommyNPC;
    [SerializeField] private NPCInteractionScript francheesquaNPC;

    [Header("Level NPCs")]
    [SerializeField] private List<GameObject> levelNPCS = new List<GameObject>();

    [Header("Cutscenes")]
    [SerializeField] private List<ComicCutscene> inGameScenes = new List<ComicCutscene>();

    public ComicCutsceneData introCutscene;
    public ComicCutsceneData renattoGetsAGift;
    public ComicCutsceneData renattoSeesAnOldFriend;

    [Header("Level Progression")]
    [SerializeField] private int moneyToTriggerCutscene = 1000;

    private bool transitionTriggered = false;
    private bool isSubscribedToCutsceneEvent = false;
    private void OnEnable()
    {
        CookingManager.OnCheeseCrafted += OnCheeseCrafted;
        InventorySystem.OnCurrencyChange += LevelCompCheck;
    }

    private void OnDisable()
    {
        CookingManager.OnCheeseCrafted -= OnCheeseCrafted;
        if (ComicCutsceneManager.Instance != null && isSubscribedToCutsceneEvent)
        {
            ComicCutsceneManager.Instance.OnCutsceneFinished -= OnCutsceneFinished;
            
        }
        InventorySystem.OnCurrencyChange -= LevelCompCheck;
        isSubscribedToCutsceneEvent = false;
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

        dialogueRunner.AddCommandHandler("slums_tutorial_intro_finished", OnTutorialIntroFinished);
        dialogueRunner.AddCommandHandler("slums_tutorial_final_finished", OnTutorialFinalFinished);
        dialogueRunner.AddCommandHandler("Tommy_finished", OnTommyDialogueFinished);
        dialogueRunner.AddCommandHandler("Renatto_monologue", OnRenattoMonologueFinished);
    }

    private void Start()
    {
        SubscribeToEvents();
        if (francheesquaProf == null || tutorialDoor == null)
        {
            Debug.LogError("SlumsLevelManager: Tutorial references are missing.",this);
            return;
        }

        // Keep the other NPCs unavailable until the tutorial is completed.
        SetLevelNPCsActive(false);

        if (introCutscene != null && ComicCutsceneManager.Instance != null)
        {
            ComicCutsceneManager.Instance.SetToPlayCutscene(introCutscene);
        }
        else
        {
            Debug.LogWarning("SlumsLevelManager: Intro cutscene or ComicCutsceneManager is missing.",this);
        }

        SetTutorialStage(SlumsTutorialStage.WaitingForIntroCutscene);
    }
    private void OnCutsceneFinished()
    {
        DialogueManager.Instance.StartDialogue("Renatto_Introduction");
        SetTutorialStage(SlumsTutorialStage.PlayingOpeningMonologue);
    }
    private void OnRenattoMonologueFinished()
    {
        if (tutorialStage != SlumsTutorialStage.PlayingOpeningMonologue)
            return;

        SetTutorialStage(SlumsTutorialStage.TalkToTommy);

        Debug.Log("Tutorial: Talk to Tommy.");
    }
    private void OnTommyDialogueFinished()
    {
        if (tutorialStage != SlumsTutorialStage.TalkToTommy)
            return;

        SetTutorialStage(SlumsTutorialStage.TalkToFrancheesqua);

        Debug.Log("Tutorial: Talk to Francheesqua.");
    }
    private void OnTutorialIntroFinished()
    {
        if (tutorialStage != SlumsTutorialStage.TalkToFrancheesqua)
            return;

        francheesquaProf.overrideNode = "Francheesqua_Tell_You_To_Make_Cheese";

        SetTutorialStage(SlumsTutorialStage.CraftCheese);

        Debug.Log("Tutorial: Collect ingredients and make cheese.");
    }

    private void OnCheeseCrafted(FinalResultCheese_Runtime cheese)
    {
        if (tutorialStage != SlumsTutorialStage.CraftCheese)
            return;

        francheesquaProf.overrideNode = "Francheesqua_Slums_Done";

        SetTutorialStage(SlumsTutorialStage.TalkToFrancheesquaAgain);

        Debug.Log("Tutorial: Cheese crafted! Talk to Francheesqua again.");
    }

    private void OnTutorialFinalFinished()
    {
        if (tutorialStage != SlumsTutorialStage.TalkToFrancheesquaAgain)
            return;

        francheesquaProf.overrideNode = null;

        SetTutorialStage(SlumsTutorialStage.Complete);

        UnlockTutorialDoor();
        SetLevelNPCsActive(true);

        Debug.Log("Slums tutorial completed!");
    }
    

    private void SetTutorialStage(SlumsTutorialStage newStage)
    {
        tutorialStage = newStage;

        switch (tutorialStage)
        {
            case SlumsTutorialStage.TalkToFrancheesqua:
            {
                ObjectiveData talkObjective = FindObjective("Talk To Francheesqua");

                if (talkObjective != null)
                {
                    ObjectiveManager.Instance.AddObjective(talkObjective);
                }
                break;
            }

            case SlumsTutorialStage.CraftCheese:
            {
                ObjectiveData talkObjective = FindObjective("Talk To Francheesqua");
                ObjectiveData cheeseObjective = FindObjective("Craft Cheese");

                if (talkObjective != null)
                {
                    ObjectiveManager.Instance.RemoveObjective(talkObjective);
                }
                if (cheeseObjective != null)
                {
                    ObjectiveManager.Instance.AddObjective(cheeseObjective);
                }

                Debug.Log("Objective: Craft cheese.");
                break;
            }

            case SlumsTutorialStage.TalkToFrancheesquaAgain:
            {
                ObjectiveData cheeseObjective = FindObjective("Craft Cheese");
                ObjectiveData talkAgainObjective = FindObjective("Talk to Francheesqua Again");

                if (cheeseObjective != null)
                {
                    ObjectiveManager.Instance.RemoveObjective(cheeseObjective);
                }
                if (talkAgainObjective != null)
                {
                    ObjectiveManager.Instance.AddObjective(talkAgainObjective);
                }

                break;
            }

            case SlumsTutorialStage.Complete:
            {
                ObjectiveData talkAgainObjective = FindObjective("Talk to Francheesqua Again");
                ObjectiveData debtObjective = FindObjective("Pay Off Debt");

                if (talkAgainObjective != null)
                {
                    ObjectiveManager.Instance.RemoveObjective(talkAgainObjective);
                }
                if (debtObjective != null)
                {
                    ObjectiveManager.Instance.AddObjective(debtObjective);
                }
                break;
            }
        }
    }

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
    public bool CanInteract(GameObject target)
    {
        switch (tutorialStage)
        {
            case SlumsTutorialStage.TalkToTommy:
                return target == tommyNPC.gameObject;

            case SlumsTutorialStage.TalkToFrancheesqua:
            case SlumsTutorialStage.TalkToFrancheesquaAgain:
                return target == francheesquaNPC.gameObject;

            case SlumsTutorialStage.CraftCheese:
                // Allow pickups and the cooking pot.
                return true;

            case SlumsTutorialStage.Complete:
                return true;

            default:
                return false;
        }
    }
    private void LevelCompCheck()
    {
        if (transitionTriggered)
            return;

        if (InventorySystem.Instance == null)
            return;

        if (InventorySystem.Instance.GetCurrency() >= moneyToTriggerCutscene)
        {
            // Set this first so the transition cannot trigger more than once.
            transitionTriggered = true;

            TransitionToSoldato();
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
    }
}
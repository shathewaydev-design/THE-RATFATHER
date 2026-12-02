using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SlumsLevelManager : MonoBehaviour
{
    public NPCProfile_New franProf;
    private int franTutorialStage = 0;

    public List<GameObject> levelNPCS;

    [SerializeField] private List<ComicCutscene> InGameScenes;

    // FOR CHARLIE: COULD STORE ALL COMICCUTSCENEDATA FOR THIS SCENE HERE, AND EVEN TRIGGER THEM HERE TOO
    public ComicCutsceneData introCutscene;
    public ComicCutsceneData renattoGetsAGift;
    public ComicCutsceneData renattoSeesAnOldFriend;
    public ComicCutsceneData renattoGetsALapdance;
    public ComicCutsceneData renattoTakesAVoyage;

    [SerializeField] private int moneyToTriggerCutscene = 1000;

    private void OnEnable()
    {
        
        InventorySystem.OnCurrencyChange += LevelCompCheck;
    }
    private void OnDisable()
    {
        
        InventorySystem.OnCurrencyChange -= LevelCompCheck;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ComicCutsceneManager.Instance.SetToPlayCutscene(introCutscene); // Intro!!!!!

        //ComicCutsceneManager.Instance.SetToPlayCutscene(renattoTakesAVoyage);
        //ComicCutsceneManager.Instance.SetToPlayCutscene(renattoGetsALapdance); // FOR TESTING!!!
        //ComicCutsceneManager.Instance.SetToPlayCutscene(renattoGetsAGift); // FOR TESTING
        //ComicCutsceneManager.Instance.SetToPlayCutscene(renattoSeesAnOldFriend); // FOR TESTING

    }

    // Update is called once per frame
    void Update()
    {



        if (franTutorialStage == 0 && franProf.GetState().hasMetPlayer)
        {
            //ObjectiveManager.Instance.pages[0].objectives.Remove("Talk to francheesqua.");
            //ObjectiveManager.Instance.ClearObjectives(0);
            //ObjectiveManager.Instance.pages[0].objectives.Add("Make a cheese. Grab several different ingredients.");

            franProf.GetState().SetDialogueNode("Francheesqua_Slums_Mid");

            franTutorialStage = 1;

        }

        if (franTutorialStage == 1 && InventorySystem.Instance.cheeseInventory.Count >= 1)
        {
            //ObjectiveManager.Instance.pages[0].objectives.Remove("Make a cheese. Grab several different ingredients.");
            //ObjectiveManager.Instance.ClearObjectives(0);
            //ObjectiveManager.Instance.pages[0].objectives.Add("Talk to francheesqua again.");
            franProf.GetState().SetDialogueNode("Francheesqua_Slums_Done");
            franTutorialStage = 2;
        }

        if (franTutorialStage == 2)
        {
            //ObjectiveManager.Instance.pages[0].objectives.Remove("Talk to francheesqua again.");
            //ObjectiveManager.Instance.ClearObjectives(0);
            //ObjectiveManager.Instance.pages[0].objectives.Add("Find other rats to sell to. Make more cheese.");
            //ObjectiveManager.Instance.pages[0].objectives.Add("Make enough money to pay off debt before the end of the week.");
            franTutorialStage = 3;

        }

        EnableNPCs();

        // LevelCompCheck();
    }

    private void EnableNPCs()
    {
        if (franTutorialStage == 3)
        {
            foreach (GameObject npc in levelNPCS)
            {
                npc.SetActive(true);
            }

            franTutorialStage++;
        }
    }

    bool transitionTriggered = false;
    private void LevelCompCheck()
    {
        if (!transitionTriggered)
        {
            if (InventorySystem.Instance.GetCurrency() >= moneyToTriggerCutscene)
            {

                TransitionToSoldato();
                transitionTriggered = true;
            }
        }
        else
        {
            return;
        }
        
    }

    private void TransitionToSoldato()
    {
        // scene management after stubbed cutscene!
        // add stubbed cutscene manager to level!

        //StubbedCutsceneManager.Instance.OpenCutscene(0);
        ComicCutsceneManager.Instance.SetToPlayCutscene(renattoGetsAGift);
        UnityEngine.Debug.Log("Play Rennato get a gift cutscene and Transitioning to Soldato!");


    }
}

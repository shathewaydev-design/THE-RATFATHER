using StarterAssets;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    private NPCInteractionScript currentNPC;

    // EVENTS ------------------------------------------------------->>>

    // VARIABLES ----------------------------------------------------->>>
    private bool isDialogueActive = false;
    // yarnspinner refs
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private CustomLineAdvancer customLineAdvancer;



    // METHODS ----------------------------------------------------->>>

    public void StartDialogue(string dialogueNode, NPCInteractionScript npc = null)
    {
        //for monologue
        if (dialogueRunner == null)
        {
            UnityEngine.Debug.LogError("Cannot start dialogue: DialogueRunner is null.");
            return;
        }
        if (string.IsNullOrEmpty(dialogueNode))
        {
            UnityEngine.Debug.LogError("Tried to start dialogue with NULL or empty node!");
            return;
        }

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Mouse");
        CursorManager.Instance.UnlockCursor();

        // TELL YARNSPINNER DIALOGUE SYSTEM TO PLAY DIALOGUE
        customLineAdvancer.OnDialogueStarted();
        dialogueRunner.StartDialogue(dialogueNode);
        isDialogueActive = true;
        //Dialogue UI
        UIManager_New.Instance.ShowDialoguePanel();
        currentNPC = npc;
    }
    public void StartConversation(string dialogueNode, NPCInteractionScript npc)
    {
        if (npc == null)
        {
            UnityEngine.Debug.LogError("Cannot start conversation: NPC is null.");
            return;
        }
        if (string.IsNullOrEmpty(dialogueNode))
        {
            UnityEngine.Debug.LogError("Tried to start dialogue with NULL or empty node!");
            return;
        }
    
        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Mouse");
        CursorManager.Instance.UnlockCursor();

        // TELL YARNSPINNER DIALOGUE SYSTEM TO PLAY DIALOGUE
        customLineAdvancer.OnDialogueStarted();
        dialogueRunner.StartDialogue(dialogueNode);
        isDialogueActive = true;
        //Dialogue UI
        UIManager_New.Instance.ShowDialoguePanel();
        currentNPC = npc;
    }

    public void EndConversation() // CALLED VIA DIALOGUE RUNNER
    {
        isDialogueActive = false;
        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        CursorManager.Instance.LockCursor();

        // DISABLE FURTHER INPUT
        customLineAdvancer.OnDialogueComplete();

    }
    public bool GetIsDialogueActive()
    {
        return isDialogueActive;
    }
    public void DialogueActive()
    {
        isDialogueActive = true;
    }
    // Unity Methods --->

    private void Awake()
    {

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);



        // ADD EVENTS THAT CAN BE USED IN YARN SCRIPTS!
        dialogueRunner.AddCommandHandler("begin_free_sample", BeginFreeSample);
        dialogueRunner.AddCommandHandler("begin_selling", BeginSelling);
        dialogueRunner.AddCommandHandler("end_conversation", EndConversation);
        dialogueRunner.AddCommandHandler("dialogue_active", DialogueActive);
        dialogueRunner.AddCommandHandler("activate_inventory_consequence", ActivateInventoryConsequence);
        dialogueRunner.AddCommandHandler("activate_currency_consequence", ActivateCurrencyConsequence);
        
    }

    public void BeginSelling() // should bring up inventory. Only the cheese inventory should be available (other tabs unclickable)
    {
        // PLEASE FILL THIS OUT. IT SHOULD BE SIMPLE
        // YOU ALSO NEED TO FIX UP THE CODE THAT CHECKS WHETHER 
        // OR NOT IT IS A TIME TO SELL WHEN INVENTORY IS UP.
        // YOU ALSO NEED TO ACOUNT FOR PLAYERS SELECTING A CERTAIN AMOUNT/TYPE OF CHEESE WITH OUR NEW
        // REQUEST SYSTEM
        // PLEASE REVIEW EVERYTHING AND KEEP IT SIMPLE, STUPD, BUT CLEVER!!
        // REMEMBER, YOU ARE A PROGRAMMER! I SHOULDN'Y HAVE TO HOLD YOUR HAND THROGUH THIS.
        // I SHOULD BE ABLE TO TRUST THAT I CAN ASK YOU FOR A SIMPLE SYSTEM LIKE THIS
        // AND YOU'RE ABLE TO REVIEW WHAT YOU NEED AND CREATE IT
        UnityEngine.Debug.Log("Begin selling");
        if (currentNPC == null)
            return;

        RequestData request = RequestManager.Instance.GetActiveRequest(currentNPC.profile);

        if (request == null)
            return;

        DeliveryUIController.Instance.OpenDelivery(request);
        // TODO:
        // 1. Set UseButton mode to Selling.
        // 2. Open inventory.
        // 3. Let the player select cheese.
        // 4. Pass selected cheese to the request/selling system.
    }
    public void BeginFreeSample()
    {
        UnityEngine.Debug.Log("Begin free sample");
        if (currentNPC == null)
        {
            UnityEngine.Debug.LogError("No active NPC for free sample!");
            return;
        }

        // Tell the UseButton that the selected cheese is a free sample,
        // not a normal sale or something the player consumes.
        InventoryUIController.Instance.useButton.GetComponent<UseButton>().SetUseButtonMode(UseButtonMode.FreeSample);
        InventoryUIController.Instance.ToggleInventory();
        CursorManager.Instance.UnlockCursor();
    }
    public void SubmitFreeSample(FinalResultCheese_Runtime cheese)
    {
        if (currentNPC == null || cheese == null)
        {
            UnityEngine.Debug.LogError("Cannot submit free sample: missing NPC or cheese.");
            return;
        }

        bool accepted = EvaluateFreeSample(cheese);

        if (accepted)
        {
            UnityEngine.Debug.Log($"{currentNPC.profile.npcName} accepted the sample!");

            // Update the NPC's runtime state.
            currentNPC.BecomeCustomer();

            // TODO: Register this NPC with RequestManager.

            // RequestManager.Instance.RegisterCustomer(currentNPC.Profile);

            // Start the acceptance dialogue.
            StartConversation(currentNPC.profile.sampleAcceptedNode, currentNPC);
        }
        else
        {
            UnityEngine.Debug.Log($"{currentNPC.profile.npcName} rejected the sample.");

            // Do not change customer state.
            // The player can try another sample next time.

            StartConversation(currentNPC.profile.sampleRejectedNode, currentNPC);
        }
    }
    private void ActivateInventoryConsequence()
    {
        InventorySystem.Instance.SubtractFromCurrency(-200);
    }
    private void ActivateCurrencyConsequence()
    {
        InventorySystem.Instance.ApplyCheesePenalty();
    }
    private bool EvaluateFreeSample(FinalResultCheese_Runtime cheese)
    {

        bool correctType = cheese.finalResultCheese.cheeseType == currentNPC.profile.typePreference;

        bool sufficientQuality = cheese.finalResultCheese.quality >= currentNPC.profile.qualityPreference;

        return correctType && sufficientQuality;
    }

    


}

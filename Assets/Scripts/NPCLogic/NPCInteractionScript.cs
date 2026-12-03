using System;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Diagnostics;
public class NPCInteractionScript : MonoBehaviour, IInteractable
{

    public NPCProfile profile;
    public NPCState npcState;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI npcName;
    public Animator promptAnimator;
    [SerializeField] private GameObject promptCanvas;
    // [SerializeField] private GameObject TrustPanel;
    // [SerializeField] private GameObject TrustIndicator;



    private void Awake()
    {
        if (profile == null)
        {
            UnityEngine.Debug.LogError(
                $"NPC Profile missing on {gameObject.name}"
            );
            return;
        }

        npcState = new NPCState();
        npcState.hasMetPlayer = false;
        npcState.isCustomer = false;
        npcState.currDialogueNode = profile.introNode;

        if (npcName != null)
            npcName.text = profile.npcName;
    }

    // void Update()
    // {

    // }


    // void OnEnable()
    // {

    // }

    // void OnDisable()
    // {

    // }

    public void Interact()
    {
        // NOTE FOR CHARLIE: YOU COULD CHANGE THIS TO UTILIZE A HELPER METHOD THAT SETS NPCSTATE'S 
        // currDialogueNode, THEN SIMPLY JUST CALL DialogueManager.Instance.StartConversation(profile.introNode); HERE!!!
        // FIGURE IT OUT PLEASE

        if (profile == null || DialogueManager.Instance == null)
            return;
        //FOR TUTORIAL - THIS WOULD ONLY RUN DURING TUTORIAL
        if (SlumsLevelManager.Instance != null)
        {
            string tutorialNode = SlumsLevelManager.Instance.GetTutorialDialogueNode(this);

            if (!string.IsNullOrEmpty(tutorialNode))
            {
                DialogueManager.Instance.StartConversation(tutorialNode,this);
                return;
            }
        }

        if (!npcState.hasMetPlayer)
        {
            npcState.hasMetPlayer = true;

            // trigger new dialoguemanager (yarnspinner) with profile.introNode
            DialogueManager.Instance.StartConversation(profile.introNode, this);
            return;
        }
        // else if(npcState.isCustomer)
        // {
        //     DialogueManager.Instance.StartConversation(profile.customerNode, this);
        // }

        CustomerData customer = RequestManager.Instance.GetCustomer(profile);

        if (customer == null || !customer.isActiveCustomer)
        {
            // No longer a customer.
            //play noLongerCustomerNode
            return;
        }
        RequestData request = RequestManager.Instance.GetActiveRequest(profile);
        // NEED TO CHECK IF THEY HAVE AN ACTIVE REQUEST. IF NOT, THEN PLAY THE NOREQUESTNODE
        if (request == null)
        {
            // Customer is waiting for a new request.
            DialogueManager.Instance.StartConversation(profile.noRequestNode, this);
            return;
        }

        if (!request.hasBeenViewed)
        {
            // Player needs to check the phone booth first.
            DialogueManager.Instance.StartConversation(profile.checkPhoneboothNode, this);
            return;
        }

        // Start cheese delivery dialogue.
        DialogueManager.Instance.StartConversation(profile.customerNode, this);
    }
    
    public void BecomeCustomer()
    {
        npcState.hasMetPlayer = true;
        npcState.isCustomer = true;

        // TODO: Register with RequestManager once its
        // customer registration flow is finalized.
        RequestManager.Instance.RegisterCustomer(profile);
    }

    


    // UI PROMPT POPUP & INTERACTION ---------------------------------------->
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (promptAnimator != null)
            {
                //promptCanvas.transform.position += new Vector3(0, 2f, 0); // making "E" appear obce npc heads
                promptAnimator.SetBool("UIappeared", true);
                promptAnimator.SetTrigger("UIappearing");
            }

        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (promptAnimator != null)
            {
                promptAnimator.SetBool("UIappeared", false);
                promptAnimator.SetTrigger("UIdisappearing");
                //promptCanvas.transform.position += new Vector3(0, -2f, 0); // go back to below npc heads
            }
        }
    }
}




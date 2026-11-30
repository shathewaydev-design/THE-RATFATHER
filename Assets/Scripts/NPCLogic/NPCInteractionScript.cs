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
        npcState = new NPCState();
        npcState.hasMetPlayer = false;
        npcState.isCustomer = false;
        npcState.currDialogueNode = profile.introNode;
        if (profile == null)
        {
            UnityEngine.Debug.LogError($"NPC Profile missing on {gameObject.name}");
            return;
        }
        //profile.npcState = npcState;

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
        if (!npcState.hasMetPlayer)
        {
            npcState.hasMetPlayer = true;

            // trigger new dialoguemanager (yarnspinner) with profile.introNode
            DialogueManager.Instance.StartConversation(profile.introNode, this);
            return;
        }
        else if(npcState.isCustomer)
        {
            DialogueManager.Instance.StartConversation(profile.customerNode, this);
        }
        /*
        // NEED TO CHECK IF THEY HAVE AN ACTIVE REQUEST. IF NOT, THEN PLAY THE NOREQUESTNODE
        if (!RequestManager.Instance.HasActiveRequest(profile))
        {
            DialogueManager.Instance.StartConversation(profile.noRequestNode);
            return;
        }

        // trigger new dialoguemanager (yarnspinner) with profile.customerNode
        DialogueManager.Instance.StartConversation(profile.customerNode);
        */
        

        UnityEngine.Debug.Log("talk npc");
    }
    public void BecomeCustomer()
    {
        npcState.hasMetPlayer = true;
        npcState.isCustomer = true;

        // TODO: Register with RequestManager once its
        // customer registration flow is finalized.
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




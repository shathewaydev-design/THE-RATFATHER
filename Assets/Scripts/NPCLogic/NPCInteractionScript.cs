using System;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Diagnostics;
public class NPCInteractionScript : MonoBehaviour, IInteractable
{

    [SerializeField] private NPCProfile profile;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI npcName;
    public Animator promptAnimator;
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private GameObject TrustPanel;
    [SerializeField] private GameObject TrustIndicator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created   
    void Start()
    {
        NPCState npcState = new NPCState();
        npcState.hasMetPlayer = false;
        npcState.isCustomer = false;
        npcState.currDialogueNode = profile.introNode;

        profile.npcState = npcState;

    }

    // Update is called once per frame
    void Update()
    {

    }


    void OnEnable()
    {

    }

    void OnDisable()
    {

    }

    public void Interact()
    {
        // NOTE FOR CHARLIE: YOU COULD CHANGE THIS TO UTILIZE A HELPER METHOD THAT SETS NPCSTATE'S 
        // currDialogueNode, THEN SIMPLY JUST CALL DialogueManager.Instance.StartConversation(profile.introNode); HERE!!!
        // FIGURE IT OUT PLEASE


        if (!profile.npcState.hasMetPlayer)
        {
            // ALSO NEED TO CHECK IF THE FREE SAMPLE WAS SUCCESFUL
            // IF NOT, HAS MET PLAYER NEEDS TO STAY TRUE
            // FOR NOW, ALL FREE SAMPLE CHECKS CAN BE SUCCESFUL FOR TESTING PURPOSE

            profile.npcState.hasMetPlayer = true;

            // trigger new dialoguemanager (yarnspinner) with profile.introNode
            UnityEngine.Debug.Log("intro to npc");
            DialogueManager.Instance.StartConversation(profile.introNode);
            return;
        }

        // NEED TO CHECK IF THEY HAVE AN ACTIVE REQUEST. IF NOT, THEN PLAY THE NOREQUESTNODE
        if (!RequestManager.Instance.HasActiveRequest(profile))
        {
            DialogueManager.Instance.StartConversation(profile.noRequestNode);
            return;
        }

        // trigger new dialoguemanager (yarnspinner) with profile.customerNode
        DialogueManager.Instance.StartConversation(profile.customerNode);
        UnityEngine.Debug.Log("talk npc");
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




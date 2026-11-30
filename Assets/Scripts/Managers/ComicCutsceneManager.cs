using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Yarn.Unity;

public class ComicCutsceneManager : MonoBehaviour
{
    public static ComicCutsceneManager Instance;

    // FOR CHARLIE TO DO:
    // CREATE AND STORE ALL COMIC CUTSCENE DATA (may have to be stored in another manager)
    // PASS THEM THROUGH HERE WHEN STARTING A CUTSCENE!!!
    // LOOK AT THE METHODS I TELL YOU TO FILL OUT!! THERE ARE SOME PARTIALLY DONE THAT I STILL NEED YOU
    // TO FILL OUT SECTIONS FOR!!!

    // sophia to do:
    // finish fade in and out ui to properly show up via code
    // attatch yarn if possible
    // figure out how to go abouit if a panel needs to repeat

    // EVENTS --------------------------------------->>>
    // we could use events to start cutscenes. however, if you do not feel like doing that, i'll allow 
    // Instance to be used


    // VARIABLES --------------------------------------->>>
    private ComicCutsceneData currCutscene;

    [SerializeField] private InputActionReference advanceAction;

    private bool inCutscene;

    private int currCutsceneIndex;

    [SerializeField] private GameObject cutscenePanel; // turn on when starting cutscene
    [SerializeField] private Image currComicPanel; // change on-click

    //public ComicCutsceneData currCutscene;
    //public GameObject cutscenePanel;
    ////public GameObject comicPanel;
    //public Image currComicPanel;


    // METHODS --------------------------------------->>>
    public void SetToPlayCutscene(ComicCutsceneData newCutscene) // THIS IS WHAT SHOULD BE CALLED OUTSIDE OF THIS METHOD WHEN USING INSTANCE
    {

        currCutscene = newCutscene;
        StartCutscene();

    }

    private void StartCutscene() 
    {
        if (currCutscene == null)
            return;

        cutscenePanel.SetActive(true);

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Mouse");
        CursorManager.Instance.UnlockCursor();

        inCutscene = true;
        currCutsceneIndex = 0;

        if (currCutscene.bkg != null)
        {
            PlayBKGSound();
        }

        if (currCutscene.fadesOut)
        {
            // PLAY FADEOUT ANIM
        }


        if (currCutscene.hasDialogue)
        {
            // trigger yarnspinner

        }


    }

    private void EndCustscene() 
    {
        if (currCutscene.fadesIn) 
        { 
            // PLAY FADE IN ANIM
        
        }

        if (currCutscene.teleportPlayer)
        {
            // teleport player
            // FOR CHARLIE: UTILIZE EVENT FOR PLAYER TELEPORT SCRIPT THAT LIVES ON THE PLAYER OBJECT
        }

        if (currCutscene.newSceneTeleport)
        {
            // teleport player
            // FOR CHARLIE: SEND PLAYER TO THE CORRECT SCENE USING THE newSceneName STRING ON CURRCUTSCENE
        }



        inCutscene = false;
        currCutsceneIndex = 0;

        cutscenePanel.SetActive(false);

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        CursorManager.Instance.LockCursor();

    }

    private void ChangeCurrPanel()
    {
        // ui related things here!!

        //change the curr panel
        currComicPanel.sprite = currCutscene.panelList[currCutsceneIndex].panelImg;

    }

    private void PlayBKGSound()
    {
        // FOR CHARLIE: 
        // FILL THIS METHOD OUT
        // WITH PROPER REF TO AUDIO SOURCE
        // TO PLAY THE AUDIO CLIP IN CURRCUTSCENE
    }

    private void PlaySoundEffect()
    {
        if (currCutscene.panelList[currCutsceneIndex].soundEffect == null)
            return;
        
        // FOR CHARLIE: 
        // FILL THIS METHOD OUT
        // PLAY THE AUDIO CLIP IN THE CURRENT COMIC PANEL DATA FROM THE LIST IN CURRCUTSCENE
        // MAKE SURE THE AUDIO DOESN'T LOOP OR GET CUT OFF!!! 


    }

    // Unity Methods --->>>

    private void Awake()
    {

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);


    }

    private void Update()
    {
        if (inCutscene && advanceAction.action.WasPressedThisFrame())
        {
            if (currCutsceneIndex > currCutscene.panelList.Count - 1)
            {
                EndCustscene();
                return;
            }

            currCutsceneIndex++;
            ChangeCurrPanel();
            PlaySoundEffect();

        }
    }


}

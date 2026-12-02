using StarterAssets;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Yarn.Unity;
using UnityEngine.SceneManagement;

public class ComicCutsceneManager : MonoBehaviour
{
    public static ComicCutsceneManager Instance;

    // FOR CHARLIE TO DO:
    // CREATE AND STORE ALL COMIC CUTSCENE DATA (may have to be stored in another manager)
    // PASS THEM THROUGH HERE WHEN STARTING A CUTSCENE!!!
    // LOOK AT THE METHODS I TELL YOU TO FILL OUT!! THERE ARE SOME PARTIALLY DONE THAT I STILL NEED YOU
    // TO FILL OUT SECTIONS FOR!!!
    // WITHDRAWAL CAN'T TRIGGER THROUGH CUTSCENES!!!!!!

    // sophia to do:
    // finish fade in and out ui to properly show up via code
    // attatch yarn if possible
    // figure out how to go abouit if a panel needs to repeat

    // EVENTS --------------------------------------->>>
    // we could use events to start cutscenes. however, if you do not feel like doing that, i'll allow 
    // Instance to be used


    // VARIABLES --------------------------------------->>>
    //[SerializeField] ComicCutsceneData testIntro;
    private ComicCutsceneData currCutscene;

    [SerializeField] private InputActionReference advanceAction;

    private bool inCutscene;

    private int currCutsceneIndex;

    [SerializeField] private GameObject cutscenePanel; // turn on when starting cutscene
    [SerializeField] private Image currComicPanel; // change on-click

    public GameObject dialoguePanel; // testing -- dialogue panel may have to be set on manually for cutscenes

    // fade in/out controllers
    [SerializeField] private GameObject fadeIn;
    [SerializeField] private GameObject fadeOut;
    [SerializeField] private Animator fadeOutAnimator;
    [SerializeField] private Animator fadeInAnimator;
    private bool fadeOver = false;

    // handle dialogue for comic cutscene
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private CustomLineAdvancer customLineAdvancer;

    // for cutscene audio
    [SerializeField] private AudioSource cutsceneAudioSource;

    public event Action OnCutsceneFinished;

    //public ComicCutsceneData currCutscene;
    //public GameObject cutscenePanel;
    ////public GameObject comicPanel;
    //public Image currComicPanel;


    // METHODS --------------------------------------->>>
    public void SetToPlayCutscene(ComicCutsceneData newCutscene) // THIS IS WHAT SHOULD BE CALLED OUTSIDE OF THIS METHOD WHEN USING INSTANCE
    {

        currCutscene = newCutscene;

        if (currCutscene == null)
            return;

       StartCutscene();

    }

    private void StartCutscene() 
    {

        cutscenePanel.SetActive(true);
        dialoguePanel.SetActive(true);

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
            //StartCoroutine(FadeOutIntoCutscene());

        }


        if (currCutscene.hasDialogue)
        {
            // trigger yarnspinner

            customLineAdvancer.OnDialogueStarted();
            dialogueRunner.StartDialogue(currCutscene.dialogueNode);


        }

        currComicPanel.sprite = currCutscene.panelList[0].panelImg;
        currCutsceneIndex++;



    }

    public IEnumerator FadeIntoGame()
    {

        fadeIn.SetActive(true);

        //StartCoroutine(PlayFadeInAnimation("FadeIn"));

        yield return StartCoroutine(PlayFadeInAnimation("FadeIn"));

        // remember to set active false later

        


    }

    public IEnumerator FadeOutIntoCutscene()
    {
        // set fade out true
        fadeOut.SetActive(true);

        //StartCoroutine(PlayFadeOutAnimation("FadeOut"));

        yield return StartCoroutine(PlayFadeOutAnimation("FadeOut"));

        // set the animation trigger
        // wait for animation to finsih
        // reset trigger
        // set fadeOverTrue
        // then set it false once the state is returned 



    }


    private IEnumerator PlayFadeInAnimation(string trigger)
    {
        fadeOver = false;

        // Start the animation
        fadeInAnimator.SetTrigger(trigger);

        // Wait until the animation itself signals completion
        yield return new WaitUntil(() => fadeOver);

        // Wait until the Animator has returned to Idle
        yield return new WaitUntil(() =>
            fadeInAnimator.GetCurrentAnimatorStateInfo(0).IsName("FadeOutIdle")
            && !fadeInAnimator.IsInTransition(0)
        );

        // Reset the completion flag
        fadeOver = false;
    }


    
    private IEnumerator PlayFadeOutAnimation(string trigger)
    {
        fadeOver = false;

        // Start the animation
        fadeOutAnimator.SetTrigger(trigger);

        // Wait until the animation itself signals completion
        yield return new WaitUntil(() => fadeOver);

        // Wait until the Animator has returned to Idle
        yield return new WaitUntil(() =>
            fadeOutAnimator.GetCurrentAnimatorStateInfo(0).IsName("FadeOutIdle")
            && !fadeOutAnimator.IsInTransition(0)
        );

        // Reset the completion flag
        fadeOver = false;



    }


    public void OnFadeAnimationFinished()
    {
        fadeOver = true;
        fadeOutAnimator.ResetTrigger("FadeOut");
        fadeInAnimator.ResetTrigger("FadeIn");

        fadeIn.SetActive(false);
        fadeOut.SetActive(false);

    }




    public void EndCutscene() 
    {
        if (currCutscene.fadesIn) 
        {
            // PLAY FADE IN ANIM
            //StartCoroutine(FadeIntoGame());
        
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
            ChangeScene();
        }



        inCutscene = false;
        currCutsceneIndex = 0;

        cutscenePanel.SetActive(false);

        // disable further input
        customLineAdvancer.OnDialogueComplete();

        cutsceneAudioSource.Stop();

        // SWITCH INPUT MAP
        ThirdPersonController.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player");
        CursorManager.Instance.LockCursor();
        OnCutsceneFinished?.Invoke();
    }

    public void ChangeCurrPanel() // called via yarn spinner!!!
    {
        // ui related things here!!

        //change the curr panel

        if (currCutsceneIndex >= currCutscene.panelList.Count)
        {
            //EndCustscene();
            //return;
        }

        currComicPanel.sprite = currCutscene.panelList[currCutsceneIndex].panelImg;
        PlaySoundEffect();

        currCutsceneIndex++;
        //ChangeCurrPanel();


    }

    private void PlayBKGSound()
    {


        if (currCutscene.bkg == null)
            return;

        cutsceneAudioSource.clip = currCutscene.bkg;
        cutsceneAudioSource.Play();


    }

    private void PlaySoundEffect()
    {
        if (currCutsceneIndex >= currCutscene.panelList.Count)
            return;

        if (currCutscene.panelList[currCutsceneIndex].soundEffect == null)
            return;

        cutsceneAudioSource.PlayOneShot(currCutscene.panelList[currCutsceneIndex].soundEffect);
        


    }

    public void ChangeScene()
    {
        string sceneName = currCutscene.newSceneName;
        if(sceneName != null && sceneName != "")
        {
            SceneManager.LoadSceneAsync(sceneName);
        }
        // FOR CHARLIE:
        // FILL OUT THIS METHOD 
        // MAKE IT SO IT WILL TELEPORT THE PLAYER TO THE 
        // CORRECT SCENE

    }

    // Unity Methods --->>>

    private void Awake()
    {

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        dialogueRunner.AddCommandHandler("change_panel", ChangeCurrPanel);
        dialogueRunner.AddCommandHandler("end_cutscene", EndCutscene);

        dialogueRunner.AddCommandHandler("fadeout_into_cutscene", FadeOutIntoCutscene);
        dialogueRunner.AddCommandHandler("fadein_into_game", FadeIntoGame);
    }

    private void Start()
    {
        //StartCoroutine(FadeOutIntoCutscene());
        //dialogueRunner.AddCommandHandler("change_panel", ChangeCurrPanel);

        //SetToPlayCutscene(testIntro);

    }

    private void Update()
    {
        if (inCutscene && !currCutscene.hasDialogue && advanceAction.action.WasPressedThisFrame())
        {

            if (currCutsceneIndex >= currCutscene.panelList.Count)
            {
                EndCutscene();
                return;
            }

            ChangeCurrPanel();

        }
    }


}

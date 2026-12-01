using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ComicCutsceneData", menuName = "Scriptable Objects/ComicCutsceneData")]
public class ComicCutsceneData : ScriptableObject
{
    // needs list of comicpaneldata
    public List<ComicPanelData> panelList;
    // needs bkg music or sound
    public AudioClip bkg;

    // has dialogue? for things like stubbed cutscenes or cutscenes that don't need dialogue
    public bool hasDialogue;
    public string dialogueNode;

    // teleports player? if player needs to be teleported to a location after a cutscene ends
    public bool teleportPlayer; // will be handled via an event
    public Transform teleLocation; // can be passed through the event trigger

    // puts player into a new scene? if player needs to be put into a new scene
    public bool newSceneTeleport; // will be handled via an event
    public string newSceneName;

    // fade in?
    // fade out?
    public bool fadesIn; // FADES INTO GAME (STARTS as black screen)
    public bool fadesOut; // FADES OUT OF GAME (ENDS as a black screen)
}

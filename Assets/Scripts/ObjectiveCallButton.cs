using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ObjectiveCallButton : MonoBehaviour
{
    public void PhoneCall()
    {
        if(NRYLevelManager.Instance.startFrancheesquaPhoneCall == false)
        {
            if(DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue("Francheesqua_Phone_Call");
                NRYLevelManager.Instance.startFrancheesquaPhoneCall = true;
                NRYLevelManager.Instance.RemoveFrancheesquaObjective();
                PhoneBoothUIController.Instance.ExitPhoneBooth();
            }

        }
        else if(NRYLevelManager.Instance.startInformant_First_PhoneCall == false)
        {
            if(DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue("Informant_First_Call");
                NRYLevelManager.Instance.startInformant_First_PhoneCall = true;
                NRYLevelManager.Instance.RemoveInformant_First_Objective();
                PhoneBoothUIController.Instance.ExitPhoneBooth();
            }
        }
        
    }
}
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class ObjectiveCallButton : MonoBehaviour
{
    public static event Action PhoneCallRequested;
    public void PhoneCall()
    {
        PhoneCallRequested?.Invoke();
        
        PhoneBoothUIController.Instance.TemporarilyHidePhoneBoothUI();
        //PhoneBoothUIController.Instance.ExitPhoneBooth();
    }
            
}
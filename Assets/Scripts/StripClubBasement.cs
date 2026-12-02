using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class StripClubBasement : MonoBehaviour
{

    public static event Action OnEnteredBasementStripClub;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnEnteredBasementStripClub?.Invoke();
        }
    }


}
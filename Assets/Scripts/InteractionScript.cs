using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

interface IInteractable
{
    public void Interact();
}
public class InteractionScript : MonoBehaviour
{
    private List<IInteractable> interactablesInRange = new();//closest object gets interacted first

    public InputActionAsset InputActions;//import all function from the input system
    public InputAction interact;//press E

    private void OnEnable()//this is necessary to avoid bugs
    {
        InputActions.FindActionMap("Player").Enable();

    }
    private void OnDisable()//this is necessary to avoid bugs
    {
        InputActions.FindActionMap("Player").Disable();

    }
    private void Awake()//this is necessary to avoid bugs
    {
        interact = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        // Remove destroyed objects from the interaction list.
        for (int i = interactablesInRange.Count - 1; i >= 0; i--)
        {
            MonoBehaviour interactable =
                interactablesInRange[i] as MonoBehaviour;

            if (interactable == null)
            {
                interactablesInRange.RemoveAt(i);
            }
        }

        if (interact == null || !interact.WasPressedThisFrame())
            return;

        if (interactablesInRange.Count == 0)
            return;

        int closestInteractableIndex = -1;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < interactablesInRange.Count; i++)
        {
            MonoBehaviour interactable =
                interactablesInRange[i] as MonoBehaviour;

            if (interactable == null)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                interactable.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractableIndex = i;
            }
        }

        if (closestInteractableIndex >= 0)
        {
            interactablesInRange[closestInteractableIndex].Interact();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {            
            if(other.TryGetComponent(out IInteractable interactObj))//TryGetComponent is like GetComponent but checked for null
            {
                //Debug.Log("Entity Detected"); // soph added
                interactablesInRange.Add(interactObj);//add this to the list so when press E, it runs interact function
            }

        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            if (other.TryGetComponent(out IInteractable interactObj))
            {
                interactablesInRange.Remove(interactObj);
            }
        }
    }


}
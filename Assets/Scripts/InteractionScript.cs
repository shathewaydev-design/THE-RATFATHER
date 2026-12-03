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

    private void Update()
    {
        RemoveDestroyedInteractables();

        if (interact == null || !interact.WasPressedThisFrame())
            return;

        IInteractable closestInteractable = FindClosestAllowedInteractable();

        if (closestInteractable != null)
        {
            closestInteractable.Interact();
        }
    }

    private IInteractable FindClosestAllowedInteractable()
    {
        IInteractable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (IInteractable interactable in interactablesInRange)
        {
            MonoBehaviour interactableBehaviour = interactable as MonoBehaviour;

            if (interactableBehaviour == null)
                continue;

            // Check whether the tutorial currently allows this interaction.
            // if (SlumsLevelManager.Instance != null && !SlumsLevelManager.Instance.CanInteract(interactableBehaviour.gameObject))
            // {
            //     continue;
            // }

            float distance = Vector3.Distance(transform.position, interactableBehaviour.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;
            }
        }

        return closestInteractable;
    }

    private void RemoveDestroyedInteractables()
    {
        for (int i = interactablesInRange.Count - 1; i >= 0; i--)
        {
            MonoBehaviour interactable = interactablesInRange[i] as MonoBehaviour;

            if (interactable == null)
            {
                interactablesInRange.RemoveAt(i);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {            
            IInteractable interactable = other.GetComponentInParent<IInteractable>();

            if (interactable != null && !interactablesInRange.Contains(interactable))
            {
                interactablesInRange.Add(interactable);
            }

        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            IInteractable interactable = other.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                interactablesInRange.Remove(interactable);
            }
        }
    }


}
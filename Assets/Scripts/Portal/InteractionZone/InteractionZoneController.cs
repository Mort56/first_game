using UnityEngine;
using System.Collections.Generic;

public class InteractionZoneController : MonoBehaviour
{
    [SerializeField] private List<AbstractInteractable> interactableObjects;
    [SerializeField] private TypeOfInteractableObject objectType; 

    private void OnEnable()
    {
        AbstractInteractable.onPlayerInteract += AbstractInteractable_onPlayerInteract;
    }

    private void AbstractInteractable_onPlayerInteract(InteractableObjectEventArgs e)
    {
        foreach (var interactableObject in interactableObjects)
        {
            if (interactableObject == e.interactableObject)
            {
                continue;
            }
            else if (interactableObject.IsActivated)
            {
                if (objectType == e.type && interactableObject is ChooseInteractableObject chooseInteractableObject)
                    chooseInteractableObject.DeactivateInteractableObject();
            }
        }
    }

    private void OnDisable()
    {
        AbstractInteractable.onPlayerInteract -= AbstractInteractable_onPlayerInteract;
    }
}

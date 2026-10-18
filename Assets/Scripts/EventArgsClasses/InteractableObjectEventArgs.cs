using System;

public class InteractableObjectEventArgs : EventArgs
{
    public TypeOfInteractableObject type { get; }
    public AbstractInteractable interactableObject { get; }

    public InteractableObjectEventArgs(TypeOfInteractableObject type, AbstractInteractable interactableObject)
    {
        this.type = type;
        this.interactableObject = interactableObject;
    }
}

public enum TypeOfInteractableObject
{ 
    Portal,
    Runestone,
    WeaponStand,
    Inscription
}
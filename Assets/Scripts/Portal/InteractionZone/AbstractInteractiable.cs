using System;
using UnityEngine;

public abstract class AbstractInteractable : MonoBehaviour, IInteractable
{
    protected static readonly int IsActivatedHash = Animator.StringToHash("isActivated");
    [SerializeField] protected Animator animator;
    [SerializeField] protected TypeOfInteractableObject objectType;
    protected bool _isActivated = false;
    public bool IsActivated => _isActivated;

    public static event Action<InteractableObjectEventArgs> onPlayerInteract;

    public void Interact()
    {
        _isActivated = !_isActivated;
        onPlayerInteract?.Invoke(new InteractableObjectEventArgs(objectType, this));
        StartAnimation();
    }

    protected virtual void StartAnimation()
    {
        animator.SetBool(IsActivatedHash, _isActivated);
    }
}

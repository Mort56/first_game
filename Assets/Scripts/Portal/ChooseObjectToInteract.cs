public class ChooseInteractableObject : AbstractInteractable
{
    public void DeactivateInteractableObject()
    {
        if (_isActivated)
        {
            _isActivated = false;
            animator.SetBool(IsActivatedHash, _isActivated);
        }
    }
}
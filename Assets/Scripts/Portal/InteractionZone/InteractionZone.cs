using UnityEngine;

public class InteractionZone : MonoBehaviour
{
    [SerializeField] private AbstractInteractable interactableObject;
    private bool _isPlayerInZone = false;

    private void OnEnable()
    {
        PlayerInputController.Instance.OnInteractPressed += Instance_OnInteractPressed;
    }

    private void Instance_OnInteractPressed()
    {
        if (_isPlayerInZone)
        {
            interactableObject.Interact();
        }
    }

    private void OnDisable()
    {
        PlayerInputController.Instance.OnInteractPressed -= Instance_OnInteractPressed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.player))
            _isPlayerInZone = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Tags.player))
            _isPlayerInZone = false;
    }
}
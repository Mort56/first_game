using UnityEngine;

public class InteractionZone : MonoBehaviour
{
    [SerializeField] private AbstractInteractable interactableObject;
    private bool _isPlayerInZone = false;

    private void Update()
    {
        if (_isPlayerInZone && Input.GetKeyDown(KeyCode.E))
        {
            interactableObject.Interact();
        }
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
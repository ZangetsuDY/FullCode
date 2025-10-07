using UnityEngine;
using UnityEngine.InputSystem;
public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null;
    public GameObject interactionIcon;
    private Animator playerAnimator;
    private float interactionDistance = 1f;
    void Start()
    {
        interactionIcon.SetActive(false);
        playerAnimator = transform.parent.GetComponent<Animator>();
    }
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && interactableInRange != null)
        {
            interactableInRange?.Interact();
            if (interactableInRange != null && !interactableInRange.CanInteract())
            {
                interactionIcon.SetActive(false);
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            Vector2 directionToObject = (collision.transform.position - transform.position).normalized;
            float lastInputX = playerAnimator.GetFloat("LastInputX");
            float lastInputY = playerAnimator.GetFloat("LastInputY");
            Vector2 facingDirection = new Vector2(lastInputX, lastInputY).normalized;
            float angle = Vector2.Angle(facingDirection, directionToObject);
            float distance = Vector2.Distance(transform.position, collision.transform.position);
            if (angle < 45f && distance <= interactionDistance)
            {
                interactableInRange = interactable;
                if (collision.GetComponent<GrowingObject>() || 
                    collision.GetComponent<InteractionTask>() || 
                    collision.GetComponent<ChestWithInventory>() ||
                    collision.GetComponent<FurnanceController>())
                {
                    interactionIcon.SetActive(false);
                }
                else
                {
                    interactionIcon.SetActive(true);
                }
            }
            else
            {
                if (interactableInRange == interactable)
                {
                    interactableInRange = null;
                    interactionIcon.SetActive(false);
                }
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            interactionIcon.SetActive(false);
        }
    }
}
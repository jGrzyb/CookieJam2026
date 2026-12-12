using UnityEngine;

public abstract class IInteractable : MonoBehaviour
{
    [SerializeField] private float interactionRadius = 2f;
    [SerializeField] private Vector2 interactionOffset = Vector2.zero;
    private LayerMask playerLayerMask;
    
    protected abstract void Interact();

    protected virtual void Start()
    {
        playerLayerMask = LayerMask.GetMask("Player");
        WeaponHolder.instance.onItemUsed.AddListener(CheckAndInteract);
    }

    private void CheckAndInteract() {
        if (Physics2D.OverlapCircle(transform.position + (Vector3)interactionOffset, interactionRadius, playerLayerMask)) {
            Interact();
        }
    }

    void OnDrawGizmosSelected()
    {
        Color gizmoColor = Color.yellow;
        gizmoColor.a = 0.2f;
        Gizmos.color = gizmoColor; 
        Gizmos.DrawSphere(transform.position + (Vector3)interactionOffset, interactionRadius);
    }
}

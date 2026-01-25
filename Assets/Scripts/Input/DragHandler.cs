using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private SwapController swapController;
    [SerializeField] private _GameManager gameManager;

    private CircleNode draggedNode;
    private RectTransform rect;
    private Image image;

    private bool canDrag = true;

    private void Awake()
    {
        draggedNode = GetComponent<CircleNode>();
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        if (draggedNode == null)
            Debug.LogError("CircleNode is missing on DragHandler object");

        if (swapController == null)
            Debug.LogError("SwapController reference is not set");

        if (gameManager == null)
            Debug.LogError("GameManager reference is not set");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!canDrag) return;

        // Disable raycast so we can detect the circle underneath while dragging
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!canDrag) return;

        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!canDrag) return;

        // Get target BEFORE re-enabling raycast
        var target = GetTargetCircle(eventData);

        // Re-enable raycast after detection
        image.raycastTarget = true;

        bool swapped = false;

        if (target != null && target != draggedNode)
        {
            swapped = swapController.TrySwap(draggedNode, target);
        }

        if (!swapped)
        {
            draggedNode.MoveToBase();
            return;
        }

        // Validate ONLY after a successful swap
        gameManager.OnMoveFinished(true);
    }

    private CircleNode GetTargetCircle(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject == null)
            return null;

        var node = eventData.pointerCurrentRaycast.gameObject.GetComponent<CircleNode>();
        return node == draggedNode ? null : node;
    }

    public void DisableDrag()
    {
        canDrag = false;
    }
}

using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DraggablePart2D : MonoBehaviour
{
    private Vector3 offset;
    private bool dragging = false;
    private Transform originalParent;

    void OnMouseDown()
    {
        dragging = true;
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        originalParent = transform.parent;
        transform.SetParent(null); // щоб не було обмежень Layout
    }

    void OnMouseDrag()
    {
        if (dragging)
        {
            Vector3 newPos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
            newPos.z = 0;
            transform.position = newPos;
        }
    }

    void OnMouseUp()
    {
        dragging = false;
        // Snap логіку перевіряємо через SnapSocket2D
    }
}

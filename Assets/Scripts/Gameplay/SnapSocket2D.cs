using UnityEngine;

public class SnapSocket2D : MonoBehaviour
{
    public string compatiblePart;      // Назва деталі
    public Transform snapPoint;        // Куди прилипає деталь
    public SpriteRenderer highlight;   // Для підсвічування

    [HideInInspector] public GameObject currentPart;

    void Start()
    {
        if (highlight != null)
            highlight.color = Color.clear;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag(compatiblePart))
        {
            // Підсвічування блакитне
            if (highlight != null)
                highlight.color = Color.cyan;

            // Перевірка на відпускання мишки (New Input System: Input.GetMouseButtonUp)
            if (Input.GetMouseButtonUp(0))
            {
                // Прилипання до snapPoint
                other.transform.position = snapPoint.position;
                other.transform.SetParent(transform);
                currentPart = other.gameObject;

                if (highlight != null)
                    highlight.color = Color.clear;
            }
        }
        else
        {
            // Якщо неправильна деталь
            if (highlight != null)
                highlight.color = Color.red;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (highlight != null)
            highlight.color = Color.clear;
    }
}

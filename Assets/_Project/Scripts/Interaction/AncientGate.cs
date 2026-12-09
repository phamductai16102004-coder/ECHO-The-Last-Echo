
using UnityEngine;

public class AncientGate : MonoBehaviour
{
    [Header("Gate Settings")]
    public float openHeight = 3.2f;
    public float openSpeed = 2f;

    [Header("Runtime Status")]
    public bool isOpen;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Awake()
    {
        closedPosition = transform.position;

        openPosition = closedPosition +
            Vector3.up * openHeight;

        isOpen = false;
    }

    void Update()
    {
        Vector3 targetPosition = isOpen
            ? openPosition
            : closedPosition;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            openSpeed * Time.deltaTime
        );
    }

    public void OpenGate()
    {
        if (isOpen)
            return;

        isOpen = true;

        Debug.Log("ANCIENT GATE OPENED!");
    }

    public void CloseGate()
    {
        if (!isOpen)
            return;

        isOpen = false;

        Debug.Log("ANCIENT GATE CLOSED!");
    }
}

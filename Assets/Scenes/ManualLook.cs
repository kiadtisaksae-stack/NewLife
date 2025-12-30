using UnityEngine;
using UnityEngine.EventSystems;

public class ManualLook : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    Vector2 lastPos;

    [Header("Settings")]
    public float sensitivity = 0.1f;

    [Header("Reference")]
    public StarterAssets.StarterAssetsInputs input; // ← ลากใส่

    public void OnPointerDown(PointerEventData e)
    {
        lastPos = e.position;
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 delta = (e.position - lastPos) * sensitivity;
        lastPos = e.position;

        input.LookInput(delta); // ⭐ เขียนค่า 
    }

    public void OnPointerUp(PointerEventData e)
    {
        input.LookInput(Vector2.zero);
    }
}

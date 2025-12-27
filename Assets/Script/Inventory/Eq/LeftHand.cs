// 📁 LeftHandSlot.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class LeftHand : InventorySlot // **ชื่อคลาสที่ถูกต้อง**
{
    public override void OnDrop(PointerEventData eventData)
    {
        InventorySlot sourceSlot = eventData.pointerDrag.GetComponent<InventorySlot>();

        if (sourceSlot == null || sourceSlot.item == null)
            return;

        if (sourceSlot.item.type != 6)
            return;

        SwapSlot(sourceSlot);

        // บังคับ refresh UI
        UpdateColorSlot();
        sourceSlot.UpdateColorSlot();
    }


}
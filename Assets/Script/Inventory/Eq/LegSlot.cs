// 📁 LegSlot.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class LegSlot : InventorySlot
{
    public override void OnDrop(PointerEventData eventData)
    {
        InventorySlot sourceSlot = eventData.pointerDrag.GetComponent<InventorySlot>();

        if (sourceSlot == null || sourceSlot.item == null)
            return;

        if (sourceSlot.item.type != 4)
            return;

        SwapSlot(sourceSlot);

        // บังคับ refresh UI
        UpdateColorSlot();
        sourceSlot.UpdateColorSlot();
    }


}
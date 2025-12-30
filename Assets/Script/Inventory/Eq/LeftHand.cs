// 📁 LeftHandSlot.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class LeftHand : InventorySlot // **ชื่อคลาสที่ถูกต้อง**
{
    public override void OnEndDrag(PointerEventData eventData)
    {

        base.OnEndDrag(eventData);
        iventory.RefreshEquipMent();
    }

    public override void OnDrop(PointerEventData eventData)
    {
        
        InventorySlot sourceSlot = eventData.pointerDrag?.GetComponent<InventorySlot>();

        if (sourceSlot == null || sourceSlot.item == null)
            return;
        if (iventory.rightHandSlots.item.type >= 1)
            return;
        // เงื่อนไข: ว่าง(0), โล่(6), ธนู(8)
        if (sourceSlot.item.type != 0 && sourceSlot.item.type != 6 && sourceSlot.item.type != 8)
            return;

        SwapSlot(sourceSlot);

        // เรียก Refresh เพื่อให้โมเดลในมือเปลี่ยน
        iventory.RefreshEquipMent();
    }
    public override bool CanAcceptItem(ItemSO itemToCheck)
    {
        // 1. เช็คพื้นฐาน: รับได้เฉพาะ 0, 6, 8
        bool basicTypeMatch = itemToCheck.type == 0 || itemToCheck.type == 6 || itemToCheck.type == 8;
        if (!basicTypeMatch) return false;

        // 2. เช็คเงื่อนไขพิเศษ: ถ้ามือขวาถือของอยู่ ห้ามเอาของ (ที่ไม่ใช่ช่องว่าง) มาใส่ซ้าย
        if (iventory.rightHandSlots.item.type >= 1 && itemToCheck.type != 0)
        {
            return false;
        }

        return true;
    }


}
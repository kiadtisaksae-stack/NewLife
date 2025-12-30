using UnityEngine;
using UnityEngine.EventSystems;

public class RigthHand : InventorySlot
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        iventory.RefreshEquipMent();
    }
    public override void OnDrop(PointerEventData eventData)
    {
        InventorySlot sourceSlot =
            eventData.pointerDrag?.GetComponent<InventorySlot>();

        if (sourceSlot == null || sourceSlot.item == null)
            return;
        if(iventory.leftHandSlots.item.type >=7)
            return;
        // ผ่านได้เฉพาะ Weapon หรือ Empty
        if (sourceSlot.item.type != 0 && sourceSlot.item.type != 5)
            return;
        
        SwapSlot(sourceSlot);


        iventory.RefreshEquipMent();
    }
    public override bool CanAcceptItem(ItemSO itemToCheck)
    {
        // รับได้เฉพาะ Empty(0) หรือ Weapon(5)
        return itemToCheck.type == 0 || itemToCheck.type == 5;
    }



}
    
